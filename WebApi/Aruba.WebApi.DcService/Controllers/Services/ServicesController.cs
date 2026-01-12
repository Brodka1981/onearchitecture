using System;
using System.Linq;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.DcService.Controllers.Services
{
    public class ServicesController : ApiControllerBase
    {
        public ApiResponse<ReadModel.ExpiringServicesInfoResult> GetServices(int? customerID, int? daysBeforeExpire = null, string serviceTypes = null, int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            if (customerID.ToString() != UserContext.SubjectCode)
                return new ApiResponse<ReadModel.ExpiringServicesInfoResult>(MessageCodesServices.ERR_SERVICES_GETEXPIRINGSERVICES_FAILED)
                {
                    ExceptionMessage = "Not implemented retrival of services as administrator"
                };

            var response = new ApiResponse<ReadModel.ExpiringServicesInfoResult>();
            try
            {
                var deliveryReadModel = new DELIVERY_ReadModelInterface(UserContext);
                var licenseIds = string.Join(",", deliveryReadModel.GetCustomerServiceId(UserContext.IDLoginTechnorail.Value));

                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readModel.GetExpiringServices(UserContext.UserName, daysBeforeExpire, licenseIds, serviceTypes, sortBy, sortMode, currentPage, pageSize);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.ExpiringServicesInfoResult>(MessageCodesServices.ERR_SERVICES_GETEXPIRINGSERVICES_FAILED)
                {
                    ExceptionMessage = ex.ToStringEx()
                };
            }

            return response;
        }



    }
}
