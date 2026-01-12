using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.Http;

namespace Aruba.WebApi.Connectivity.Controllers.Connectivity
{
    public class ComplianceController : ApiControllerBase
    {
        [HttpGet]
        public ApiResponse<IEnumerable<ComplianceAGICOM>> GetComplianceAGCOMData(int paymentYear)
        {
            var response = new ApiResponse<IEnumerable<ComplianceAGICOM>>();

            try
            {
                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                int? operationTimeoutSec = ConfigurationManager.AppSettings.Get("Compliance.AgcomVoiceReport.OperationTimeoutSec").ToIntNull();

                response.Body = technoServReadModelInterface.GetComplianceAGCOMData(paymentYear, operationTimeoutSec);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<IEnumerable<ComplianceAGICOM>>(MessageCodesConnectivity.ERR_CONNECTIVITY_COMPLIANCE_GETCOMPLIANCEAGCOMDATA_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }
    }
}