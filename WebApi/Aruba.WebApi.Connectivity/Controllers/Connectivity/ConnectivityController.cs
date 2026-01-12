using Aruba.Business.DTO;
using Aruba.Business.DTO.CONNECTIVITY;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using DTOEnums = Aruba.Business.DTO.Enums;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.Connectivity
{
    public class ConnectivityController : ApiControllerBase
    {
        public ApiResponse<ReadModel.ConnectivityService> GetConnectivityServiceDetail(ConnectivityType connectivityType, int serviceId)
        {
            try
            {
                var readModel = new CONNECTIVITY_ReadModelInterface(UserContext);

                var response = new ApiResponse<ReadModel.ConnectivityService>
                {
                    Body = readModel.GetConnectivityServiceDetail(connectivityType, serviceId),
                    Success = true
                };
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.ConnectivityService>(MessageCodesConnectivity.ERR_CONNECTIVITY_GETCITIES_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        public ApiResponse<List<ReadModel.GetAddressNumberAvailabilityResult>> GetAddressNumberAvailability(
            string addressNumberId, // always passed from cart, optional from intranet
            string addressId = null, // always passed from cart and intranet
            string civicNumber = null, // always passed from cart, optional from intranet
            string searchParameters = null, // always passed from cart and intranet
            bool onlyBestMatch = false,
            DTOEnums.FiberServiceProvider? provider = null, // not used by cart, optional for intranet
            DTOEnums.FiberServiceConnectionType? connectionType = null, // not used by cart, optional for intranet
            DTOEnums.FiberServiceTechnology? technology = null, // not used by cart, optional for intranet
            bool includeMissingSvlan = false // not used by cart, optional for intranet
        )
        {
            try
            {
                var readModel = new CONNECTIVITY_ReadModelInterface(UserContext);
                var result = new List<ReadModel.GetAddressNumberAvailabilityResult>();

                if (!string.IsNullOrWhiteSpace(searchParameters))
                {
                    var modelInterface = new CONNECTIVITY_ModelInterface(UserContext);
                    modelInterface.InsertEGONLog("EgonNormJSON", searchParameters);
                }

                long? addressNumberId_var = default(long?);
                long? addressId_var = default(long?);
                long addressNumberIdParsed;
                long addressIdParsed;

                if (long.TryParse(addressNumberId, out addressNumberIdParsed))
                {
                    addressNumberId_var = addressNumberIdParsed;
                }

                if (long.TryParse(addressId, out addressIdParsed))
                {
                    addressId_var = addressIdParsed;
                }

                if (!addressNumberId_var.HasValue && !addressId_var.HasValue && string.IsNullOrEmpty(civicNumber))
                {
                    throw new Exception("Parametri assenti.");
                }

                result = readModel.GetAddressNumberAvailability(
                    returnOnlyBestMatch: onlyBestMatch,
                    egonAddressNumberId: addressNumberId_var,
                    egonAddressId: addressId_var,
                    addressNumber: civicNumber,
                    provider: provider,
                    connectionType: connectionType,
                    technology: technology,
                    includeMissingSvlan: includeMissingSvlan
                );

                var apiResponse = new ApiResponse<List<ReadModel.GetAddressNumberAvailabilityResult>>
                {
                    Body = result,
                    Success = true
                };

                return apiResponse;
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ReadModel.GetAddressNumberAvailabilityResult>>(MessageCodesConnectivity.ERR_CONNECTIVITY_GETADDRESSNUMBERAVAILABILITY_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        public ApiResponse<ReadModel.ConnectivityAddressCoverageData> GetAddressCoverageData(DTOEnums.FiberServiceConnectionType connectionType, long? egonAddressNumberId, string buildingId, bool resolveAddress = false)
        {
            var response = new ApiResponse<ReadModel.ConnectivityAddressCoverageData>();

            try
            {
                var deliveryReadModelInterface = new CONNECTIVITY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetAddressCoverageData((FiberServiceConnectionType)connectionType, egonAddressNumberId, buildingId, resolveAddress);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_ADDRESS_GETCOVERAGEDATAEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.AddFiberServiceAddressSearchResult> PostAddFiberServiceAddressSearch(AddFiberServiceAddressSearchRequest request)
        {
            return ExecuteWorkflowEx<AddFiberServiceAddressSearchRequest, ReadModel.AddFiberServiceAddressSearchResult>(request, "Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFAddFiberServiceAddressSearch", false);
        }

        public ApiResponse<bool> PostUpdateFiberServiceAddressSearch(UpdateFiberServiceAddressSearchRequest request)
        {
            return ExecuteWorkflowEx<UpdateFiberServiceAddressSearchRequest, bool>(request, "Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFUpdateFiberServiceAddressSearch", false);
        }

        public ApiResponse<bool> PostUpdateFiberServiceContactData(UpdateFiberServiceContactDataRequest request)
        {
            return ExecuteWorkflowEx<UpdateFiberServiceContactDataRequest, bool>(request, "Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFUpdateFiberServiceContactData", false);
        }

        public ApiResponse<IEnumerable<ReadModel.CONNECTIVITY.GetServiceUserReferentHistoryResult>> GetServiceUserReferentHistory(int serviceID)
        {
            var response = new ApiResponse<IEnumerable<ReadModel.CONNECTIVITY.GetServiceUserReferentHistoryResult>>();

            try
            {
                var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = delivery_ReadModelInterface.GetServiceUserReferentHistory(serviceID);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<IEnumerable<ReadModel.CONNECTIVITY.GetServiceUserReferentHistoryResult>>(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_SERVICES_GETUSERREFERENTHISTORY_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }
    }
}