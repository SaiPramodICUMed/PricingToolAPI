using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PricingTool.API.Models;
using System.Data;

namespace PricingTool.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly ILogger<LoginController> _logger;
        public LoginController(ILogger<LoginController> logger, IConfiguration config)
        {
            _logger = logger;
            _config = config;
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserDetailsDto>> GetUserByLogin([FromBody] LoginRequestDto loginRequestDto)
        {
            UserDetailsDto user = null;
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("sp_UserLogin", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Email", loginRequestDto.email);
                command.Parameters.AddWithValue("@Password", loginRequestDto.password);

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
    }
}
