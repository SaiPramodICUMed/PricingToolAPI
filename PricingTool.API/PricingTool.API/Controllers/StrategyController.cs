using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PricingTool.API.Models.Strategy;
using PricingTool.API.Models.Strategy.TargetsAndFloors;
using System.Data;

namespace PricingTool.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StrategyController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public StrategyController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("getRoles/{countryId}")]
        public async Task<ActionResult<List<ApprovalRoleDto>>> GetApprovalRolesByCountryId(int countryId)
        {
            var result = new List<ApprovalRoleDto>();

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetApprovalRolesByCountryId", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@countryId", countryId);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result.Add(new ApprovalRoleDto
                        {
                            ApprovalId = reader.GetInt32(reader.GetOrdinal("ApprovalId")),
                            ApprovalLevel = reader.GetInt32(reader.GetOrdinal("ApprovalLevel")),
                            ApprovalName = reader["ApprovalName"] as string ?? "",
                            ApprovalDisplayName = reader["ApprovalDisplayName"] as string ?? "",
                            CountryName = reader["CountryName"] as string ?? ""
                        });
                    }
                }
            }

            return Ok(result);
        }

        [HttpGet("getRules/{countryId}")]
        public async Task<ActionResult<List<ApprovalRuleDto>>> GetApprovalRulesByCountryId(int countryId)
        {
            var result = new List<ApprovalRuleDto>();

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetApprovalRulesByCountryId", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@countryId", countryId);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result.Add(new ApprovalRuleDto
                        {
                            ApprovalRuleId = reader.GetInt32(reader.GetOrdinal("ApprovalRuleId")),
                            ApprovalId = reader.GetInt32(reader.GetOrdinal("ApprovalId")),
                            ApprovalName = reader["ApprovalName"] as string ?? "",
                            ApprovalControl = reader["ApprovalControl"] as string ?? "",
                            CountryId = reader.GetInt32(reader.GetOrdinal("CountryId")),
                            ControlCode = reader["ControlCode"] as string ?? "",
                            Parameter = reader.GetDecimal(reader.GetOrdinal("Parameter")),
                            CountryName = reader["CountryName"] as string ?? "",
                            ParameterType = reader.GetInt32(reader.GetOrdinal("ParameterType")),
                            ApprovalLevel = reader.GetInt32(reader.GetOrdinal("ApprovalLevel")),
                            HasTaskType = reader.GetInt32(reader.GetOrdinal("HasTaskType"))
                        });
                    }
                }
            }

            return Ok(result);
        }

        [HttpGet("getApprovals/{countryId}")]
        public async Task<ActionResult<List<ApprovalDto>>> GetApprovals(int countryId)
        {
            var result = new List<ApprovalDto>();

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetApprovals", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CountryId", countryId);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result.Add(new ApprovalDto
                        {
                            ApprovalId = reader.GetInt32(reader.GetOrdinal("ApprovalId")),
                            ApprovalName = reader["ApprovalName"] as string ?? "",
                            ApprovalLevel = reader.IsDBNull(reader.GetOrdinal("ApprovalLevel"))
                                            ? (int?)null
                                            : reader.GetInt32(reader.GetOrdinal("ApprovalLevel"))
                        });
                    }
                }
            }

            return Ok(result);
        }

        [HttpGet("getApprovalControls")]
        public async Task<ActionResult<List<ApprovalControlDto>>> GetApprovalControls()
        {
            var result = new List<ApprovalControlDto>();

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetApprovalControls", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result.Add(new ApprovalControlDto
                        {
                            ControlCode = reader["ControlCode"] as string ?? "",
                            Name = reader["Name"] as string ?? "",
                            ParameterType = reader["ParameterType"] as string ?? ""
                        });
                    }
                }
            }

            return Ok(result);
        }

        [HttpPost("getAllSegments")]
        public async Task<ActionResult<List<SegmentDto>>> GetAllSegments([FromBody] GetAllSegmentsRequestDto request)
        {
            var result = new List<SegmentDto>();

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetAllSegments", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CountryId", request.CountryId);
                command.Parameters.AddWithValue("@Deleted", request.Deleted);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result.Add(new SegmentDto
                        {
                            SegmentId = reader.GetInt32(reader.GetOrdinal("SegmentId")),
                            SegmentName = reader["SegmentName"] as string ?? "",
                            CountryName = reader["CountryName"] as string ?? "",
                            SegmentTypeName = reader["SegmentTypeName"] as string ?? "",
                            Reference = reader["Reference"] as string ?? "",
                            CountryId = reader.GetInt32(reader.GetOrdinal("CountryId")),
                            SegmentTypeId = reader.GetInt32(reader.GetOrdinal("SegmentTypeId")),
                            Deleted = reader.GetBoolean(reader.GetOrdinal("Deleted")),
                            // Map other fields as needed
                        });
                    }
                }
            }

            return Ok(result);
        }

        [HttpPost("getSummaryDataForSegments")]
        public async Task<ActionResult<List<SegmentSummaryDto>>> GetSummaryDataForSegments([FromBody] GetSummaryDataForSegmentsRequestDto request)
        {
            var result = new List<SegmentSummaryDto>();

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetSummaryDataForSegments", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@segmentType", request.SegmentType);
                command.Parameters.AddWithValue("@valueType", request.ValueType);
                command.Parameters.AddWithValue("@userID", request.UserId);
                command.Parameters.AddWithValue("@selectedCountryID", (object?)request.SelectedCountryId ?? System.DBNull.Value);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result.Add(new SegmentSummaryDto
                        {
                            SegmentName = reader["SegmentName"] as string ?? "",
                            Value = reader.IsDBNull(reader.GetOrdinal("Value")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Value")),
                        });
                    }
                }
            }

            return Ok(result);
        }

        [HttpPost("getSummaryData")]
        public async Task<ActionResult<List<CustomerSegmentSummaryDto>>> GetAllCustomersBySegmentType([FromBody] GetAllCustomersBySegmentTypeRequestDto request)
        {
            var result = new List<CustomerSegmentSummaryDto>();

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetAllCustomersBySegmentType", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@segmentType", request.SegmentType);
                command.Parameters.AddWithValue("@userID", request.UserId);
                command.Parameters.AddWithValue("@selectedCountryID", (object?)request.SelectedCountryId ?? System.DBNull.Value);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result.Add(new CustomerSegmentSummaryDto
                        {
                            CustomerCount = reader.IsDBNull(reader.GetOrdinal("CustomerCount")) ? 0 : reader.GetInt32(reader.GetOrdinal("CustomerCount")),
                            GrossSales = reader.IsDBNull(reader.GetOrdinal("GrossSales")) ? 0 : reader.GetDecimal(reader.GetOrdinal("GrossSales")),
                            GM = reader.IsDBNull(reader.GetOrdinal("GM")) ? 0 : reader.GetDecimal(reader.GetOrdinal("GM")),
                            GMPerc = reader.IsDBNull(reader.GetOrdinal("GMPerc")) ? 0 : reader.GetDecimal(reader.GetOrdinal("GMPerc"))
                        });
                    }
                }
            }

            return Ok(result);
        }

        [HttpGet("getTargetHistory/{countryId}")]
        public async Task<ActionResult<List<TargetHistoryDto>>> GetTargetsHistory(int countryId)
        {
            var result = new List<TargetHistoryDto>();

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetTargetsHistory", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CountryId", countryId);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result.Add(new TargetHistoryDto
                        {
                            TargetAndSalesUpdateHistoryId = reader.GetInt32(reader.GetOrdinal("TargetAndSalesUpdateHistoryId")),
                            UpdateDate = reader.GetDateTime(reader.GetOrdinal("UpdateDate"))
                        });
                    }
                }
            }

            return Ok(result);
        }

        [HttpGet("getTargetHistoryById")]
        public async Task<ActionResult<TargetHistoryDto>> GetTargetsHistoryById([FromQuery] int targetUpdateID, [FromQuery] int userID)
        {
            TargetHistoryDto result = null;

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetTargetsHistoryByID", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@targetUpdateID", targetUpdateID);
                command.Parameters.AddWithValue("@userID", userID);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        result = new TargetHistoryDto
                        {
                            TargetAndSalesUpdateHistoryId = reader.GetInt32(reader.GetOrdinal("TargetAndSalesUpdateHistoryId")),
                            UpdateDate = reader.GetDateTime(reader.GetOrdinal("UpdateDate"))
                        };
                    }
                }
            }

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("getTargetData")]
        public async Task<IActionResult> GetTargetData([FromQuery] int targetUpdateID, [FromQuery] int userID)
        {
            try
            {
                // Configure SQL
                await using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                await using var command = new SqlCommand("sp_GetTargetData", connection)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 300 // 5 minutes, can adjust based on data size
                };

                command.Parameters.AddWithValue("@targetUpdateID", targetUpdateID);
                command.Parameters.AddWithValue("@userID", userID);

                await connection.OpenAsync();

                // ✅ Remove SequentialAccess so we can read by column name safely
                await using var reader = await command.ExecuteReaderAsync();

                // Initialize Aspose workbook
                var workbook = new Aspose.Cells.Workbook();
                var worksheet = workbook.Worksheets[0];
                var cells = worksheet.Cells;

                int row = 0;

                // =============================
                // 🧱 Write Excel Header
                // =============================
                string[] headers = new[]
                {
            "№", "Item", "Description", "Segment Name",
            "SegmentTargetPrice", "SegmentFloorSales",
            "SegmentFloorManager", "MarginFloorSales", "MarginFloorManager"
        };

                for (int i = 0; i < headers.Length; i++)
                {
                    cells[row, i].PutValue(headers[i]);
                    var style = cells[row, i].GetStyle();
                    style.Font.IsBold = true;
                    style.ForegroundColor = System.Drawing.Color.LightGray;
                    style.Pattern = Aspose.Cells.BackgroundType.Solid;
                    cells[row, i].SetStyle(style);
                }

                row = 1;

                // =============================
                // 📄 Stream Data Row by Row
                // =============================
                while (await reader.ReadAsync())
                {
                    cells[row, 0].PutValue(row);
                    cells[row, 1].PutValue(reader["Item"]?.ToString());
                    cells[row, 2].PutValue(reader["Description"]?.ToString());
                    cells[row, 3].PutValue(reader["SegmentName"]?.ToString());
                    cells[row, 4].PutValue(reader["SegmentTargetPrice"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["SegmentTargetPrice"]));
                    cells[row, 5].PutValue(reader["SegmentFloorSales"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["SegmentFloorSales"]));
                    cells[row, 6].PutValue(reader["SegmentFloorManager"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["SegmentFloorManager"]));
                    cells[row, 7].PutValue(reader["MarginFloorSales"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["MarginFloorSales"]));
                    cells[row, 8].PutValue(reader["MarginFloorManager"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["MarginFloorManager"]));

                    row++;

                    // Optional: Flush rows occasionally for memory stability on very large datasets
                    if (row % 5000 == 0)
                        await Task.Yield();
                }

                // =============================
                // 🪄 Format & Save
                // =============================
                worksheet.AutoFitColumns();

                for (int i = 0; i < headers.Length; i++)
                {
                    var currentWidth = worksheet.Cells.GetColumnWidth(i);
                    worksheet.Cells.SetColumnWidth(i, currentWidth + 5);
                }

                using var stream = new MemoryStream();
                workbook.Save(stream, Aspose.Cells.SaveFormat.Xlsx);
                stream.Position = 0;

                string fileName = $"TargetData_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

                return File(
                    stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileName
                );
            }
            catch (Exception ex)
            {
                // 🔥 Log the error and return generic failure message
                return StatusCode(500, "Error generating Excel file. Please try again later.");
            }
        }

        [HttpGet("getMissingApprovalsByCountry")]
        public async Task<ActionResult<List<ApprovalDto>>> GetMissingApprovalsByCountry([FromQuery] int countryId)
        {
            var results = new List<ApprovalDto>();

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetMissingApprovals", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CountryId", countryId);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var dto = new ApprovalDto
                        {
                            ApprovalId = reader.GetInt32(reader.GetOrdinal("ApprovalId")),
                            ApprovalName = reader.IsDBNull(reader.GetOrdinal("ApprovalName"))
                                           ? null
                                           : reader.GetString(reader.GetOrdinal("ApprovalName"))
                        };
                        results.Add(dto);
                    }
                }
            }

            if (results.Count == 0)
                return NotFound();

            return Ok(results);
        }

        [HttpPost("getSegmentsByType")]
        public async Task<ActionResult<List<SegmentDto>>> GetSegmentsByType([FromBody] GetSegmentsByTypeRequestDto request)
        {
            var result = new List<SegmentDto>();

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetSegmentsByType", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@segmentTypeId", request.SegmentTypeId);
                command.Parameters.AddWithValue("@countryID", request.CountryId);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        // Directly read columns using the expected names (no TryGetOrdinal helper)
                        // Note: these GetOrdinal calls will throw IndexOutOfRangeException if the column name doesn't exist
                        var segmentIdOrdinal = reader.GetOrdinal("SegmentId");
                        var segmentNameOrdinal = reader.GetOrdinal("SegmentName");
                        var countryNameOrdinal = reader.GetOrdinal("CountryName");
                        var referenceOrdinal = reader.GetOrdinal("Reference");
                        var countryIdOrdinal = reader.GetOrdinal("CountryId");
                        var segmentTypeIdOrdinal = reader.GetOrdinal("SegmentTypeId");
                        var deletedOrdinal = reader.GetOrdinal("Deleted");

                        var dto = new SegmentDto
                        {
                            SegmentId = reader.IsDBNull(segmentIdOrdinal) ? 0 : reader.GetInt32(segmentIdOrdinal),
                            SegmentName = reader.IsDBNull(segmentNameOrdinal) ? string.Empty : reader.GetString(segmentNameOrdinal),
                            CountryName = reader.IsDBNull(countryNameOrdinal) ? string.Empty : reader.GetString(countryNameOrdinal),
                            Reference = reader.IsDBNull(referenceOrdinal) ? string.Empty : reader.GetString(referenceOrdinal),
                            CountryId = reader.IsDBNull(countryIdOrdinal) ? 0 : reader.GetInt32(countryIdOrdinal),
                            SegmentTypeId = reader.IsDBNull(segmentTypeIdOrdinal) ? 0 : reader.GetInt32(segmentTypeIdOrdinal),
                            Deleted = reader.IsDBNull(deletedOrdinal) ? false : reader.GetBoolean(deletedOrdinal)
                        };

                        result.Add(dto);
                    }
                }
            }

            return Ok(result);
        }

        [HttpPost("addAccountToSegment")]
        public async Task<ActionResult<AddAccountToSegmentResponseDto>> AddAccountToSegment([FromBody] AddAccountToSegmentRequestDto request)
        {
            string status = string.Empty;

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_AddAccountToSegment", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ID", request.ID);
                command.Parameters.AddWithValue("@SegmentID", request.Segment);
                command.Parameters.AddWithValue("@SegmentType", request.SegmentType ?? "1");

                await connection.OpenAsync();

                // The stored procedure does "SELECT @status;" at the end,
                // so ExecuteScalarAsync will return that value (or null).
                var scalar = await command.ExecuteScalarAsync();
                status = scalar == null || scalar == DBNull.Value ? string.Empty : scalar.ToString();
            }

            var response = new AddAccountToSegmentResponseDto
            {
                Status = status,
                Success = string.Equals(status, "ok", System.StringComparison.OrdinalIgnoreCase)
            };

            return Ok(response);
        }

        [HttpPost("savePromoItem")]
        public async Task<ActionResult<PromoSaveResponseDto>> SavePromo([FromBody] PromoSaveRequestDto request)
        {
            int returnCode;

            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            using var command = new SqlCommand("sp_promo_save", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            // Scalar / return value parameter (SP uses RETURN 1;)
            var returnParameter = new SqlParameter("@ReturnVal", SqlDbType.Int)
            {
                Direction = ParameterDirection.ReturnValue
            };
            command.Parameters.Add(returnParameter);

            // regular params
            command.Parameters.AddWithValue("@PromoItemID", request.PromoItemID);
            command.Parameters.AddWithValue("@CountryID", request.CountryID);
            command.Parameters.AddWithValue("@Name", (object)request.Name ?? DBNull.Value);
            command.Parameters.AddWithValue("@Description", (object)request.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@Numerator", request.Numerator);
            command.Parameters.AddWithValue("@Denominator", request.Denominator);
            command.Parameters.AddWithValue("@ValueType", request.ValueType);
            command.Parameters.AddWithValue("@HasPromoVolume", request.HasPromoVolume);
            command.Parameters.AddWithValue("@IsPriceEditable", request.IsPriceEditable);
            command.Parameters.AddWithValue("@AllowCustomVolume", request.AllowCustomVolume);
            command.Parameters.AddWithValue("@PromoLimit1", request.PromoLimit1);
            command.Parameters.AddWithValue("@PromoLimit2", request.PromoLimit2);
            command.Parameters.AddWithValue("@PromoLimit3", request.PromoLimit3);
            command.Parameters.AddWithValue("@PromoLimit4", request.PromoLimit4);
            command.Parameters.AddWithValue("@StartDate", (object)request.StartDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@EndDate", (object)request.EndDate ?? DBNull.Value);

            // table-valued parameters (LIST_INT READONLY) — convert List<int> -> DataTable with column "Item"
            command.Parameters.Add(CreateStructuredParameter("@ItemIDs", request.ItemIDs));
            command.Parameters.Add(CreateStructuredParameter("@Pricelists", request.Pricelists));
            command.Parameters.Add(CreateStructuredParameter("@Segments", request.Segments));

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            returnCode = returnParameter.Value == DBNull.Value ? 0 : Convert.ToInt32(returnParameter.Value);

            var response = new PromoSaveResponseDto
            {
                Success = returnCode == 1,
                ReturnCode = returnCode
            };

            return Ok(response);
        }
        private SqlParameter CreateStructuredParameter(string paramName, List<int> items)
        {
            var table = new DataTable();
            table.Columns.Add("Item", typeof(int)); // LIST_INT commonly has a single column named "Item"
            if (items != null && items.Count > 0)
            {
                foreach (var i in items)
                    table.Rows.Add(i);
            }

            var param = new SqlParameter(paramName, SqlDbType.Structured)
            {
                TypeName = "dbo.LIST_INT", // adjust schema/name if your user-defined table type uses a different name
                Value = table
            };

            return param;
        }


        //[HttpPost("updateOrder")]
        //public async Task<ActionResult<UpdateCompetitorsOrderResponseDto>> UpdateCompetitorsOrder([FromBody] UpdateCompetitorsOrderRequestDto request)
        //{
        //    int rowsAffected;

        //    using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        //    using var command = new SqlCommand("sp_UpdateCompetitorsOrder", connection)
        //    {
        //        CommandType = CommandType.StoredProcedure
        //    };

        //    // Return value
        //    var returnParameter = new SqlParameter("@ReturnVal", SqlDbType.Int)
        //    {
        //        Direction = ParameterDirection.ReturnValue
        //    };
        //    command.Parameters.Add(returnParameter);

        //    // TVP for CompetitorIDs (LIST_INT)
        //    command.Parameters.Add(CreateStructuredParameter("@CompetitorIDs", request.CompetitorIDs));

        //    // Other parameters
        //    command.Parameters.AddWithValue("@UserId", request.UserId);
        //    command.Parameters.AddWithValue("@CountryID", request.CountryID);

        //    await connection.OpenAsync();
        //    await command.ExecuteNonQueryAsync();

        //    rowsAffected = returnParameter.Value == DBNull.Value ? 0 : Convert.ToInt32(returnParameter.Value);

        //    var response = new UpdateCompetitorsOrderResponseDto
        //    {
        //        RowsAffected = rowsAffected
        //    };

        //    return Ok(response);
        //}

        [HttpPost("updateCompetitor")]
        public async Task<ActionResult<UpdateCompetitorResponseDto>> UpdateCompetitor([FromBody] UpdateCompetitorRequestDto request)
        {
            if (request == null)
                return BadRequest();

            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            using var command = new SqlCommand("sp_UpdateCompetitor", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            // Return value parameter (stored proc uses RETURN @@ROWCOUNT)
            var returnParameter = new SqlParameter("@ReturnVal", SqlDbType.Int)
            {
                Direction = ParameterDirection.ReturnValue
            };
            command.Parameters.Add(returnParameter);

            // Stored-proc parameters
            command.Parameters.AddWithValue("@CompetitorId", request.CompetitorId);
            command.Parameters.AddWithValue("@CompetitorName", (object)request.CompetitorName ?? DBNull.Value);
            command.Parameters.AddWithValue("@UserId", request.UserId);
            command.Parameters.AddWithValue("@CountryId", request.CountryId);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            var rowsAffected = returnParameter.Value == DBNull.Value ? 0 : Convert.ToInt32(returnParameter.Value);

            var response = new UpdateCompetitorResponseDto
            {
                RowsAffected = rowsAffected
            };

            return Ok(response);
        }

        [HttpPost("addCompetitor")]
        public async Task<ActionResult<AddCompetitorResponseDto>> AddCompetitor([FromBody] AddCompetitorRequestDto request)
        {
            if (request == null)
                return BadRequest();

            int newId = 0;

            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            using var command = new SqlCommand("sp_AddCompetitor", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            // Return value parameter (stored proc returns new CompetitorID via RETURN)
            var returnParameter = new SqlParameter("@ReturnVal", SqlDbType.Int)
            {
                Direction = ParameterDirection.ReturnValue
            };
            command.Parameters.Add(returnParameter);

            // Stored-proc parameters
            command.Parameters.AddWithValue("@CompetitorName", (object)request.CompetitorName ?? DBNull.Value);
            command.Parameters.AddWithValue("@UserId", request.UserId);
            command.Parameters.AddWithValue("@CountryId", request.CountryId);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            newId = returnParameter.Value == DBNull.Value ? 0 : Convert.ToInt32(returnParameter.Value);

            var response = new AddCompetitorResponseDto
            {
                CreatedCompetitorId = newId,
                Success = newId > 0
            };

            return Ok(response);
        }

        [HttpPost("deleteCompetitor")]
        public async Task<ActionResult<DeleteCompetitorResponseDto>> DeleteCompetitor([FromBody] DeleteCompetitorRequestDto request)
        {
            if (request == null)
                return BadRequest();

            int rowsAffected;

            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            using var command = new SqlCommand("sp_DeleteCompetitor", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            // Return value parameter (stored proc returns @@ROWCOUNT via RETURN)
            var returnParameter = new SqlParameter("@ReturnVal", SqlDbType.Int)
            {
                Direction = ParameterDirection.ReturnValue
            };
            command.Parameters.Add(returnParameter);

            // Stored-proc parameters
            command.Parameters.AddWithValue("@UserId", request.UserId);
            command.Parameters.AddWithValue("@CompetitorId", request.CompetitorId);
            command.Parameters.AddWithValue("@CountryId", request.CountryId);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            rowsAffected = returnParameter.Value == DBNull.Value ? 0 : Convert.ToInt32(returnParameter.Value);

            var response = new DeleteCompetitorResponseDto
            {
                RowsAffected = rowsAffected
            };

            return Ok(response);
        }

        [HttpPost("addApprovalRule")]
        public async Task<ActionResult<AddApprovalRuleResponseDto>> AddApprovalRule([FromBody] AddApprovalRuleRequestDto request)
        {
            if (request == null)
                return BadRequest();

            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            using var command = new SqlCommand("sp_AddApprovalRule", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            // Return value parameter - stored proc returns ApprovalRuleID (or 0)
            var returnParameter = new SqlParameter("@ReturnVal", SqlDbType.Int)
            {
                Direction = ParameterDirection.ReturnValue
            };
            command.Parameters.Add(returnParameter);

            // Stored-proc parameters
            command.Parameters.AddWithValue("@CountryId", request.CountryId);
            command.Parameters.AddWithValue("@ApprovalId", request.ApprovalId);
            command.Parameters.AddWithValue("@ControlCode", (object)request.ControlCode ?? DBNull.Value);
            command.Parameters.AddWithValue("@Parameter", request.Parameter);
            command.Parameters.AddWithValue("@Level", request.Level.HasValue ? (object)request.Level.Value : DBNull.Value);

            // TVP for TaskTypeIDs (LIST_INT)
            command.Parameters.Add(CreateStructuredParameter("@TaskTypeIDs", request.TaskTypeIDs));

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            var approvalRuleId = returnParameter.Value == DBNull.Value ? 0 : Convert.ToInt32(returnParameter.Value);

            var response = new AddApprovalRuleResponseDto
            {
                ApprovalRuleId = approvalRuleId
            };

            return Ok(response);
        }

        [HttpPost("updateApprovalRule")]
        public async Task<ActionResult<UpdateApprovalRuleResponseDto>> UpdateApprovalRule([FromBody] UpdateApprovalRuleRequestDto request)
        {
            if (request == null)
                return BadRequest();

            string message;

            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            using var command = new SqlCommand("sp_UpdateApprovalRule", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            // Stored-proc parameters
            command.Parameters.AddWithValue("@UserID", request.UserID);
            command.Parameters.AddWithValue("@ApprovalRuleID", request.ApprovalRuleID);
            command.Parameters.AddWithValue("@Parameter", request.Parameter);
            command.Parameters.AddWithValue("@Level", request.Level);

            await connection.OpenAsync();

            // The stored procedure does "SELECT 'success'" -> ExecuteScalarAsync returns that value
            var scalar = await command.ExecuteScalarAsync();
            message = scalar == null || scalar == DBNull.Value ? string.Empty : scalar.ToString();

            var response = new UpdateApprovalRuleResponseDto
            {
                Success = string.Equals(message, "success", StringComparison.OrdinalIgnoreCase),
                Message = message
            };

            return Ok(response);
        }

        [HttpPost("deleteApprovalRule")]
        public async Task<ActionResult<DeleteApprovalRuleResponseDto>> DeleteApprovalRule([FromBody] DeleteApprovalRuleRequestDto request)
        {
            if (request == null)
                return BadRequest();

            int returnCode;

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_DeleteApproval", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                // SP returns 1 (committed) or 0 (rolled back / error) via RETURN
                var returnParameter = new SqlParameter("@ReturnVal", SqlDbType.Int)
                {
                    Direction = ParameterDirection.ReturnValue
                };
                command.Parameters.Add(returnParameter);

                command.Parameters.AddWithValue("@ApprovalID", request.ApprovalID);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();

                returnCode = returnParameter.Value == DBNull.Value ? 0 : Convert.ToInt32(returnParameter.Value);
            }

            return Ok(new DeleteApprovalRuleResponseDto { ReturnCode = returnCode });
        }

        [HttpPost("getSegmentTypes")]
        public async Task<ActionResult<List<SegmentTypeDto>>> GetSegmentTypes([FromBody] GetSegmentTypesRequestDto request)
        {
            if (request == null)
                return BadRequest();

            var result = new List<SegmentTypeDto>();

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetSegmentTypes", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CountryID", request.CountryID);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    // Pre-resolve ordinals so we only call GetOrdinal once per column
                    var segTypeIdOrdinal = reader.GetOrdinal("SegmentTypeId");
                    // lkpSegmentType might expose different name for the display column; try common name
                    int segTypeNameOrdinal;
                    try { segTypeNameOrdinal = reader.GetOrdinal("SegmentTypeName"); }
                    catch (IndexOutOfRangeException) { segTypeNameOrdinal = reader.GetOrdinal("Name"); }

                    int descOrdinal;
                    try { descOrdinal = reader.GetOrdinal("Description"); }
                    catch (IndexOutOfRangeException) { descOrdinal = -1; }

                    while (await reader.ReadAsync())
                    {
                        var dto = new SegmentTypeDto
                        {
                            SegmentTypeId = reader.IsDBNull(segTypeIdOrdinal) ? 0 : reader.GetInt32(segTypeIdOrdinal),
                            SegmentTypeName = reader.IsDBNull(segTypeNameOrdinal) ? string.Empty : reader.GetString(segTypeNameOrdinal),
                            Description = descOrdinal >= 0 && !reader.IsDBNull(descOrdinal) ? reader.GetString(descOrdinal) : string.Empty
                        };

                        result.Add(dto);
                    }
                }
            }

            return Ok(result);
        }

        [HttpPost("addNewSegment")]
        public async Task<ActionResult<AddNewSegmentResponseDto>> AddNewSegment([FromBody] AddNewSegmentRequestDto request)
        {
            if (request == null)
                return BadRequest();

            string message;

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_AddNewSegment", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@segmentTypeId", request.SegmentTypeId);
                command.Parameters.AddWithValue("@segmentName", (object)request.SegmentName ?? DBNull.Value);
                command.Parameters.AddWithValue("@countryId", (object)request.CountryId ?? DBNull.Value);

                await connection.OpenAsync();

                // The stored procedure SELECTs a single @result string at the end -> use ExecuteScalarAsync
                var scalar = await command.ExecuteScalarAsync();
                message = scalar == null || scalar == DBNull.Value ? string.Empty : scalar.ToString();
            }

            var response = new AddNewSegmentResponseDto
            {
                Message = message
            };

            return Ok(response);
        }
        [HttpPost("deleteSegment")]
        public async Task<ActionResult<DeleteSegmentResponseDto>> DeleteSegment([FromBody] DeleteSegmentRequestDto request)
        {
            if (request == null)
                return BadRequest();

            int returnCode = 0;

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_DeleteSegment", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                var returnParam = new SqlParameter("@ReturnVal", SqlDbType.Int)
                {
                    Direction = ParameterDirection.ReturnValue
                };
                command.Parameters.Add(returnParam);

                command.Parameters.AddWithValue("@segmentID", request.SegmentID);
                command.Parameters.AddWithValue("@newSegmentID", request.NewSegmentID);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();

                returnCode = returnParam.Value == DBNull.Value ? 0 : Convert.ToInt32(returnParam.Value);
            }

            var response = new DeleteSegmentResponseDto
            {
                ReturnCode = returnCode
            };

            return Ok(response);
        }

        [HttpPost("renameSegment")]
        public async Task<ActionResult<RenameSegmentResponseDto>> RenameSegment([FromBody] RenameSegmentRequestDto request)
        {
            if (request == null)
                return BadRequest();

            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                using var command = new SqlCommand("sp_RenameSegment", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@segmentCurrentId", request.SegmentCurrentId);
                command.Parameters.AddWithValue("@segmentNewName", (object)request.SegmentNewName ?? DBNull.Value);

                await connection.OpenAsync();
                var rowsAffected = await command.ExecuteNonQueryAsync();

                var response = new RenameSegmentResponseDto
                {
                    RowsAffected = rowsAffected,
                    Success = rowsAffected > 0
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                // Log the exception as appropriate for your app (logger omitted here for brevity)
                return StatusCode(500, new { error = "An error occurred while renaming the segment.", detail = ex.Message });
            }
        }

        [HttpPost("activateSegment")]
        public async Task<ActionResult<ActivateSegmentResponseDto>> ActivateSegment([FromBody] ActivateSegmentRequestDto request)
        {
            if (request == null)
                return BadRequest();

            if (request.SegmentID <= 0)
                return BadRequest("SegmentID must be a positive integer.");

            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                using var command = new SqlCommand("sp_ActivateSegment", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@SegmentID", request.SegmentID);

                await connection.OpenAsync();
                var rowsAffected = await command.ExecuteNonQueryAsync();

                var response = new ActivateSegmentResponseDto
                {
                    RowsAffected = rowsAffected,
                    Success = rowsAffected > 0
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                // Consider logging ex here using your ILogger
                return StatusCode(500, new { error = "An error occurred activating the segment.", detail = ex.Message });
            }
        }

        [HttpPost("getSegmentsExceptOne")]
        public async Task<ActionResult<List<SegmentDto>>> GetSegmentsExceptOne([FromBody] GetSegmentsExceptOneRequestDto request)
        {
            if (request == null)
                return BadRequest();

            var result = new List<SegmentDto>();

            try
            {
                using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                using (var command = new SqlCommand("sp_GetSegmentsExceptOne", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CountryId", request.CountryId);
                    command.Parameters.AddWithValue("@SegmentId", request.SegmentId);

                    await connection.OpenAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        // Resolve ordinals (expects the SP result to include these exact column names)
                        var segIdOrd = reader.GetOrdinal("SegmentId");
                        var segNameOrd = reader.GetOrdinal("SegmentName");
                        var segTypeIdOrd = reader.GetOrdinal("SegmentTypeId");
                        var segTypeNameOrd = reader.GetOrdinal("SegmentTypeName");
                        var countryIdOrd = reader.GetOrdinal("CountryId");
                        var countryNameOrd = reader.GetOrdinal("CountryName");
                        var referenceOrd = reader.GetOrdinal("Reference");
                        var deletedOrd = reader.GetOrdinal("Deleted");

                        while (await reader.ReadAsync())
                        {
                            var dto = new SegmentDto
                            {
                                SegmentId = reader.IsDBNull(segIdOrd) ? 0 : reader.GetInt32(segIdOrd),
                                SegmentName = reader.IsDBNull(segNameOrd) ? string.Empty : reader.GetString(segNameOrd),
                                SegmentTypeId = reader.IsDBNull(segTypeIdOrd) ? 0 : reader.GetInt32(segTypeIdOrd),
                                SegmentTypeName = reader.IsDBNull(segTypeNameOrd) ? string.Empty : reader.GetString(segTypeNameOrd),
                                CountryId = reader.IsDBNull(countryIdOrd) ? 0 : reader.GetInt32(countryIdOrd),
                                CountryName = reader.IsDBNull(countryNameOrd) ? string.Empty : reader.GetString(countryNameOrd),
                                Reference = reader.IsDBNull(referenceOrd) ? string.Empty : reader.GetString(referenceOrd),
                                Deleted = reader.IsDBNull(deletedOrd) ? false : reader.GetBoolean(deletedOrd)
                            };

                            result.Add(dto);
                        }
                    }
                }

                return Ok(result);
            }
            catch (SqlException sqlEx)
            {
                // Log sqlEx as appropriate (logger not shown here). Return 500 with minimal info.
                return StatusCode(500, new { error = "Database error while fetching segments.", detail = sqlEx.Message });
            }
            catch (System.Exception ex)
            {
                // Generic error handling
                return StatusCode(500, new { error = "Unexpected error while fetching segments.", detail = ex.Message });
            }
        }
    }
}
