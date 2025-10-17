using System.Data;
using System.Data.SqlClient;
using RLI.Enterprise.DPF_Lookup.Data.Base;
using RLI.Enterprise.DPF_Lookup.Interfaces;
using RLI.Enterprise.DPF_Lookup.Shared.Models;
using Serilog;

namespace RLI.Enterprise.DPF_Lookup.Data
{
    public class DpfDataAccess : SqlDataAccessBase, IDpfDataAccess
    {
        private readonly string _connectionString;
        private readonly IConfiguration _configuration;

        public DpfDataAccess(IConfiguration configuration) : base(configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _connectionString = ConnectionUtil.GetConnectionString("DocProd", configuration)
                                ?? throw new InvalidOperationException("Failed to retrieve DocProd connection string");
        }

        public async Task<List<DpfRequestListItem>> GetDpfRequests(DpfSearchEntity dpfSearchEntity)
        {
            CleanupSearchEntity(ref dpfSearchEntity);

            var parameters = new[]
            {
                new SqlParameter("@RequestID", SqlDbType.BigInt) { Value = dpfSearchEntity.RequestId ?? (object)DBNull.Value },
                new SqlParameter("@ServiceQueueID", SqlDbType.BigInt) { Value = dpfSearchEntity.ServiceQueueId ?? (object)DBNull.Value },
                new SqlParameter("@Application", SqlDbType.BigInt) { Value = dpfSearchEntity.ApplicationId ?? (object)DBNull.Value },
                new SqlParameter("@Process", SqlDbType.Int) { Value = 1 },
                new SqlParameter("@PolicyNumber", SqlDbType.VarChar, 50) { Value = dpfSearchEntity.PolicyNumber ?? (object)DBNull.Value },
                new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = dpfSearchEntity.FromDate ?? (object)DBNull.Value },
                new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = dpfSearchEntity.ToDate ?? (object)DBNull.Value }
            };

