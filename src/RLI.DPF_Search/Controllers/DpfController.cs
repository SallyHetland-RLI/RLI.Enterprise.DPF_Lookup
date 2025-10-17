using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using RLI.Enterprise.DPF_Lookup.Interfaces;
using RLI.Enterprise.DPF_Lookup.Shared.Models;
using Serilog;

namespace RLI.Enterprise.DPF_Lookup.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DpfController(IDpfDataAccess dpfDataAccess) : ControllerBase
    {
        private readonly IDpfDataAccess _dpfDataAccess = dpfDataAccess;

        [HttpPost]
        [Route("requests")]
        public async Task<ActionResult<GetDpfRequests_Response>> GetDpfRequests([FromBody] DpfSearchEntity dpfSearchEntity)
        {
            try
            {
                var dpfRequests = await dpfDataAccess.GetDpfRequests(dpfSearchEntity);
                return Ok(new GetDpfRequests_Response() { DpfRequests = dpfRequests });
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                return Problem("GetDpfRequests failed. Please check logs for reason.", statusCode: 400);
            }

        }

        //[HttpGet]
        //[Route("api/Dpf/{requestId:long}")]
        //public ActionResult<GetDpfRequest_Response> GetDpfRequestByRequestId(long requestId)
        //{
        //    try
        //    {
        //        var dpfRequest = _data.GetDpfRequest(requestId);
        //        return Ok(dpfRequest);
        //    }
        //    catch (Exception e)
        //    {
        //        Log.Error(e.Message);
        //        return Problem("GetDpfRequestByRequestId failed. Please check logs for reason.", statusCode: 400);
        //    }

        //}

        [HttpGet]
        [Route("applications")]
        public async Task<ActionResult<GetDpfApplications_Response>> GetDpfApplications()
        {
            try
            {
                var dpfApplications = await _dpfDataAccess.GetDpfApplicationsAsync();
                return Ok(new GetDpfApplications_Response() { DpfApplications = dpfApplications });
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                return Problem("GetDpfApplications failed. Please check logs for reason.", statusCode: 400);
            }
        }

        //[HttpGet]
        //[Route("api/Dpf/GetFile/{docId:long}")]
        //public async Task<ActionResult> GetFile(long docId)
        //{
        //    try
        //    {
        //        var docBytes = _data.GetFileStoreBytes(docId);
        //        return File(docBytes, "application/pdf", $"policyDoc{docId}.pdf");
        //    }
        //    catch (Exception e)
        //    {
        //        Log.Error("GetFile failed. Error: {}", e.Message);
        //        return Problem("GetFile failed. Please check logs for reason.", statusCode: 400);
        //    }

        //}

        [HttpGet]
        [Route("api/Dpf/HealthCheck")]
        public ActionResult HealthCheck()
        {
            return Ok("Service Running. " + Assembly.GetEntryAssembly()?.GetName().Version);
        }
    }
}
