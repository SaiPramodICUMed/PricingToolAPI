using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PricingTool.API.Models.Inbox;
using System.ComponentModel;
using System.Data;
using System.Reflection;

namespace PricingTool.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InboxController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly ILogger<InboxController> _logger;
        public InboxController(ILogger<InboxController> logger, IConfiguration config)
        {
            _logger = logger;
            _config = config;
        }

        [HttpPost("inbox")]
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

        [HttpGet("taskCounts/{userId}")]
        public async Task<ActionResult<InboxTaskCounts>> GetInboxTaskCounts(int userId)
        {
            var result = new InboxTaskCounts();
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("sp_GetInboxTaskCounts", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserId", userId);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        result.Inbox = reader.GetInt32(reader.GetOrdinal("Inbox"));
                        result.InProgress = reader.GetInt32(reader.GetOrdinal("InProgress"));
                        result.Draft = reader.GetInt32(reader.GetOrdinal("Draft"));
                        result.AwaitingResults = reader.GetInt32(reader.GetOrdinal("AwaitingResults"));
                    }
                }
            }

            return Ok(result);
        }

        [HttpPost("getTaskValueByRole")]
        public async Task<ActionResult<List<TaskModel>>> GetTaskValueByRole([FromBody] GetTaskValueByRoleRequestDto request)
        {
            if (request == null)
                return BadRequest();

            var taskModel = new TaskModel();
            DateTime? startDate = DateTime.Now;
            DateTime? endDate = DateTime.Now.AddHours(24);
            var urgentTasks = new List<TaskValueByRoleDto>();
            
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetTaskValueByRole", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@countryId", request.CountryId);
                command.Parameters.AddWithValue("@startDate", startDate.HasValue ? (object)startDate.Value : DBNull.Value);
                command.Parameters.AddWithValue("@endDate", endDate.HasValue ? (object)endDate.Value : DBNull.Value);
                command.Parameters.AddWithValue("@userID", request.UserID);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    // resolve ordinals once
                    int valOrd = -1, nameOrd = -1, countOrd = -1;
                    try { valOrd = reader.GetOrdinal("Value"); } catch (IndexOutOfRangeException) { valOrd = -1; }
                    try { nameOrd = reader.GetOrdinal("ApprovalName"); } catch (IndexOutOfRangeException) { nameOrd = -1; }
                    try { countOrd = reader.GetOrdinal("TaskCount"); } catch (IndexOutOfRangeException) { countOrd = -1; }

                    while (await reader.ReadAsync())
                    {
                        var dto = new TaskValueByRoleDto
                        {
                            Value = (valOrd >= 0 && !reader.IsDBNull(valOrd)) ? reader.GetDecimal(valOrd) : (decimal?)null,
                            ApprovalName = (nameOrd >= 0 && !reader.IsDBNull(nameOrd)) ? reader.GetString(nameOrd) : string.Empty,
                            TaskCount = (countOrd >= 0 && !reader.IsDBNull(countOrd)) ? reader.GetInt32(countOrd) : 0
                        };

                        urgentTasks.Add(dto);
                    }
                }
            }


            var thisWeekTasks = new List<TaskValueByRoleDto>();
            startDate = endDate.Value.AddMinutes(1);
            endDate = null;
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetTaskValueByRole", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@countryId", request.CountryId);
                command.Parameters.AddWithValue("@startDate", startDate.HasValue ? (object)startDate.Value : DBNull.Value);
                command.Parameters.AddWithValue("@endDate", endDate.HasValue ? (object)endDate.Value : DBNull.Value);
                command.Parameters.AddWithValue("@userID", request.UserID);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    // resolve ordinals once
                    int valOrd = -1, nameOrd = -1, countOrd = -1;
                    try { valOrd = reader.GetOrdinal("Value"); } catch (IndexOutOfRangeException) { valOrd = -1; }
                    try { nameOrd = reader.GetOrdinal("ApprovalName"); } catch (IndexOutOfRangeException) { nameOrd = -1; }
                    try { countOrd = reader.GetOrdinal("TaskCount"); } catch (IndexOutOfRangeException) { countOrd = -1; }

                    while (await reader.ReadAsync())
                    {
                        var dto = new TaskValueByRoleDto
                        {
                            Value = (valOrd >= 0 && !reader.IsDBNull(valOrd)) ? reader.GetDecimal(valOrd) : (decimal?)null,
                            ApprovalName = (nameOrd >= 0 && !reader.IsDBNull(nameOrd)) ? reader.GetString(nameOrd) : string.Empty,
                            TaskCount = (countOrd >= 0 && !reader.IsDBNull(countOrd)) ? reader.GetInt32(countOrd) : 0
                        };

                        thisWeekTasks.Add(dto);
                    }
                }
            }



            var lateTasks = new List<TaskValueByRoleDto>();
            startDate = null;
            endDate = DateTime.Now;
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetTaskValueByRole", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@countryId", request.CountryId);
                command.Parameters.AddWithValue("@startDate", startDate.HasValue ? (object)startDate.Value : DBNull.Value);
                command.Parameters.AddWithValue("@endDate", endDate.HasValue ? (object)endDate.Value : DBNull.Value);
                command.Parameters.AddWithValue("@userID", request.UserID);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    // resolve ordinals once
                    int valOrd = -1, nameOrd = -1, countOrd = -1;
                    try { valOrd = reader.GetOrdinal("Value"); } catch (IndexOutOfRangeException) { valOrd = -1; }
                    try { nameOrd = reader.GetOrdinal("ApprovalName"); } catch (IndexOutOfRangeException) { nameOrd = -1; }
                    try { countOrd = reader.GetOrdinal("TaskCount"); } catch (IndexOutOfRangeException) { countOrd = -1; }

                    while (await reader.ReadAsync())
                    {
                        var dto = new TaskValueByRoleDto
                        {
                            Value = (valOrd >= 0 && !reader.IsDBNull(valOrd)) ? reader.GetDecimal(valOrd) : (decimal?)null,
                            ApprovalName = (nameOrd >= 0 && !reader.IsDBNull(nameOrd)) ? reader.GetString(nameOrd) : string.Empty,
                            TaskCount = (countOrd >= 0 && !reader.IsDBNull(countOrd)) ? reader.GetInt32(countOrd) : 0
                        };

                        lateTasks.Add(dto);
                    }
                }
            }


            int urgentNo = 0;
            int thisWeekNo = 0;
            int laterNo = 0;
            decimal? urgentValue = 0;
            decimal? thisWeekValue = 0;
            decimal? laterValue = 0;


            foreach (var task in urgentTasks)
            {
                urgentNo += task.TaskCount;
                urgentValue += task.Value == null ? 0 : task.Value;
            }
            foreach (var task in thisWeekTasks)
            {
                thisWeekNo += task.TaskCount;
                thisWeekValue += task.Value == null ? 0 : task.Value;
            }

            foreach (var task in lateTasks)
            {
                laterNo += task.TaskCount;
                laterValue += task.Value == null ? 0 : task.Value;
            }

            List<string> approvalNames = lateTasks.Select(m => m.ApprovalName).ToList();
            approvalNames.AddRange(thisWeekTasks.Select(m => m.ApprovalName).ToList());
            approvalNames.AddRange(urgentTasks.Select(m => m.ApprovalName).ToList());
            approvalNames = approvalNames.Distinct().ToList();

            int totalNo = urgentNo + thisWeekNo + laterNo;
            decimal? totalValue = urgentValue + thisWeekValue + laterValue;

            List<decimal?> urgentTasksCount = new List<decimal?>();
            List<decimal?> thisWeekTasksCount = new List<decimal?>();
            List<decimal?> laterTasks = new List<decimal?>();

            foreach (var appr in approvalNames)
            {
                var urgentByRole = urgentTasks.Find(u => u.ApprovalName == appr);
                var thisWeekByRole = thisWeekTasks.Find(u => u.ApprovalName == appr);
                var laterTaskByRole = lateTasks.Find(u => u.ApprovalName == appr);

                if (urgentByRole == null)
                {
                    urgentTasksCount.Add(0);
                }
                else
                {
                    urgentTasksCount.Add(urgentByRole.Value == null ? 0 : urgentByRole.Value);
                }

                if (thisWeekByRole == null)
                {
                    thisWeekTasksCount.Add(0);
                }
                else
                {
                    thisWeekTasksCount.Add(thisWeekByRole.Value == null ? 0 : thisWeekByRole.Value);
                }

                if (laterTaskByRole == null)
                {
                    laterTasks.Add(0);
                }
                else
                {
                    laterTasks.Add(laterTaskByRole.Value == null ? 0 : laterTaskByRole.Value);
                }
            }

            taskModel.approvalNames = approvalNames;
            taskModel.laterValue = laterValue;
            taskModel.urgentValue = urgentValue;
            taskModel.thisWeekValue = thisWeekValue;
            taskModel.totalNo = totalNo;
            taskModel.totalValue = totalValue;
            taskModel.urgentTasksCount = urgentTasksCount;
            taskModel.thisWeekTasksCount = thisWeekTasksCount;
            taskModel.laterTasks = laterTasks;

            return Ok(taskModel);
        }

        [HttpPost("getTaskSummary")]
        public async Task<ActionResult<TaskSummaryDto>> GetTaskSummary([FromBody] GetTaskSummaryRequestDto request)
        {
            if (request == null)
                return BadRequest();

            TaskSummaryDto dto = null;

            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetTaskSummary", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@TaskID", request.TaskID);
                command.Parameters.AddWithValue("@UserID", request.UserID);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        // Helper local function for safe reads
                        static T Get<T>(SqlDataReader r, string name)
                        {
                            try
                            {
                                var ord = r.GetOrdinal(name);
                                if (r.IsDBNull(ord)) return default;
                                return (T)r.GetFieldValue<T>(ord);
                            }
                            catch
                            {
                                return default;
                            }
                        }

                        dto = new TaskSummaryDto
                        {
                            TaskId = Get<int>(reader, "TaskId"),
                            TaskName = Get<string>(reader, "TaskName") ?? string.Empty,
                            SentToCustomerStatus = Get<int>(reader, "SentToCustomerStatus"),
                            SentToCustomerDate = Get<System.DateTime?>(reader, "SentToCustomerDate"),
                            FloorBreaks = Get<int>(reader, "FloorBreaks"),
                            FloorBreaksP = Get<decimal>(reader, "FloorBreaksP"),
                            NoTarget = Get<int>(reader, "NoTarget"),
                            AboveASP = Get<int>(reader, "AboveASP"),
                            BelowASP = Get<int>(reader, "BelowASP"),
                            SamePrice = Get<int>(reader, "SamePrice"),
                            SumPrevGrossSales = Get<decimal>(reader, "SumPrevGrossSales"),
                            SumNewGrossSales = Get<decimal>(reader, "SumNewGrossSales"),
                            SumPrevCashRebates = Get<decimal>(reader, "SumPrevCashRebates"),
                            SumSalesImpact = Get<decimal>(reader, "SumSalesImpact"),
                            SumPrevNetSales = Get<decimal>(reader, "SumPrevNetSales"),
                            SumNewNetSales = Get<decimal>(reader, "SumNewNetSales"),
                            SumPrevGrossMargin = Get<decimal>(reader, "SumPrevGrossMargin"),
                            SumNewGrossMargin = Get<decimal>(reader, "SumNewGrossMargin"),
                            SumPriceVariance = Get<decimal>(reader, "SumPriceVariance"),
                            SumVolumeVariance = Get<decimal>(reader, "SumVolumeVariance"),
                            SumUnsaleableVariance = Get<decimal>(reader, "SumUnsaleableVariance"),
                            SumNewItemsVariance = Get<decimal>(reader, "SumNewItemsVariance"),
                            SumGMVolumeVariance = Get<decimal>(reader, "SumGMVolumeVariance"),
                            SumGMPriceVariance = Get<decimal>(reader, "SumGMPriceVariance"),
                            SumGMNewItemsVariance = Get<decimal>(reader, "SumGMNewItemsVariance"),
                            SumGMUnSaleableVariance = Get<decimal>(reader, "SumGMUnSaleableVariance"),
                            SumGMTotalVariance = Get<decimal>(reader, "SumGMTotalVariance"),
                            SumPrevRebates = Get<decimal>(reader, "SumPrevRebates"),
                            SumNewRebates = Get<decimal>(reader, "SumNewRebates"),
                            SumPrevFreeVolImpact = Get<decimal>(reader, "SumPrevFreeVolImpact"),
                            SumNewFreeVolImpact = Get<decimal>(reader, "SumNewFreeVolImpact"),
                            TotalDiscount = Get<decimal>(reader, "TotalDiscount"),
                            Segment = Get<string>(reader, "Segment") ?? string.Empty,
                            SegmentId = Get<string>(reader, "SegmentId") ?? string.Empty,
                            TaskType = Get<string>(reader, "TaskType") ?? string.Empty,
                            Created = Get<System.DateTime?>(reader, "Created"),
                            AssignedDate = Get<System.DateTime?>(reader, "AssignedDate"),
                            AssigneeSubmitDate = Get<System.DateTime?>(reader, "AssigneeSubmitDate"),
                            OriginalCreatorName = Get<string>(reader, "OriginalCreatorName") ?? string.Empty,
                            UserWholeName = Get<string>(reader, "UserWholeName") ?? string.Empty,
                            GrossSalesOfAboveASP = Get<decimal>(reader, "GrossSalesOfAboveASP"),
                            GrossSalesOfSamePrice = Get<decimal>(reader, "GrossSalesOfSamePrice"),
                            GrossSalesOfBelowASP = Get<decimal>(reader, "GrossSalesOfBelowASP"),
                            GrossSalesOfFloorBreaks = Get<decimal>(reader, "GrossSalesOfFloorBreaks"),
                            ApprovalId = Get<int>(reader, "ApprovalId"),
                            ApprovalType = Get<int>(reader, "ApprovalType"),
                            HistoryStartDate = Get<int?>(reader, "HistoryStartDate"),
                            HistoryEndDate = Get<int?>(reader, "HistoryEndDate"),
                            HistoryMaxPeriod = Get<int?>(reader, "HistoryMaxPeriod"),
                            CreateTaskType = Get<int>(reader, "CreateTaskType"),
                            CountryName = Get<string>(reader, "CountryName") ?? string.Empty,
                            CountryId = Get<int>(reader, "CountryId"),
                            Samples = Get<int>(reader, "Samples"),
                            Lots = Get<int>(reader, "Lots"),
                            TotalItems = Get<int>(reader, "TotalItems"),
                            Status = Get<string>(reader, "Status") ?? string.Empty,
                            LastActedUser = Get<string>(reader, "LastActedUser") ?? string.Empty,
                            LastModifiedDate = Get<System.DateTime?>(reader, "LastModifiedDate"),
                            ItemsStatusInvalidPrices = Get<int>(reader, "ItemsStatusInvalidPrices"),
                            ItemsStatusUnsaleables = Get<int>(reader, "ItemsStatusUnsaleables"),
                            ItemsStatusFloorBreaks = Get<int>(reader, "ItemsStatusFloorBreaks"),
                            ItemsStatusNoTargets = Get<int>(reader, "ItemsStatusNoTargets"),
                            ItemsStatusMissingInputs = Get<int>(reader, "ItemsStatusMissingInputs"),
                            ItemsStatusMissingReasons = Get<int>(reader, "ItemsStatusMissingReasons"),
                            ItemsStatusTotalCount = Get<int>(reader, "ItemsStatusTotalCount"),
                            ItemsStatusChanged = Get<int>(reader, "ItemsStatusChanged"),
                            ItemsStatusGroupViolation = Get<int>(reader, "ItemsStatusGroupViolation"),
                            DealGuageFloor = Get<decimal>(reader, "DealGuageFloor"),
                            DealGuageTarget = Get<decimal>(reader, "DealGuageTarget"),
                            DealGuageNewGrossSales = Get<decimal>(reader, "DealGuageNewGrossSales"),
                            DealGuageCustomerSegmentAvg = Get<decimal>(reader, "DealGuageCustomerSegmentAvg"),
                            DealGuagePrice = Get<decimal>(reader, "DealGuagePrice"),
                            PriceDealDelta = Get<decimal>(reader, "PriceDealDelta"),
                            LotMode = Get<bool>(reader, "LotMode")
                        };
                    }
                }
            }

            if (dto == null)
                return NotFound();

            return Ok(dto);
        }

        // POST /api/tasks/markMailsAsRead
        [HttpPost("markMailsAsRead")]
        public async Task<ActionResult<MarkTaskMailsAsReadResponseDto>> MarkTaskMailsAsRead([FromBody] MarkTaskMailsAsReadRequestDto request)
        {
            if (request == null)
                return BadRequest();

            int returnCode = 0;

            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var command = new SqlCommand("sp_MarkTaskMailsAsReade", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Return value parameter (SP does "RETURN 1;")
                var returnParameter = new SqlParameter("@ReturnVal", SqlDbType.Int)
                {
                    Direction = ParameterDirection.ReturnValue
                };
                command.Parameters.Add(returnParameter);

                command.Parameters.AddWithValue("@TaskId", request.TaskId);
                command.Parameters.AddWithValue("@UserId", request.UserId);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();

                returnCode = returnParameter.Value == DBNull.Value ? 0 : Convert.ToInt32(returnParameter.Value);
            }
            catch (SqlException sqlEx)
            {
                // Optionally log sqlEx
                return StatusCode(500, new { error = "Database error marking mails as read.", detail = sqlEx.Message });
            }
            catch (Exception ex)
            {
                // Optionally log ex
                return StatusCode(500, new { error = "Unexpected error marking mails as read.", detail = ex.Message });
            }

            var response = new MarkTaskMailsAsReadResponseDto
            {
                ReturnCode = returnCode
            };

            return Ok(response);
        }

        // POST /api/tasks/getTaskDetails
        [HttpPost("getTaskDetails")]
        public async Task<ActionResult<TaskDetailsDto>> GetTaskDetails([FromBody] GetTaskDetailsRequestDto request)
        {
            if (request == null)
                return BadRequest();

            TaskDetailsDto dto = null;

            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            using (var command = new SqlCommand("sp_GetTaskDetails", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@TaskID", request.TaskID);
                command.Parameters.AddWithValue("@UserID", request.UserID);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        // local helper to safely read a column by name and return default(T) on any error
                        static T Get<T>(SqlDataReader r, string name)
                        {
                            try
                            {
                                var ord = r.GetOrdinal(name);
                                if (r.IsDBNull(ord)) return default;
                                return (T)r.GetFieldValue<T>(ord);
                            }
                            catch
                            {
                                return default;
                            }
                        }

                        dto = new TaskDetailsDto
                        {
                            TaskId = Get<int>(reader, "TaskId"),
                            CreatorId = Get<int>(reader, "CreatorId"),
                            ApprovalID = Get<int?>(reader, "ApprovalID"),
                            Email = Get<string>(reader, "Email") ?? string.Empty,
                            Comments = Get<string>(reader, "Comments") ?? string.Empty,
                            ContactNumber = Get<string>(reader, "ContactNumber") ?? string.Empty,
                            Address = Get<string>(reader, "Address") ?? string.Empty,
                            Contact = Get<string>(reader, "Contact") ?? string.Empty,
                            Name = Get<string>(reader, "Name") ?? string.Empty,
                            TaskTypeID = Get<int>(reader, "TaskTypeID"),
                            ExpiryDate = Get<DateTime?>(reader, "ExpiryDate"),
                            Immediately = Get<bool>(reader, "Immediately"),
                            StartDate = Get<DateTime?>(reader, "StartDate"),
                            Deadline = Get<DateTime?>(reader, "Deadline"),
                            Status = Get<string>(reader, "Status") ?? string.Empty,
                            TaskStatus = Get<string>(reader, "TaskStatus") ?? string.Empty,
                            CurrencyFormat = Get<string>(reader, "CurrencyFormat") ?? string.Empty,
                            CurrencyCode = Get<string>(reader, "CurrencyCode") ?? string.Empty,
                            NewCustomer = Get<bool>(reader, "NewCustomer"),
                            HistoryStartDate = Get<int?>(reader, "HistoryStartDate"),
                            HistoryEndDate = Get<int?>(reader, "HistoryEndDate"),
                            HistoryMaxPeriod = Get<int?>(reader, "HistoryMaxPeriod"),
                            CountryId = Get<int>(reader, "CountryId"),
                            CountryName = Get<string>(reader, "CountryName") ?? string.Empty,
                            CreateTaskType = Get<int>(reader, "CreateTaskType"),
                            CreatorViewAllSpots = Get<bool>(reader, "CreatorViewAllSpots"),
                            CustomerSegmentId = Get<int?>(reader, "CustomerSegmentId"),
                            CustomerSegment = Get<string>(reader, "CustomerSegment") ?? string.Empty,
                            LotMode = Get<bool>(reader, "LotMode"),
                            Created = Get<DateTime?>(reader, "Created"),
                            SecondaryDeadline = Get<DateTime?>(reader, "SecondaryDeadline"),
                            ItemCount = Get<int>(reader, "ItemCount"),
                            ShowLotNumbers = Get<bool>(reader, "ShowLotNumbers"),
                            ShowLotSubnumbers = Get<bool>(reader, "ShowLotSubnumbers"),
                            TenderReference = Get<string>(reader, "TenderReference") ?? string.Empty,
                            TenderType = Get<string>(reader, "TenderType") ?? string.Empty,
                            TenderExclusivity = Get<bool>(reader, "TenderExclusivity"),
                            TenderPriceQualityEnabled = Get<bool>(reader, "TenderPriceQualityEnabled"),
                            TenderPriceQualityValue = Get<decimal?>(reader, "TenderPriceQualityValue"),
                            TenderVolumeCommitment = Get<decimal?>(reader, "TenderVolumeCommitment"),
                            TenderStartImmediately = Get<bool>(reader, "TenderStartImmediately"),
                            TenderStartDate = Get<DateTime?>(reader, "TenderStartDate"),
                            TenderLength = Get<int?>(reader, "TenderLength"),
                            TenderExtensionOption = Get<bool>(reader, "TenderExtensionOption"),
                            TenderExtensionMultiplier = Get<decimal?>(reader, "TenderExtensionMultiplier"),
                            TenderExtensionMonths = Get<int?>(reader, "TenderExtensionMonths"),
                            TenderCustomDates = Get<bool>(reader, "TenderCustomDates"),
                            DeclineStatus = Get<string>(reader, "DeclineStatus") ?? string.Empty,
                            GPOName = Get<string>(reader, "GPOName") ?? string.Empty,
                            GPOProductDesc = Get<string>(reader, "GPOProductDesc") ?? string.Empty,
                            GPODealType = Get<string>(reader, "GPODealType") ?? string.Empty,
                            GPOAccessMultiplier = Get<decimal?>(reader, "GPOAccessMultiplier"),
                            GPOChannelMultiplier = Get<decimal?>(reader, "GPOChannelMultiplier"),
                            GPODealMiltiplier = Get<decimal?>(reader, "GPODealMiltiplier"),
                            GPOContractID = Get<int?>(reader, "GPOContractID"),
                            GPOModelCreated = Get<bool>(reader, "GPOModelCreated"),
                            LastModified = Get<DateTime?>(reader, "LastModified"),
                            LastActedUserId = Get<int?>(reader, "LastActedUserId"),
                            TaskTypeGroup = Get<string>(reader, "TaskTypeGroup") ?? string.Empty,
                            TaskType = Get<string>(reader, "TaskType") ?? string.Empty,
                            DirectIndirect = Get<int>(reader, "DirectIndirect"),
                            DirectIndirectName = Get<string>(reader, "DirectIndirectName") ?? string.Empty,
                            GPOPriceAgainst = Get<string>(reader, "GPOPriceAgainst") ?? string.Empty,
                            AdminFee = Get<decimal?>(reader, "AdminFee")
                        };
                    }
                }
            }

            if (dto == null)
                return NotFound();

            return Ok(dto);
        }
    }
}
