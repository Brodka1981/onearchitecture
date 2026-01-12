using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using Eolo = Aruba.Interfaces.Connectivity.Eolo;
using Opnet = Aruba.Interfaces.Connectivity.Opnet;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.Coverage
{
    public class CoverageController : ApiControllerBase
    {
        public ApiResponse<ReadModel.ConnectivityEoloAddressAvailabilityResult> GetEoloAddressAvailability([FromUri] DTO.ConnectivityEoloAddressAvailabilityRequest request)
        {
            var response = new ApiResponse<ReadModel.ConnectivityEoloAddressAvailabilityResult>();

            try
            {
                var coverageChecker = new Eolo.CoverageChecker();

                response.Body = coverageChecker.GetAddressAvailability(request);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException?.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_COVERAGE_GETEOLOADDRESSAVAILABILITY_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.ConnectivityOpnetAddressAvailabilityResult> GetOpnetAddressAvailability([FromUri] DTO.ConnectivityOpnetAddressAvailabilityRequest request)
        {
            var response = new ApiResponse<ReadModel.ConnectivityOpnetAddressAvailabilityResult>();

            try
            {
                var coverageChecker = new Opnet.CoverageChecker();

                response.Body = coverageChecker.GetAddressAvailability(request);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException?.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_COVERAGE_GETOPNETADDRESSAVAILABILITY_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<List<ReadModel.FiberProvinceInfo>> GetProvinces()
        {
            var response = new ApiResponse<List<ReadModel.FiberProvinceInfo>>();

            try
            {
                var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

                response.Body = technoCommReadModelInterface.GetFiberProvinces();
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_COVERAGE_GETPROVINCES_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }
    }
}