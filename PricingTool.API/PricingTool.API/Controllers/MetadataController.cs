using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PricingTool.API.Models;
using PricingTool.API.Models.Inbox;
using System.Data;

namespace PricingTool.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MetadataController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly ILogger<MetadataController> _logger;
        public MetadataController(ILogger<MetadataController> logger, IConfiguration config)
        {
            _logger = logger;
            _config = config;
        }

        [HttpPost("getData")]
        public async Task<IActionResult> FilterView([FromBody] FilterRequest request)
        {
            try
            {
                var result = new List<Dictionary<string, object>>();
                var connectionString = _config.GetConnectionString("DefaultConnection");
                if (string.IsNullOrEmpty(connectionString))
                    return StatusCode(500, "Connection string is missing!");
                using (var conn = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand("sp_FilterView", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@ViewName", SqlDbType.VarChar) { Value = request.ViewName ?? (object)DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@FieldList", SqlDbType.VarChar) { Value = request.FieldList ?? (object)DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@FirstRow", SqlDbType.Int) { Value = request.FirstRow });
                    cmd.Parameters.Add(new SqlParameter("@LastRow", SqlDbType.Int) { Value = request.LastRow });
                    cmd.Parameters.Add(new SqlParameter("@SortBy", SqlDbType.VarChar) { Value = (object)request.SortBy ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@SortByDirection", SqlDbType.VarChar) { Value = (object)request.SortByDirection ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@Filter", SqlDbType.VarChar) { Value = (object)request.Filter ?? DBNull.Value });

                    if (request.Timeout.HasValue)
                        cmd.CommandTimeout = request.Timeout.Value;

                    await conn.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row[reader.GetName(i)] = await reader.IsDBNullAsync(i) ? null : reader.GetValue(i);
                            }
                            result.Add(row);
                        }
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPost("getDataNoPaging")]
        public async Task<IActionResult> FilterViewNoPaging([FromBody] FilterRequest request)
        {
            try
            {
                var result = new List<Dictionary<string, object>>();
                var connectionString = _config.GetConnectionString("DefaultConnection");
                if (string.IsNullOrEmpty(connectionString))
                    return StatusCode(500, "Connection string is missing!");
                using (var conn = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand("sp_FilterView", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@ViewName", SqlDbType.VarChar) { Value = request.ViewName ?? (object)DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@FieldList", SqlDbType.VarChar) { Value = request.FieldList ?? (object)DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@SortBy", SqlDbType.VarChar) { Value = (object)request.SortBy ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@SortByDirection", SqlDbType.VarChar) { Value = (object)request.SortByDirection ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@Filter", SqlDbType.VarChar) { Value = (object)request.Filter ?? DBNull.Value });

                    if (request.Timeout.HasValue)
                        cmd.CommandTimeout = request.Timeout.Value;

                    await conn.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row[reader.GetName(i)] = await reader.IsDBNullAsync(i) ? null : reader.GetValue(i);
                            }
                            result.Add(row);
                        }
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPost("getMinMax")]
        public async Task<IActionResult> FilterViewMinMax([FromBody] FilterRequest request)
        {
            try
            {
                var result = new List<Dictionary<string, object>>();
                var connectionString = _config.GetConnectionString("DefaultConnection");
                if (string.IsNullOrEmpty(connectionString))
                    return StatusCode(500, "Connection string is missing!");
                using (var conn = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand("sp_FilterView", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@ViewName", SqlDbType.VarChar) { Value = request.ViewName ?? (object)DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@FieldList", SqlDbType.VarChar) { Value = request.FieldList ?? (object)DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@FirstRow", SqlDbType.Int) { Value = request.FirstRow });
                    cmd.Parameters.Add(new SqlParameter("@LastRow", SqlDbType.Int) { Value = request.LastRow });
                    cmd.Parameters.Add(new SqlParameter("@SortBy", SqlDbType.VarChar) { Value = (object)request.SortBy ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@SortByDirection", SqlDbType.VarChar) { Value = (object)request.SortByDirection ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@Filter", SqlDbType.VarChar) { Value = (object)request.Filter ?? DBNull.Value });

                    if (request.Timeout.HasValue)
                        cmd.CommandTimeout = request.Timeout.Value;

                    await conn.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row[reader.GetName(i)] = await reader.IsDBNullAsync(i) ? null : reader.GetValue(i);
                            }
                            result.Add(row);
                        }
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpGet("byEmail")]
        public async Task<ActionResult<UserDetailsDto>> GetUserByEmail([FromQuery] string email)
        {
            UserDetailsDto user = null;
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("sp_GetUserByEmail", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Email", email);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        user = new UserDetailsDto
                        {
                            UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                            RegionId = reader.GetInt32(reader.GetOrdinal("RegionId")),
                            UserName = reader.GetString(reader.GetOrdinal("UserName")),
                            Email = reader.GetString(reader.GetOrdinal("Email")),
                            CultureCodeId = reader.GetInt32(reader.GetOrdinal("CultureCodeId")),
                            CultureCode = reader.IsDBNull(reader.GetOrdinal("CultureCode")) ? null : reader.GetString(reader.GetOrdinal("CultureCode")),
                            StrategyTabAccess = reader.IsDBNull(reader.GetOrdinal("StrategyTabAccess")) ? null : reader.GetValue(reader.GetOrdinal("StrategyTabAccess")).ToString(),
                            RoleId = reader.GetInt32(reader.GetOrdinal("RoleId")),
                            CurrencyCode = reader.IsDBNull(reader.GetOrdinal("CurrencyCode")) ? null : reader.GetString(reader.GetOrdinal("CurrencyCode")),
                            SummaryReportType = reader.IsDBNull(reader.GetOrdinal("SummaryReportType")) ? null : reader.GetString(reader.GetOrdinal("SummaryReportType")),
                            GeneralActionAlert = reader.IsDBNull(reader.GetOrdinal("GeneralActionAlert")) ? false : reader.GetBoolean(reader.GetOrdinal("GeneralActionAlert")),
                            ChangeReportAlert = reader.IsDBNull(reader.GetOrdinal("ChangeReportAlert")) ? false : reader.GetBoolean(reader.GetOrdinal("ChangeReportAlert")),
                            CommentsAlert = reader.IsDBNull(reader.GetOrdinal("CommentsAlert")) ? false : reader.GetBoolean(reader.GetOrdinal("CommentsAlert")),
                            CurrencyFormat = reader.IsDBNull(reader.GetOrdinal("CurrencyFormat")) ? null : reader.GetString(reader.GetOrdinal("CurrencyFormat")),
                            UserGroup = reader.IsDBNull(reader.GetOrdinal("UserGroup")) ? null : reader.GetString(reader.GetOrdinal("UserGroup")),
                            Rate = reader.IsDBNull(reader.GetOrdinal("Rate")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Rate")),
                            ViewAllSpotCodes = reader.IsDBNull(reader.GetOrdinal("ViewAllSpotCodes")) ? false : reader.GetBoolean(reader.GetOrdinal("ViewAllSpotCodes")),
                            UserRole = reader.IsDBNull(reader.GetOrdinal("UserRole")) ? null : reader.GetString(reader.GetOrdinal("UserRole")),
                            Country = reader.IsDBNull(reader.GetOrdinal("Country")) ? null : reader.GetString(reader.GetOrdinal("Country")),
                            IsAdmin = reader.IsDBNull(reader.GetOrdinal("IsAdmin")) ? false : reader.GetBoolean(reader.GetOrdinal("IsAdmin")),
                            NumberFormatId = reader.IsDBNull(reader.GetOrdinal("NumberFormatId")) ? 0 : reader.GetInt32(reader.GetOrdinal("NumberFormatId")),
                            TimeZone = reader.IsDBNull(reader.GetOrdinal("TimeZone")) ? null : reader.GetString(reader.GetOrdinal("TimeZone")),
                            EnableEmail = reader.IsDBNull(reader.GetOrdinal("EnableEmail")) ? false : reader.GetBoolean(reader.GetOrdinal("EnableEmail")),
                            GridPageSize = reader.IsDBNull(reader.GetOrdinal("GridPageSize")) ? 0 : reader.GetInt32(reader.GetOrdinal("GridPageSize")),
                            CoverMessage = reader.IsDBNull(reader.GetOrdinal("CoverMessage")) ? null : reader.GetString(reader.GetOrdinal("CoverMessage")),
                            CoverMode = reader.IsDBNull(reader.GetOrdinal("CoverMode")) ? 0 : reader.GetInt32(reader.GetOrdinal("CoverMode")),
                            ActivityStatus = reader.IsDBNull(reader.GetOrdinal("ActivityStatus")) ? 0 : reader.GetInt32(reader.GetOrdinal("ActivityStatus")),
                            ExtViewOptions = reader.IsDBNull(reader.GetOrdinal("ExtViewOptions")) ? null : reader.GetString(reader.GetOrdinal("ExtViewOptions")),
                            ActiveCountryId = reader.IsDBNull(reader.GetOrdinal("ActiveCountryId")) ? 0 : reader.GetInt32(reader.GetOrdinal("ActiveCountryId")),
                            TaskOpenNewTab = reader.IsDBNull(reader.GetOrdinal("TaskOpenNewTab")) ? false : reader.GetBoolean(reader.GetOrdinal("TaskOpenNewTab"))
                        };
                    }
                }
            }

            if (user == null)
                return NotFound();

            return Ok(user);
        }

        [HttpPost("getViewCount")]
        public async Task<ActionResult<ViewCountDto>> GetViewCount([FromBody] FilterViewCountRequestDto request)
        {
            ViewCountDto result = null;

            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_FilterViewCount", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ViewName", request.ViewName);
                command.Parameters.AddWithValue("@Filter", (object)request.Filter ?? DBNull.Value);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        // The column name may be "Count" or could be an unnamed aggregate, so adjust accordingly
                        result = new ViewCountDto
                        {
                            Count = reader.IsDBNull(0) ? 0 : reader.GetInt32(0)
                        };
                    }
                }
            }

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("getUsersCountries/{userId}")]
        public async Task<ActionResult<List<UserCountryDto>>> GetAllUserCountries(int userId)
        {
            var result = new List<UserCountryDto>();

            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetAllUserCountries", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", userId);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result.Add(new UserCountryDto
                        {
                            CountryName = reader["CountryName"] as string,
                            CountryId = reader.GetInt32(reader.GetOrdinal("CountryId")),
                            Currency = reader["Currency"] as string,
                            Rate = reader.IsDBNull(reader.GetOrdinal("Rate")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Rate")),
                            CurrencyCode = reader["CurrencyCode"] as string,
                            NumberFormatId = reader.GetInt32(reader.GetOrdinal("NumberFormatId")),
                            RegionId = reader.GetInt32(reader.GetOrdinal("RegionId")),
                            RegionName = reader["RegionName"] as string,
                            GPOEnabled = reader.GetBoolean(reader.GetOrdinal("GPOEnabled")),
                            PriceChange = reader.IsDBNull(reader.GetOrdinal("PriceChange")) ? 0 : reader.GetDecimal(reader.GetOrdinal("PriceChange"))
                        });
                    }
                }
            }

            return Ok(result);
        }

        [HttpGet("getActiveUserCountry/{userId}")]
        public async Task<ActionResult<List<UserCountryDto>>> GetActiveUserCountry(int userId)
        {
            var result = new List<UserCountryDto>();

            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetAllUserCountries", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", userId);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result.Add(new UserCountryDto
                        {
                            CountryName = reader["CountryName"] as string,
                            CountryId = reader.GetInt32(reader.GetOrdinal("CountryId")),
                            Currency = reader["Currency"] as string,
                            Rate = reader.IsDBNull(reader.GetOrdinal("Rate")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Rate")),
                            CurrencyCode = reader["CurrencyCode"] as string,
                            NumberFormatId = reader.GetInt32(reader.GetOrdinal("NumberFormatId")),
                            RegionId = reader.GetInt32(reader.GetOrdinal("RegionId")),
                            RegionName = reader["RegionName"] as string,
                            GPOEnabled = reader.GetBoolean(reader.GetOrdinal("GPOEnabled")),
                            PriceChange = reader.IsDBNull(reader.GetOrdinal("PriceChange")) ? 0 : reader.GetDecimal(reader.GetOrdinal("PriceChange"))
                        });
                    }
                }
            }

            return Ok(result.First().CountryId);
        }
    }
}
