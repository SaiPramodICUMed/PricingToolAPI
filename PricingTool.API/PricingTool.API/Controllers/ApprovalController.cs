using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PricingTool.API.Models.Admin;

namespace PricingTool.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApprovalController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ApprovalController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("add")]
        public async Task<ActionResult<AddApprovalResponseDto>> AddApproval([FromBody] AddApprovalRequestDto request)
        {
            int result;

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_AddApproval", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ApprovalName", request.ApprovalName);
                command.Parameters.AddWithValue("@CountryID", request.CountryID);

                // Add return value parameter
                var returnParameter = new SqlParameter("@ReturnVal", System.Data.SqlDbType.Int);
                returnParameter.Direction = System.Data.ParameterDirection.ReturnValue;
                command.Parameters.Add(returnParameter);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                result = (int)returnParameter.Value;
            }

            return Ok(new AddApprovalResponseDto { Success = result == 1 });
        }

        [HttpPost("delete")]
        public async Task<ActionResult<DeleteApprovalResponseDto>> DeleteApproval([FromBody] DeleteApprovalRequestDto request)
        {
            int result;

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_DeleteApproval", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ApprovalID", request.ApprovalID);

                // Add return value parameter
                var returnParameter = new SqlParameter("@ReturnVal", System.Data.SqlDbType.Int);
                returnParameter.Direction = System.Data.ParameterDirection.ReturnValue;
                command.Parameters.Add(returnParameter);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                result = (int)returnParameter.Value;
            }

            return Ok(new DeleteApprovalResponseDto { Success = result == 1 });
        }

        [HttpPost("update")]
        public async Task<ActionResult<UpdateApprovalResponseDto>> UpdateApproval([FromBody] UpdateApprovalRequestDto request)
        {
            int result;

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_UpdateApproval", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ApprovalID", request.ApprovalID);
                command.Parameters.AddWithValue("@NewApprovalName", request.NewApprovalName);

                // Add return value parameter
                var returnParameter = new SqlParameter("@ReturnVal", System.Data.SqlDbType.Int);
                returnParameter.Direction = System.Data.ParameterDirection.ReturnValue;
                command.Parameters.Add(returnParameter);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                result = (int)returnParameter.Value;
            }

            return Ok(new UpdateApprovalResponseDto { Success = result == 1 });
        }
    }
}
