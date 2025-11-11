using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PricingTool.API.Models;
using PricingTool.API.Models.Inbox;
using PricingTool.API.Models.Pricing;
using PricingTool.API.Models.Strategy;
using PricingTool.API.Models.Util.Converter;
using System.Data;
using System.Data.Common;
using System.Diagnostics.Metrics;
using System.Xml.Linq;

namespace PricingTool.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PricingController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly ILogger<PricingController> _logger;
        public PricingController(ILogger<PricingController> logger, IConfiguration config)
        {
            _logger = logger;
            _config = config;
        }

        [HttpPost("accounts")]
        public async Task<IActionResult> FilterViewAccounts([FromBody] FilterRequest request)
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

        [HttpPost("sites")]
        public async Task<IActionResult> FilterViewSites([FromBody] FilterRequest request)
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

        [HttpPost("groups")]
        public async Task<IActionResult> FilterViewGroups([FromBody] FilterRequest request)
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

        [HttpPost("pricelists")]
        public async Task<IActionResult> FilterViewPriceLists([FromBody] FilterRequest request)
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

        [HttpPost("erpLoad/completedtasks")]
        public async Task<IActionResult> FilterViewERPLoadCompletedTasks([FromBody] FilterRequest request)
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

        [HttpPost("erpLoad/awaitingload")]
        public async Task<IActionResult> FilterViewERPLoadAwaitingLoads([FromBody] FilterRequest request)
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

        [HttpPost("erpLoad/manualupdating")]
        public async Task<IActionResult> FilterViewERPLoadManualUpdating([FromBody] FilterRequest request)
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

        [HttpPost("erpLoad/lettingexpire")]
        public async Task<IActionResult> FilterViewERPLoadLettingExpire([FromBody] FilterRequest request)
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

        [HttpPost("erpLoad/recentlyloaded")]
        public async Task<IActionResult> FilterViewERPLoadRecentlyLoaded([FromBody] FilterRequest request)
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

        // GET /api/currencies
        // Returns a list of CurrencyCode strings from the Currency table (sp_GetCurrencies)
        [HttpGet("getCurrencies")]
        public async Task<ActionResult<List<string>>> GetCurrencies()
        {
            var result = new List<string>();

            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var command = new SqlCommand("sp_GetCurrencies", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                await connection.OpenAsync();

                using var reader = await command.ExecuteReaderAsync();
                var ord = -1;
                try { ord = reader.GetOrdinal("CurrencyCode"); } catch { ord = -1; }

                while (await reader.ReadAsync())
                {
                    if (ord >= 0 && !reader.IsDBNull(ord))
                        result.Add(reader.GetString(ord));
                    else
                        result.Add(string.Empty);
                }
            }
            catch (SqlException sqlEx)
            {
                // log sqlEx as appropriate; return 500 with minimal info
                return StatusCode(500, new { error = "Database error while fetching currencies.", detail = sqlEx.Message });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { error = "Unexpected error while fetching currencies.", detail = ex.Message });
            }

            return Ok(result);
        }

        // GET /api/rates
        // Calls sp_GetRates and returns a list of RateDto
        [HttpGet("getRates")]
        public async Task<ActionResult<List<RateDto>>> GetRates()
        {
            var list = new List<RateDto>();

            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var command = new SqlCommand("sp_GetRates", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                await connection.OpenAsync();

                using var reader = await command.ExecuteReaderAsync();
                int currencyOrd = -1, symbolOrd = -1, rateOrd = -1;

                try { currencyOrd = reader.GetOrdinal("Currency"); } catch { currencyOrd = -1; }
                try { symbolOrd = reader.GetOrdinal("CurrencySymbol"); } catch { symbolOrd = -1; }
                try { rateOrd = reader.GetOrdinal("Rate"); } catch { rateOrd = -1; }

                while (await reader.ReadAsync())
                {
                    var dto = new RateDto
                    {
                        Currency = (currencyOrd >= 0 && !reader.IsDBNull(currencyOrd)) ? reader.GetString(currencyOrd) : string.Empty,
                        CurrencySymbol = (symbolOrd >= 0 && !reader.IsDBNull(symbolOrd)) ? reader.GetString(symbolOrd) : string.Empty,
                        Rate = (rateOrd >= 0 && !reader.IsDBNull(rateOrd)) ? reader.GetDecimal(rateOrd) : 0m
                    };

                    list.Add(dto);
                }
            }
            catch (SqlException sqlEx)
            {
                // return a minimal error; consider logging sqlEx with ILogger in real app
                return StatusCode(500, new { error = "Database error while fetching rates.", detail = sqlEx.Message });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { error = "Unexpected error while fetching rates.", detail = ex.Message });
            }

            return Ok(list);
        }

        // POST /api/tasktypes/get
        [HttpPost("getTaskTypes")]
        public async Task<ActionResult<List<TaskTypeDto>>> GetTaskTypes([FromBody] GetTaskTypesRequestDto request)
        {
            if (request == null)
                return BadRequest();

            var result = new List<TaskTypeDto>();

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var command = new SqlCommand("sp_GetTaskTypes", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            // pass DBNull.Value when Only is null
            command.Parameters.AddWithValue("@Only", DBNull.Value);
            command.Parameters.AddWithValue("@UserId", request.UserId);

            await connection.OpenAsync();

            using var reader = await command.ExecuteReaderAsync();

            int idOrd = -1, nameOrd = -1, sortOrd = -1, groupOrd = -1;
            try { idOrd = reader.GetOrdinal("Id"); } catch { idOrd = -1; }
            try { nameOrd = reader.GetOrdinal("Name"); } catch { nameOrd = -1; }
            try { sortOrd = reader.GetOrdinal("SortOrder"); } catch { sortOrd = -1; }
            // stored proc selects column named "Group" — reader.GetOrdinal should use that exact name
            try { groupOrd = reader.GetOrdinal("Group"); } catch { groupOrd = -1; }

            while (await reader.ReadAsync())
            {
                var dto = new TaskTypeDto
                {
                    Id = idOrd >= 0 && !reader.IsDBNull(idOrd) ? reader.GetInt16(idOrd) : 0,
                    Name = nameOrd >= 0 && !reader.IsDBNull(nameOrd) ? reader.GetString(nameOrd) : string.Empty,
                    SortOrder = sortOrd >= 0 && !reader.IsDBNull(sortOrd) ? reader.GetInt32(sortOrd) : 0,
                    Group = groupOrd >= 0 && !reader.IsDBNull(groupOrd) ? reader.GetByte(groupOrd) : 0
                };

                result.Add(dto);
            }

            return Ok(result);
        }

        [HttpPost("GetNewTaskSegmentId")]
        public async Task<IActionResult> GetNewTaskSegmentId([FromBody] GetNewTaskSegmentRequest request)
        {
            if (request == null)
                return BadRequest("Request cannot be null.");

            try
            {
                var connectionString = _config.GetConnectionString("DefaultConnection");
                using var connection = new SqlConnection(connectionString);
                using var command = new SqlCommand("sp_GetNewTaskSegmentId", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Input parameters
                command.Parameters.AddWithValue("@UserId", request.UserId);
                command.Parameters.AddWithValue("@CountryId", request.CountryId);
                command.Parameters.AddWithValue("@CreateTaskType", request.CreateTaskType);
                command.Parameters.AddWithValue("@GroupId", (object?)request.GroupId ?? DBNull.Value);

                // Table-valued parameters
                // @Accounts
                var accountsTable = new DataTable();
                accountsTable.Columns.Add("Item", typeof(int));
                foreach (var id in request.AccountIds ?? new List<int>())
                    accountsTable.Rows.Add(id);

                var accountsParam = command.Parameters.AddWithValue("@Accounts", accountsTable);
                accountsParam.SqlDbType = SqlDbType.Structured;
                accountsParam.TypeName = "LIST_INT";

                // @Sites
                var sitesTable = new DataTable();
                sitesTable.Columns.Add("Item", typeof(int));
                foreach (var id in request.SiteIds ?? new List<int>())
                    sitesTable.Rows.Add(id);

                var sitesParam = command.Parameters.AddWithValue("@Sites", sitesTable);
                sitesParam.SqlDbType = SqlDbType.Structured;
                sitesParam.TypeName = "LIST_INT";

                // @PriceLists
                var priceListTable = new DataTable();
                priceListTable.Columns.Add("PK", typeof(long));
                priceListTable.Columns.Add("PriceListId", typeof(int));
                priceListTable.Columns.Add("Expiry", typeof(DateTime));
                priceListTable.Columns.Add("CheckedId", typeof(int));

                foreach (var p in request.PriceLists ?? new List<PriceListIdCheckedId>())
                    priceListTable.Rows.Add(p.PK, p.PriceListId, (object?)p.Expiry ?? DBNull.Value, p.CheckedId);

                var priceParam = command.Parameters.AddWithValue("@PriceLists", priceListTable);
                priceParam.SqlDbType = SqlDbType.Structured;
                priceParam.TypeName = "PriceListIdCheckedId";

                // Return value
                var returnParam = command.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
                returnParam.Direction = ParameterDirection.ReturnValue;

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();

                int result = (int)returnParam.Value;

                return Ok(new { SegmentId = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "Error while executing stored procedure.",
                    Details = ex.Message
                });
            }
        }
        [HttpPost("GetTaskAccount")]
        public async Task<IActionResult> GetTaskAccount([FromBody] GetTaskAccountRequest request)
        {
            if (request == null)
                return BadRequest("Request cannot be null.");

            try
            {
                var connectionString = _config.GetConnectionString("DefaultConnection");

                using var connection = new SqlConnection(connectionString);
                using var command = new SqlCommand("sp_GetTaskAccount", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Add parameters
                command.Parameters.AddWithValue("@UserID", request.UserId);

                // @Accounts
                var accountsTable = new DataTable();
                accountsTable.Columns.Add("Item", typeof(int));
                foreach (var id in request.AccountIds ?? new List<int>())
                    accountsTable.Rows.Add(id);

                var accountsParam = command.Parameters.AddWithValue("@Accounts", accountsTable);
                accountsParam.SqlDbType = SqlDbType.Structured;
                accountsParam.TypeName = "LIST_INT";

                // @Sites
                var sitesTable = new DataTable();
                sitesTable.Columns.Add("Item", typeof(int));
                foreach (var id in request.SiteIds ?? new List<int>())
                    sitesTable.Rows.Add(id);

                var sitesParam = command.Parameters.AddWithValue("@Sites", sitesTable);
                sitesParam.SqlDbType = SqlDbType.Structured;
                sitesParam.TypeName = "LIST_INT";

                await connection.OpenAsync();

                string result = string.Empty;
                var reader = await command.ExecuteReaderAsync();

                if (reader.Read())
                {
                    result = reader.GetValue(0)?.ToString() ?? string.Empty;
                }

                await reader.CloseAsync();

                return Ok(new { Result = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "Error while executing stored procedure.",
                    Details = ex.Message
                });
            }
        }

        [HttpPost("GetUserApprovalRoles")]
        public async Task<IActionResult> GetUserApprovalRoles([FromBody] GetUserApprovalRolesRequest request)
        {
            if (request == null)
                return BadRequest("Request body is required.");

            try
            {
                var connectionString = _config.GetConnectionString("DefaultConnection");
                using var connection = new SqlConnection(connectionString);
                using var command = new SqlCommand("sp_GetUserApprovalRoles", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@UserID", request.UserId);
                command.Parameters.AddWithValue("@TaskID", (object?)request.TaskId ?? DBNull.Value);
                command.Parameters.AddWithValue("@CountryID", (object?)request.CountryId ?? DBNull.Value);

                await connection.OpenAsync();

                var reader = await command.ExecuteReaderAsync();
                var results = new List<UserApprovalRoleDto>();

                while (await reader.ReadAsync())
                {
                    results.Add(new UserApprovalRoleDto
                    {
                        Id = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0,
                        Name = reader["Name"]?.ToString() ?? "",
                        ApprovalLevel = reader["ApprovalLevel"] != DBNull.Value ? Convert.ToInt32(reader["ApprovalLevel"]) : 0,
                        ApprovalType = reader["ApprovalType"] != DBNull.Value ? Convert.ToInt32(reader["ApprovalType"]) : 0,
                        UserId = reader["UserId"] != DBNull.Value ? Convert.ToInt32(reader["UserId"]) : 0,
                        UserName = reader["UserName"]?.ToString() ?? ""
                    });
                }

                await reader.CloseAsync();

                return Ok(results);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "Error executing stored procedure.",
                    Details = ex.Message
                });
            }
        }

        [HttpPost("GetSalesHistoryMaxPeriod")]
        public async Task<IActionResult> GetSalesHistoryMaxPeriod([FromBody] SalesHistoryRequest request)
        {
            string connectionString = _config.GetConnectionString("DefaultConnection");

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetSalesHistoryMaxPeriod", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // ✅ Table-Valued Parameters
                var priceListTable = new DataTable();
                priceListTable.Columns.Add("PK", typeof(long));
                priceListTable.Columns.Add("PriceListId", typeof(int));
                priceListTable.Columns.Add("Expiry", typeof(DateTime));
                priceListTable.Columns.Add("CheckedId", typeof(int));

                var accountsTable = new DataTable();
                accountsTable.Columns.Add("Item", typeof(int));
                foreach (var id in request.Accounts ?? new List<int>())
                    accountsTable.Rows.Add(id);

                var accountsParam = cmd.Parameters.AddWithValue("@Accounts", accountsTable);
                accountsParam.SqlDbType = SqlDbType.Structured;
                accountsParam.TypeName = "LIST_INT";

                // @Sites
                var sitesTable = new DataTable();
                sitesTable.Columns.Add("Item", typeof(int));
                foreach (var id in request.Sites ?? new List<int>())
                    sitesTable.Rows.Add(id);

                var sitesParam = cmd.Parameters.AddWithValue("@Sites", sitesTable);
                sitesParam.SqlDbType = SqlDbType.Structured;
                sitesParam.TypeName = "LIST_INT";

                // ✅ Parameters
                cmd.Parameters.AddWithValue("@UserId", request.UserId);
                cmd.Parameters.AddWithValue("@GroupID", (object?)request.GroupID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreateTaskType", request.CreateTaskType);
                cmd.Parameters.AddWithValue("@CountryID", (object?)request.CountryID ?? DBNull.Value);

                // ✅ Table-Valued Params
                var priceListParam = cmd.Parameters.AddWithValue("@PriceLists", priceListTable);
                priceListParam.SqlDbType = SqlDbType.Structured;
                priceListParam.TypeName = "dbo.PriceListIdCheckedId";

                //var accountsParam = cmd.Parameters.AddWithValue("@Accounts", accountsTable);
                //accountsParam.SqlDbType = SqlDbType.Structured;
                //accountsParam.TypeName = "dbo.LIST_INT";

                //var sitesParam = cmd.Parameters.AddWithValue("@Sites", sitesTable);
                //sitesParam.SqlDbType = SqlDbType.Structured;
                //sitesParam.TypeName = "dbo.LIST_INT";

                await connection.OpenAsync();
                var results = new List<SalesHistoryData>();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        results.Add(new SalesHistoryData
                        {
                            MaxPeriod = reader["MaxPeriod"] != DBNull.Value ? Convert.ToInt32(reader["MaxPeriod"]) : 0
                        });
                    }
                    else
                    {
                        // No history found → default to 0 (or null)
                        results.Add(new SalesHistoryData { MaxPeriod = 0 });
                    }

                    return Ok(results);
                }
            }
        }

        [HttpPost("AddTask")]
        public async Task<IActionResult> AddTask([FromBody] AddTaskRequest request)
        {
            string connectionString = _config.GetConnectionString("DefaultConnection");

            using (var connection = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("sp_AddTask", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // === Scalar parameters ===
                cmd.Parameters.AddWithValue("@UserID", request.UserId);
                cmd.Parameters.AddWithValue("@HistoryStartDate", request.HistoryStartDate);
                cmd.Parameters.AddWithValue("@HistoryEndDate", request.HistoryEndDate);
                cmd.Parameters.AddWithValue("@HistoryMaxPeriod", request.SalesHistoryMaxPeriod);
                cmd.Parameters.AddWithValue("@SegmentID", request.SegmentId);
                cmd.Parameters.AddWithValue("@CurrencyCode", request.CurrencyCode ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TaskName", request.TaskName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TaskTypeID", request.TaskTypeId);
                cmd.Parameters.AddWithValue("@ApprovalID", request.ApprovalId);
                cmd.Parameters.AddWithValue("@CreateTaskType", (object?)request.CreateTaskType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NewCustomerName", (object?)request.NewCustomerName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DataSource", request.DataSource);
                cmd.Parameters.AddWithValue("@Sales", request.Sales);
                cmd.Parameters.AddWithValue("@DirectIndirect", (object?)request.DirectIndirect ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CountryID", request.CountryId);
                cmd.Parameters.AddWithValue("@PriceListExpiry", (object?)request.PriceListExpiry ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PriceChange", (object?)request.PriceChange ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GroupID", (object?)request.GroupId ?? DBNull.Value);

                // === Table-Valued Parameters ===
                cmd.Parameters.Add(CreatePriceListsParameter("@PriceLists", request.PriceLists));
                cmd.Parameters.Add(CreateIntListParameter("@Accounts", request.Accounts, "dbo.LIST_INT"));
                cmd.Parameters.Add(CreateIntListParameter("@Sites", request.Sites, "dbo.LIST_INT"));
                cmd.Parameters.Add(CreateItemsParameter("@Items", request.SpecifiedItems));

                await connection.OpenAsync();

                var result = await cmd.ExecuteScalarAsync();

                return Ok(new { TaskId = result });
            }
        }

        // === Helper for @PriceLists ===
        private SqlParameter CreatePriceListsParameter(string name, List<PriceListIdCheckedId> list)
        {
            var table = new DataTable();
            table.Columns.Add("PK", typeof(long));
            table.Columns.Add("PriceListId", typeof(int));
            table.Columns.Add("Expiry", typeof(DateTime));
            table.Columns.Add("CheckedId", typeof(int));

            if (list != null)
            {
                foreach (var p in list)
                    table.Rows.Add(p.PK, p.PriceListId, (object?)p.Expiry ?? DBNull.Value, p.CheckedId);
            }

            var param = new SqlParameter(name, SqlDbType.Structured)
            {
                TypeName = "dbo.PriceListIdCheckedId",
                Value = table
            };
            return param;
        }

        // === Helper for @Accounts and @Sites ===
        private SqlParameter CreateIntListParameter(string name, List<int> ids, string typeName)
        {
            var table = new DataTable();
            table.Columns.Add("Item", typeof(int));

            if (ids != null)
            {
                foreach (var id in ids)
                    table.Rows.Add(id);
            }

            var param = new SqlParameter(name, SqlDbType.Structured)
            {
                TypeName = typeName,
                Value = table
            };
            return param;
        }

        // === Helper for @Items ===
        private SqlParameter CreateItemsParameter(string name, List<ItemPricing> items)
        {
            var table = new DataTable();
            table.Columns.Add("Volume", typeof(decimal));
            table.Columns.Add("Price", typeof(decimal));
            table.Columns.Add("Item", typeof(string));

            if (items != null)
            {
                foreach (var i in items)
                    table.Rows.Add((object?)i.Volume ?? DBNull.Value,
                                   (object?)i.Price ?? DBNull.Value,
                                   i.Item ?? (object)DBNull.Value);
            }

            var param = new SqlParameter(name, SqlDbType.Structured)
            {
                TypeName = "dbo.ItemPricing",
                Value = table
            };
            return param;
        }

        [HttpPost("GetNextTaskNumber")]
        public async Task<IActionResult> GetNextTaskNumber([FromBody] string taskName)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");

            using var connection = new SqlConnection(connectionString);
            using var cmd = new SqlCommand("sp_GetNextTaskNumber", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@TaskName", taskName);

            // Capture return value (@Count)
            var returnParam = cmd.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
            returnParam.Direction = ParameterDirection.ReturnValue;

            await connection.OpenAsync();

            string nextTaskName = taskName; // fallback
            using (var reader = await cmd.ExecuteReaderAsync())
            {
                if (await reader.ReadAsync())
                {
                    nextTaskName = reader["Name"]?.ToString() ?? taskName;
                }
            }

            int nextNumber = (int)returnParam.Value;

            return Ok(new NextTaskNumberResponse
            {
                NextNumber = nextNumber,
                NextTaskName = nextTaskName
            });
        }

    }
}
