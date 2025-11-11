using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PricingTool.API.Models.Admin;
using PricingTool.API.Models.Strategy;
using System.Data;

namespace PricingTool.API.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public UsersController(IConfiguration configuration) 
        {
            _configuration = configuration;
        }

        [HttpGet("getColumnRoles/{countryId}")]
        public async Task<ActionResult<List<ColumnRoleDto>>> GetColumnRoles(int countryId)
        {
            var result = new List<ColumnRoleDto>();

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetColumnRoles", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CountryID", countryId);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result.Add(new ColumnRoleDto
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Name = reader["Name"] as string ?? ""
                        });
                    }
                }
            }

            return Ok(result);
        }

        [HttpGet("getApprovalRoles/{userId}/{countryId}")]
        public async Task<ActionResult<List<ColumnRoleDto>>> GetApprovalRoles(int userId, int countryId)
        {
            var result = new List<ColumnRoleDto>();

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetApprovalRoles", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", userId);
                command.Parameters.AddWithValue("@CountryID", countryId);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result.Add(new ColumnRoleDto
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Name = reader["Name"] as string ?? ""
                        });
                    }
                }
            }

            return Ok(result);
        }

        [HttpGet("getAllColumns")]
        public async Task<ActionResult<List<ColumnDto>>> GetAllColumns()
        {
            var result = new List<ColumnDto>();

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetAllColumns", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result.Add(new ColumnDto
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Name = reader["Name"] as string ?? ""
                        });
                    }
                }
            }

            return Ok(result);
        }

        [HttpPost("addColumnRole")]
        public async Task<ActionResult<AddColumnRoleResponseDto>> AddColumnRole([FromBody] AddColumnRoleRequestDto request)
        {
            int result;

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_AddColumnRole", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ColumnRoleName", request.ColumnRoleName);
                command.Parameters.AddWithValue("@CountryID", request.CountryID);

                // Add return value parameter
                var returnParameter = new SqlParameter("@ReturnVal", System.Data.SqlDbType.Int);
                returnParameter.Direction = System.Data.ParameterDirection.ReturnValue;
                command.Parameters.Add(returnParameter);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                result = (int)returnParameter.Value;
            }

            return Ok(new AddColumnRoleResponseDto { Success = result == 1 });
        }

        [HttpPost("updateColumnRole")]
        public async Task<ActionResult<UpdateColumnRoleResponseDto>> UpdateColumnRole([FromBody] UpdateColumnRoleRequestDto request)
        {
            int result;

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_UpdateColumnRole", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ColumnRoleID", request.ColumnRoleID);
                command.Parameters.AddWithValue("@ColumnRoleName", request.ColumnRoleName);

                // Add return value parameter
                var returnParameter = new SqlParameter("@ReturnVal", System.Data.SqlDbType.Int);
                returnParameter.Direction = System.Data.ParameterDirection.ReturnValue;
                command.Parameters.Add(returnParameter);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                result = (int)returnParameter.Value;
            }

            return Ok(new UpdateColumnRoleResponseDto { Success = result == 1 });
        }

        [HttpPost("deleteColumnRole")]
        public async Task<ActionResult<DeleteColumnRoleResponseDto>> DeleteColumnRole([FromBody] DeleteColumnRoleRequestDto request)
        {
            int result;

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_DeleteColumnRole", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ColumnRoleId", request.ColumnRoleId);

                // Add return value parameter
                var returnParameter = new SqlParameter("@ReturnVal", System.Data.SqlDbType.Int);
                returnParameter.Direction = System.Data.ParameterDirection.ReturnValue;
                command.Parameters.Add(returnParameter);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                result = (int)returnParameter.Value;
            }

            return Ok(new DeleteColumnRoleResponseDto { Success = result == 1 });
        }

        [HttpPost("addUserLink")]
        public async Task<ActionResult<AddUserLinkResponseDto>> AddUserLink([FromBody] AddUserLinkRequestDto request)
        {
            int rowsAffected;

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_AddUserLink", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@FromUserID", request.FromUserID);
                command.Parameters.AddWithValue("@ToUserID", request.ToUserID);

                // Add return value parameter
                var returnParameter = new SqlParameter("@ReturnVal", System.Data.SqlDbType.Int);
                returnParameter.Direction = System.Data.ParameterDirection.ReturnValue;
                command.Parameters.Add(returnParameter);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                rowsAffected = (int)returnParameter.Value;
            }

            return Ok(new AddUserLinkResponseDto { RowsAffected = rowsAffected });
        }

        [HttpPost("deleteUserLink")]
        public async Task<ActionResult<DeleteUserLinkResponseDto>> DeleteUserLink([FromBody] DeleteUserLinkRequestDto request)
        {
            int result;

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_DeleteUserLink", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@FromUserID", request.FromUserID);
                command.Parameters.AddWithValue("@ToUserID", request.ToUserID);

                // Add return value parameter
                var returnParameter = new SqlParameter("@ReturnVal", System.Data.SqlDbType.Int);
                returnParameter.Direction = System.Data.ParameterDirection.ReturnValue;
                command.Parameters.Add(returnParameter);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                result = (int)returnParameter.Value;
            }

            return Ok(new DeleteUserLinkResponseDto { Success = result == 1 });
        }

        [HttpPost("setUsersCountry")]
        public async Task<ActionResult<SetUsersCountryResponseDto>> SetUsersCountry([FromBody] SetUsersCountryRequestDto request)
        {
            int rowsAffected;

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_SetUsersCountry", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", request.UserID);
                command.Parameters.AddWithValue("@CountryID", request.CountryID);

                // Add return value parameter
                var returnParameter = new SqlParameter("@ReturnVal", System.Data.SqlDbType.Int);
                returnParameter.Direction = System.Data.ParameterDirection.ReturnValue;
                command.Parameters.Add(returnParameter);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                rowsAffected = (int)returnParameter.Value;
            }

            return Ok(new SetUsersCountryResponseDto { RowsAffected = rowsAffected });
        }

        [HttpPost("removeUser")]
        public async Task<ActionResult<RemoveUserResponseDto>> RemoveUser([FromBody] RemoveUserRequestDto request)
        {
            int result;

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_RemoveUser", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", request.UserID);
                command.Parameters.AddWithValue("@CountryID", request.CountryID);
                command.Parameters.AddWithValue("@DeleteStatus", request.DeleteStatus);

                // Add return value parameter
                var returnParameter = new SqlParameter("@ReturnVal", System.Data.SqlDbType.Int);
                returnParameter.Direction = System.Data.ParameterDirection.ReturnValue;
                command.Parameters.Add(returnParameter);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                result = (int)returnParameter.Value;
            }

            return Ok(new RemoveUserResponseDto { Success = result == 1 });
        }

        [HttpGet("GetTranslations")]
        public async Task<IActionResult> GetTranslations(int page = 1, int pageSize = 20)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            var translations = new List<TranslationDto>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetTranslations", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                await connection.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        translations.Add(new TranslationDto
                        {
                            ResourceID = Convert.ToInt32(reader["ResourceID"]),
                            ResourceKey = reader["ResourceKey"].ToString(),
                            ResourceType = reader["ResourceType"].ToString(),
                            ResourceValue = reader["ResourceValue"].ToString(),
                            CultureCode = reader["CultureCode"].ToString(),
                            Language = reader["Language"].ToString()
                        });
                    }
                }
            }

            // Apply Paging
            var pagedData = translations
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Ok(new
            {
                TotalRecords = translations.Count,
                Page = page,
                PageSize = pageSize,
                Data = pagedData
            });
        }

        [HttpGet("getLanguages")]
        public async Task<ActionResult<List<LanguagesDto>>> GetApprovalControls()
        {
            var result = new List<LanguagesDto>();

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetLanguages", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result.Add(new LanguagesDto
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Name = reader["Name"] as string ?? "",
                        });
                    }
                }
            }

            return Ok(result);
        }

        [HttpPost("UpdateCountrySettings")]
        public async Task<IActionResult> UpdateCountrySettings([FromBody] UpdateCountrySettingsRequest request)
        {
            if (request == null)
                return BadRequest("Invalid Request");

            string connectionString = _configuration.GetConnectionString("DefaultConnection");
            DataTable resultTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_UpdateCountrySettings", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CountryId", request.CountryId);
                cmd.Parameters.AddWithValue("@CultureCodeId", request.CultureCodeId);
                cmd.Parameters.AddWithValue("@CurrencyCode", request.CurrencyCode);
                cmd.Parameters.AddWithValue("@NumberFormatId", request.NumberFormatId);
                cmd.Parameters.AddWithValue("@TimeZone", (object)request.TimeZone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ListPriceHeader", request.ListPriceHeader);
                cmd.Parameters.AddWithValue("@DealerListPriceHeader", request.DealerListPriceHeader);
                cmd.Parameters.AddWithValue("@ListPriceRestriction", request.ListPriceRestriction);

                await connection.OpenAsync();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(resultTable);
            }

            return Ok(resultTable);
        }
        

        [HttpGet("GetCountryById/{countryId}")]
        public async Task<IActionResult> GetCountryById(int countryId)
        {
            if (countryId <= 0)
                return BadRequest("Invalid CountryId");

            string connectionString = _configuration.GetConnectionString("DefaultConnection");
            DataTable resultTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetCountyById", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CountryId", countryId);

                await connection.OpenAsync();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(resultTable);
            }

            if (resultTable.Rows.Count == 0)
                return NotFound("Country not found");

            var cleanResult = ConvertToList(resultTable);
            return Ok(cleanResult); // ✅ No System.Type serialization issues
        }

        [HttpGet("GetTimeZones")]
        public async Task<IActionResult> GetTimeZones()
        {
            var timeZones = TimeZoneInfo.GetSystemTimeZones();
            return Ok(timeZones); // ✅ No System.Type serialization issues
        }


        private List<Dictionary<string, object>> ConvertToList(DataTable dt)
        {
            var list = new List<Dictionary<string, object>>();

            foreach (DataRow row in dt.Rows)
            {
                var dict = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    dict[col.ColumnName] = row[col];
                }
                list.Add(dict);
            }

            return list;
        }

    }
}
