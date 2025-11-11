using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PricingTool.API.Models;
using PricingTool.API.Models.Util;
using System.Data;

namespace PricingTool.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuggestionController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public SuggestionController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("get")]
        public async Task<ActionResult<List<string>>> GetSuggestion([FromBody] GetSuggestionRequestDto request)
        {
            var result = new List<string>();

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetSuggestion", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ViewName", request.ViewName);
                command.Parameters.AddWithValue("@FieldName", request.FieldName);
                command.Parameters.AddWithValue("@Filter", (object)request.Filter ?? DBNull.Value);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        if (!reader.IsDBNull(0))
                            result.Add(reader.GetValue(0).ToString());
                    }
                }
            }

            return Ok(result);
        }

        [HttpPost("getSmallTextFilter")]
        public async Task<ActionResult<List<string>>> GetSmallTextSuggestion([FromBody] GetSuggestionRequestDto request)
        {
            var result = new List<StringIdName>();

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetSuggestion", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ViewName", request.ViewName);
                command.Parameters.AddWithValue("@FieldName", request.FieldName);
                command.Parameters.AddWithValue("@Filter", (object)request.Filter ?? DBNull.Value);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        if (!reader.IsDBNull(0))
                        {
                            var value = reader.GetValue(0).ToString();
                            result.Add(new StringIdName { Id = value, Name = value });
                        }
                    }
                }
            }

            return Ok(result);
        }

        [HttpPost("getMinMax")]
        public async Task<ActionResult<MinMaxDto>> GetMinMax([FromBody] GetMinMaxRequestDto request)
        {
            MinMaxDto result = null;

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetMinMax", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ViewName", request.ViewName);
                command.Parameters.AddWithValue("@FieldName", request.FieldName);
                command.Parameters.AddWithValue("@Filter", (object)request.Filter ?? DBNull.Value);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        result = new MinMaxDto
                        {
                            Minimum = reader.IsDBNull(reader.GetOrdinal("Minimum")) ? 0 : reader.GetInt32(reader.GetOrdinal("Minimum")),
                            Maximum = reader.IsDBNull(reader.GetOrdinal("Maximum")) ? 0 : reader.GetInt32(reader.GetOrdinal("Maximum"))
                        };
                    }
                }
            }

            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}
