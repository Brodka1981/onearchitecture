using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using ReadModel = Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo;

namespace Aruba.WebApi.Operator.Controllers
{
    public class OperatorMyDatacenterInfoController : ApiControllerBase
    {
        public ApiResponse<List<OperatorAreaMyDatacenterServiceToEnable>> GetServicesToEnable()
        {
            var response = new ApiResponse<List<OperatorAreaMyDatacenterServiceToEnable>>();
            var result = new List<OperatorAreaMyDatacenterServiceToEnable>();
            try
            {
                var readModel = new TECHNO_OPER_ReadModelInterface(UserContext);
                result = readModel.GetMyDatacenterServicesToEnable();

                response.Body = result;
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesOperatorServiceInfo.ERR_OPERATORSERVICEINFO_GETEXPIREDSERVICES_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<List<OperatorAreaMyDatacenterExpiredService>> GetExpiredServices(string listType)
        {
            var response = new ApiResponse<List<OperatorAreaMyDatacenterExpiredService>>();
            var result = new List<OperatorAreaMyDatacenterExpiredService>();
            try
            {
                var readModel = new TECHNO_OPER_ReadModelInterface(UserContext);
                result = readModel.GetMyDatacenterExpiredServices(listType);

                response.Body = result;
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesOperatorServiceInfo.ERR_OPERATORSERVICEINFO_GETEXPIREDSERVICES_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<OperatorAreaMyDatacenterServiceDetails> GetServiceDetails(string serviceName)
        {
            var response = new ApiResponse<OperatorAreaMyDatacenterServiceDetails>();
            var result = new OperatorAreaMyDatacenterServiceDetails();
            try
            {
                var readModel = new TECHNO_OPER_ReadModelInterface(UserContext);
                result = readModel.GetMyDatacenterServiceDetail(serviceName);

                response.Body = result;
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesOperatorServiceInfo.ERR_OPERATORSERVICEINFO_GETSERVICEDETAIL_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<List<OperatorAreaMyDatacenterMOService>> GetMultiorderServices(string multiOrderID)
        {
            var response = new ApiResponse<List<OperatorAreaMyDatacenterMOService>>();
            var result = new List<OperatorAreaMyDatacenterMOService>();
            try
            {
                var readModel = new TECHNO_OPER_ReadModelInterface(UserContext);
                result = readModel.GetMyDatacenterMultiOrder(multiOrderID);

                response.Body = result;
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesOperatorServiceInfo.ERR_OPERATORSERVICEINFO_GETMULTIORDERSERVICES_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }
    }
}