            return await ExecuteStoredProcedureAsync(
                "DocProd",
                "usp_DPR_GET_RequestLookup",
                reader =>
                {
                    // add what was returned to list dpfCollection
                    var dpfRequests = new List<DpfRequestListItem>();
                    while (reader.Read())
                    {
                        var d = new DpfRequestListItem
                        {
                            RequestId = reader["Request_ID"] == DBNull.Value ? -9999 : Convert.ToInt64(reader["Request_ID"]),
                            PolicyNumber = reader["PolicyNo"].ToString(),
                            ServiceQueueId = reader["InitialSQID"] == DBNull.Value ? -9999 : Convert.ToInt64(reader["InitialSQID"])
                        };

                        var sqlDateSubmitted = reader["TSSubmitted"];
                        var tempDateSubmitted = sqlDateSubmitted == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(sqlDateSubmitted);

                        if (tempDateSubmitted != DateTime.MinValue)
                        {
                            d.DateSubmitted = tempDateSubmitted;
                        }

                        dpfRequests.Add(d);
                    }
                    return dpfRequests;
                },
                parameters);
        }

        public async Task<DpfRequest> GetDpfRequest(long? requestId)
        {
            try
            {
                // check request id passed in 
                if (requestId <= 0)
                {
                    throw new ApplicationException("Invalid requestId passed in: " + requestId.ToString());
                }

                var parameters = new[]
                {
                    new SqlParameter("@RequestID", SqlDbType.BigInt) { Value = requestId ?? (object)DBNull.Value },
                };

                DpfRequest dpfRequest = new();
                await ExecuteStoredProcedureAsync<DpfRequest>(
                    "DocProd",
                    "sp_DPR_GET_REQ",
                    dpfReader =>
                    {
                        if (dpfReader.Read())
                        {
                            dpfRequest.RequestId = Convert.ToInt64(dpfReader["Request_ID"]);
                            dpfRequest.PolicyNumber = dpfReader["PolicyNo"].ToString();

                            var sqlSQID = dpfReader["InitialSQID"];
                            dpfRequest.ServiceQueueId = sqlSQID == DBNull.Value ? -9999 : Convert.ToInt64(sqlSQID);

                            var sqlSubmittedDate = dpfReader["TSSubmitted"];
                            var tempSubmittedDate = sqlSubmittedDate == DBNull.Value
                                ? DateTime.MinValue
                                : Convert.ToDateTime(sqlSubmittedDate);
                            if (tempSubmittedDate != DateTime.MinValue)
                            { dpfRequest.SubmittedDate = tempSubmittedDate; }

                            var sqlStartDate = dpfReader["TSStart"];
                            var tempStartDate = sqlStartDate == DBNull.Value
                                ? DateTime.MinValue
                                : Convert.ToDateTime(sqlStartDate);
                            if (tempStartDate != DateTime.MinValue)
                            { dpfRequest.StartDate = tempStartDate; }

                            var sqlEndDate = dpfReader["TSEnd"];
                            var tempEndDate =
                                sqlEndDate == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(sqlEndDate);
                            if (tempEndDate != DateTime.MinValue)
                            { dpfRequest.EndDate = tempEndDate; }

                            dpfRequest.Status = Convert.ToInt64(dpfReader["Status"]);
                            dpfRequest.ProcessingLogic = dpfReader["Data1"].ToString();
                            dpfRequest.BusinessLogic = dpfReader["Data2"].ToString();
                        }
                        else
                        { throw new ApplicationException("No request found with request ID: " + dpfRequest); }

                        return dpfRequest;
                    },
                    parameters);

                //var stages = GetDpfRequestStagesByRequestId(requestId);
                //dpfRequest.RequestStages = stages;

                //var datCache = GetDpfDataCache(requestId);
                //dpfRequest.DatCache = datCache;

                //var svcQue = GetDpfServiceQueue(requestId);
                //dpfRequest.ServiceQueue = svcQue;

                //var docId = GetDocumentArchiveItem(requestId);
                //dpfRequest.DocumentArchiveInfo = docId;

                return dpfRequest;
            }

            catch (Exception ex)
            {
                Log.Error("Unexpected error encountered in GetDpfRequest:{}", ex.Message);
                throw;
            }
          
        }

        //public DpfDocumentArchive GetDocumentArchiveItem(long requestId)
        //{
        //    try
        //    {
        //        var query =
        //            "SELECT TOP 1 dprs.IDnum, dprs.STATUS, doc.[FileName] " +
        //            "FROM [DocProd].dbo.DP_Request_Stage dprs WITH (NOLOCK) " +
        //            "INNER JOIN [Filestore].dbo.SERVICE_DOCUMENTARCHIVE doc WITH (NOLOCK) " +
        //            "ON dprs.IDNum = doc.Service_DocumentArchive_ID " +
        //            "WHERE dprs.Request_ID = @RID AND dprs.StageType = 3";

        //        var sqlParams = new SqlParameter[3];
        //        sqlParams[0] = new SqlParameter("RID", requestId);


        //        var reader = SqlHelper.ExecuteReader(_conn, CommandType.Text, query, sqlParams);

        //        var doc = new DpfDocumentArchive();
        //        while (reader.Read())
        //        {
        //            doc.Status = (decimal)reader["Status"];
        //            doc.DocumentId = (decimal?)reader["IDnum"];
        //            doc.DocumentLocation = (string)reader["FileName"];
        //        }

        //        reader.Close();


        //        return doc;
        //    }

        //    catch (Exception ex)
        //    {
        //        Log.Error("Unexpected error encountered in Data.GetDpfRequests:" + ex.Message);
        //        throw;
        //    }
        //    finally { _conn?.Close(); }
        //}


        //This method is called GetFileStoreBytes and queries an sql table with an id that returns a single field that contains the UNC path to the file. This method then reads returns the bytes of the file at the UNC path. If no file exists at the UNC path, returns null.
        //public byte[]? GetFileStoreBytes(long docArchiveId)
        //{
        //    try
        //    {
        //        var query = "SELECT TOP 1 doc.[FileName] " +
        //        "FROM [Filestore].dbo.SERVICE_DOCUMENTARCHIVE doc WITH (NOLOCK) " +
        //            "WHERE doc.Service_DocumentArchive_ID = @ID";

        //        var sqlParams = new SqlParameter[1];
        //        sqlParams[0] = new SqlParameter("ID", docArchiveId);

        //        var reader = SqlHelper.ExecuteReader(_conn, CommandType.Text, query, sqlParams);

        //        var doc = new DpfDocumentArchive();
        //        while (reader.Read())
        //        {
        //            doc.DocumentLocation = (string)reader["FileName"];
        //        }

        //        reader.Close();

        //        if (doc.DocumentLocation == null)
        //        { return null; }


        //        var fileBytes = File.ReadAllBytes(doc.DocumentLocation);

        //        return fileBytes;
        //    }

        //    catch (Exception ex)
        //    {
        //        Log.Error("Unexpected error encountered in Data.GetFileStoreBytes:" + ex.Message);
        //        throw;
        //    }
        //    finally { _conn?.Close(); }
        //}

        public async Task<List<DpfApplication>> GetDpfApplicationsAsync()
        {
            return await ExecuteStoredProcedureAsync(
                "DocProd",
                "usp_DPFR_GET_Applications",
                reader =>
                {
                    var apps = new List<DpfApplication>();
                    while (reader.Read())
                    {
                        var sqlAppId = reader["Lookup_ID"];
                        apps.Add(new DpfApplication
                        {
                            ApplicationId = sqlAppId == DBNull.Value ? -9999 : Convert.ToInt64(sqlAppId),
                            ApplicationName = reader["LookupName"].ToString()
                        });
                    }
                    return apps;
                });
        }
        
        //public List<DpfApplication> GetDpfApplications()
        //{
        //    using var connection = new SqlConnection(_connectionString);
        //    try
        //    {
        //        connection.Open();
        //        using var cmd = new SqlCommand("usp_DPFR_GET_Applications", connection);
        //        cmd.CommandType = CommandType.StoredProcedure;

        //        // add what was returned to list dpfApplications
        //        var apps = new List<DpfApplication>();

        //        // Execute and read results
        //        using var reader = cmd.ExecuteReader();
        //        while (reader.Read())
        //        {
        //            DpfApplication da = new();
        //            var sqlAppId = reader["Lookup_ID"];

        //            da.ApplicationId = sqlAppId == DBNull.Value ? -9999 : Convert.ToInt64(sqlAppId);
        //            da.ApplicationName = reader["LookupName"].ToString();
        //            apps.Add(da);
        //        }
        //        return apps;
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error("Unexpected error encountered in Data.GetDpfApplications:" + ex.Message);
        //        throw;
        //    }
        //}

        //public List<DpfApplication> GetDpfApplications()
        //{
        //    try
        //    {
        //        var storedProcedureName = "usp_DPFR_GET_Applications";

        //        // add what was returned to list dpfCollection
        //        var apps = new List<DpfApplication>();

        //        var dpfReader = SqlHelper.ExecuteReader(_conn, storedProcedureName);

        //        while (dpfReader.Read())
        //        {
        //            DpfApplication da = new();

        //            var sqlAppId = dpfReader["Lookup_ID"];
        //            da.ApplicationId = sqlAppId == DBNull.Value ? -9999 : Convert.ToInt64(sqlAppId);
        //            da.ApplicationName = dpfReader["LookupName"].ToString();
        //            apps.Add(da);
        //        }

        //        dpfReader.Close();

        //        return apps;
        //    }

        //    catch (Exception ex)
        //    {
        //        Log.Error("Unexpected error encountered in Data.GetDpfRequests:" + ex.Message);
        //        throw;
        //    }
        //    finally { _conn?.Close(); }
        //}

        //private List<DpfRequestStage> GetDpfRequestStagesByRequestId(long requestId)
        //{
        //    try
        //    {
        //        // check request id passed in 
        //        if (requestId <= 0)
        //        {
        //            throw new ApplicationException("Invalid requestId passed in: " + requestId.ToString());
        //        }

        //        var storedProcedureName = "usp_DPR_GET_STAGES";

        //        var sqlParams = new SqlParameter[1];
        //        sqlParams[0] = new SqlParameter("RequestID", requestId);

        //        var dsColl = new List<DpfRequestStage>();

        //        var dpfReader = SqlHelper.ExecuteReader(_conn, storedProcedureName, sqlParams);

        //        while (dpfReader.Read())
        //        {
        //            DpfRequestStage dpfRequestStage = new();
        //            dpfRequestStage.Stage = Convert.ToInt64(dpfReader["Stage"]);
        //            dpfRequestStage.Status = Convert.ToInt64(dpfReader["Status"]);

        //            var sqlStartDate = dpfReader["TSStart"];
        //            var tempStartDate = (DateTime)((sqlStartDate == DBNull.Value)
        //                ? DateTime.MinValue
        //                : Convert.ToDateTime(sqlStartDate));
        //            if (tempStartDate != DateTime.MinValue)
        //            { dpfRequestStage.StartDate = tempStartDate; }

        //            var sqlEndDate = dpfReader["TSEnd"];
        //            var tempEndDate = (DateTime)((sqlEndDate == DBNull.Value)
        //                ? DateTime.MinValue
        //                : Convert.ToDateTime(sqlEndDate));
        //            if (tempEndDate != DateTime.MinValue)
        //            { dpfRequestStage.EndDate = tempEndDate; }

        //            var sqlSQID = dpfReader["SQID"];
        //            var tempSQID = (long)((sqlSQID == DBNull.Value) ? 0 : Convert.ToInt64(sqlSQID));

        //            dpfRequestStage.VBComponentName = dpfReader["COMObj"].ToString();
        //            dpfRequestStage.ProcessingLogic = dpfReader["Data1"].ToString();

        //            dsColl.Add(dpfRequestStage);
        //        }

        //        dpfReader.Close();

        //        return dsColl;
        //    }

        //    catch (Exception ex)
        //    {
        //        Log.Error("Unexpected error encountered in GetDpfRequestStagesByRequestId:" + ex.Message);
        //        throw;
        //    }
        //}

        //private List<DpfDatCache> GetDpfDataCache(long requestId)
        //{
        //    try
        //    {
        //        var storedProcedureName = "usp_DPR_GET_DatCache_ByRequestID";

        //        var sqlParams = new SqlParameter[1];
        //        sqlParams[0] = new SqlParameter("RequestID", requestId);

        //        var dcColl = new List<DpfDatCache>();

        //        var dpfReader = SqlHelper.ExecuteReader(_conn, storedProcedureName, sqlParams);

        //        while (dpfReader.Read())
        //        {
        //            DpfDatCache dpfDatCache = new();
        //            dpfDatCache.RequestID = Convert.ToInt64(dpfReader["Request"]);
        //            dpfDatCache.PolicyNumber = dpfReader["PolicyNumber"].ToString();
        //            dpfDatCache.Application = dpfReader["Application"].ToString();

        //            var sqlDateAdded = dpfReader["DateAdded"];
        //            var tempDateAdded = (DateTime)((sqlDateAdded == DBNull.Value)
        //                ? DateTime.MinValue
        //                : Convert.ToDateTime(sqlDateAdded));
        //            if (tempDateAdded != DateTime.MinValue)
        //            { dpfDatCache.DateAdded = tempDateAdded; }

        //            var sqlEffectiveDate = dpfReader["EffectiveDate"];
        //            var tempEffectiveDate = (DateTime)((sqlEffectiveDate == DBNull.Value)
        //                ? DateTime.MinValue
        //                : Convert.ToDateTime(sqlEffectiveDate));
        //            if (tempDateAdded != DateTime.MinValue)
        //            { dpfDatCache.DateAdded = tempDateAdded; }

        //            var sqlEndorsementNumber = dpfReader["EndorsementNumber"];
        //            dpfDatCache.EndorsementNumber = (long)((sqlEndorsementNumber == DBNull.Value)
        //                ? 0
        //                : Convert.ToInt64(sqlEndorsementNumber));

        //            dpfDatCache.Dat = dpfReader["Dat"].ToString();
        //            dpfDatCache.PartialDat = dpfReader["PartialDat"].ToString();
        //            dcColl.Add(dpfDatCache);
        //        }

        //        dpfReader.Close();

        //        return dcColl;
        //    }

        //    catch (Exception ex)
        //    {
        //        Log.Error("Unexpected error encountered in GetDpfDataCache:" + ex.Message);
        //        throw;
        //    }
        //}

        //private DpfServiceQueue GetDpfServiceQueue(long requestId)
        //{
        //    try
        //    {
        //        var storedProcedureName = "usp_DPR_GET_RequestServiceQueue";

        //        var sqlParams = new SqlParameter[2];
        //        sqlParams[0] = new SqlParameter("RequestID", requestId);
        //        sqlParams[1] = new SqlParameter("FilestoreServer", "Filestore");

        //        var dpfReader = SqlHelper.ExecuteReader(_conn, storedProcedureName, sqlParams);

        //        DpfServiceQueue dpfServiceQueue = new();

        //        while (dpfReader.Read())
        //        {
        //            var sqlSQID = dpfReader["Service_Queue_ID"];
        //            dpfServiceQueue.ServiceQueueID = sqlSQID == DBNull.Value ? -9999 : Convert.ToInt64(sqlSQID);

        //            dpfServiceQueue.Data1 = dpfReader["Data1"].ToString();
        //            dpfServiceQueue.Data2 = dpfReader["Data2"].ToString();
        //            dpfServiceQueue.VBComponent = dpfReader["VBComponent"].ToString();
        //            dpfServiceQueue.ResponseText = dpfReader["ResponseText"].ToString();

        //            var sqlDateAdded = dpfReader["DateAdded"];
        //            var tempDateAdded = sqlDateAdded == DBNull.Value
        //                ? DateTime.MinValue
        //                : Convert.ToDateTime(sqlDateAdded);
        //            if (tempDateAdded != DateTime.MinValue)
        //            { dpfServiceQueue.DateAdded = tempDateAdded; }

        //            var sqlDateProcessed = dpfReader["DateProcessed"];
        //            var tempDateProcessed = sqlDateProcessed == DBNull.Value
        //                ? DateTime.MinValue
        //                : Convert.ToDateTime(sqlDateProcessed);
        //            if (tempDateProcessed != DateTime.MinValue)
        //            { dpfServiceQueue.DateProcessed = tempDateProcessed; }

        //            dpfServiceQueue.AddedBy = dpfReader["AddedBy"].ToString();
        //            dpfServiceQueue.CurrentStatus = dpfReader["CurrentStatus"].ToString();
        //            dpfServiceQueue.MachineName = dpfReader["MachineName"].ToString();
        //        }

        //        dpfReader.Close();

        //        return dpfServiceQueue;
        //    }

        //    catch (Exception ex)
        //    {
        //        Log.Error("Unexpected error encountered in GetDpfServiceQueue:" + ex.Message);
        //        throw;
        //    }
        //}

        private void CleanupSearchEntity(ref DpfSearchEntity dpfSearchEntity)
        {
            dpfSearchEntity.RequestId ??= 0;
            dpfSearchEntity.ServiceQueueId ??= 0;
            dpfSearchEntity.ApplicationId ??= 0;
            if (string.IsNullOrEmpty(dpfSearchEntity.PolicyNumber))
            { dpfSearchEntity.PolicyNumber = ""; }

            if (dpfSearchEntity.FromDate == DateTime.MinValue || dpfSearchEntity.FromDate == null)
            {
                dpfSearchEntity.FromDate = Convert.ToDateTime("01/01/1753 12:00:00 AM");
            }

            if (dpfSearchEntity.ToDate == DateTime.MinValue || dpfSearchEntity.ToDate == null)
            {
                dpfSearchEntity.ToDate = Convert.ToDateTime("01/01/1753 12:00:00 AM");
            }
        }
    }
}
