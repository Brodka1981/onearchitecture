using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberVlanManagement
{
    public class FiberVlanManagementController : ApiControllerBase
    {
        public ApiResponse<ReadModel.FiberServiceSvlanResult> GetSvlans([FromUri]DTO.FiberServiceSvlanFilterParameters filterParameters)
        {
            var response = new ApiResponse<ReadModel.FiberServiceSvlanResult>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceSvlans(pop: filterParameters.Pop, kit: filterParameters.Kit, svlan: filterParameters.Svlan, connectionType: filterParameters.ConnectionType,
                    sortBy: filterParameters.SortBy, sortMode: filterParameters.SortMode, currentPage: filterParameters.CurrentPage, pageSize: filterParameters.PageSize);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERVLANMGMT_GETSVLANSEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberServiceSvlanProvisioningResult> GetSvlansProvisioning([FromUri]DTO.FiberServiceSvlanProvisioningFilterParameters filterParameters)
        {
            var response = new ApiResponse<ReadModel.FiberServiceSvlanProvisioningResult>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceSvlansProvisioning(pop: filterParameters.Pop, kit: filterParameters.Kit, svlan: filterParameters.Svlan,
                    sortBy: filterParameters.SortBy, sortMode: filterParameters.SortMode, currentPage: filterParameters.CurrentPage, pageSize: filterParameters.PageSize);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERVLANMGMT_GETSVLANSPROVISIONINGEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberServiceSvlanToImportResult> GetSvlansToImport()
        {
            var response = new ApiResponse<ReadModel.FiberServiceSvlanToImportResult>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceSvlansToImport();
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERVLANMGMT_GETSVLANSTOIMPORTEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberServiceSvlanInfoToOrderResult> GetSvlansInfoToOrder()
        {
            var response = new ApiResponse<ReadModel.FiberServiceSvlanInfoToOrderResult>();

            try
            {
                var connectivityReadModelInterface = new CONNECTIVITY_ReadModelInterface(UserContext);
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                IEnumerable<string> popsInCoverage = connectivityReadModelInterface.GetFiberPopsInCoverage().Pops;
                IEnumerable<string> popsProvisioning = deliveryReadModelInterface.GetFiberServiceSvlansProvisioning(pop: null, kit: null, svlan: null).Svlans.Select(svlanProvisioning => svlanProvisioning.Pop);
                List<ReadModel.FiberServiceKitProvisioning> kitsProvisioning = deliveryReadModelInterface.GetFiberServiceKitsProvisioning();

                List<string> pops = popsInCoverage
                    .Where(popInCoverage => !popsProvisioning.Any(pop => string.Equals(pop, popInCoverage, StringComparison.InvariantCultureIgnoreCase)))
                    .Select(popInCoverage => popInCoverage)
                    .ToList();

                List<ReadModel.FiberServiceSvlanInfoToOrder> svlansToOrder = pops.Select(pop => new ReadModel.FiberServiceSvlanInfoToOrder
                {
                    Pop = pop,
                    Kit = kitsProvisioning.SingleOrDefault(kitProvisioning => string.Equals(kitProvisioning.ProvinceCode, pop.Substring(0, 2), StringComparison.InvariantCultureIgnoreCase))?.Kit
                }).ToList();

                response.Body = new ReadModel.FiberServiceSvlanInfoToOrderResult { Svlans = svlansToOrder };
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERVLANMGMT_GETSVLANSTOORDEREXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberServiceVlanImportResult> ImportSvlansProvisioning([FromBody]DTO.FiberServiceSvlanProvisioningToImport request)
        {
            var response = new ApiResponse<ReadModel.FiberServiceVlanImportResult>();

            var deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            try
            {
                if (request.Svlans.Count > 0)
                {
                    deliveryModelInterface.BeginTransaction();

                    deliveryModelInterface.ClearFiberServiceSvlansProvisioning();
                    deliveryModelInterface.ImportFiberServiceSvlansProvisioning(request.Svlans, request.ImportedFilename);

                    deliveryModelInterface.CommitTransaction();
                }

                response.Success = true;
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERVLANMGMT_IMPORTSVLANSPROVISIONINGEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }
    }
}