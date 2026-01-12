using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.ESecurity.SubConservation;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.CustAreaPec.Controllers
{
    public class SubConservationController : ApiControllerBase
    {
        private readonly string BasePanelUrl = ConfigurationManager.AppSettings["SubConservation.DocFlyPanelBaseUri"];
        private readonly string BasePanelUrlDF3 = ConfigurationManager.AppSettings["SubConservation.DocFly3PanelBaseUri"];
        private DELIVERY_ReadModelInterface _readModelInterface;

        private void SetContext()
        {
            _readModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            if (string.IsNullOrWhiteSpace(BasePanelUrl))
                throw new NullReferenceException("Missing Config key \"SubConservation.DocFlyPanelBaseUri\" ");

            if (string.IsNullOrWhiteSpace(BasePanelUrlDF3))
                throw new NullReferenceException("Missing Config key \"SubConservation.DocFly3PanelBaseUri\" ");
        }

        public ApiResponse<Business.ReadModel.SubConservationServiceData> GetSubConservationService(int idCustomer)
        {
            var response = new ApiResponse<Business.ReadModel.SubConservationServiceData>()
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_PEC_ReadModelInterface(UserContext);

                response.Body = readModel.GetSubConservationService(idCustomer);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<Business.ReadModel.SubConservationServiceData>(MessageCodesPec.ERR_CUSTOMER_SUBCONSERVATION_GET_SERVICE_DETAILS_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<Business.ReadModel.CustAreaOrderResponse> PutCancelUnpaidOrder([System.Web.Http.FromBody] int orderId)
        {
            try
            {                
                var result = ExecuteWorkflowEx<DTO.CustAreaOderRequest, List< Business.ReadModel.CustAreaOrderResponse >> (
                    new DTO.CustAreaOderRequest()
                    {
                        IDOrders = new List<int>() { orderId }
                    },
                    "Aruba.Workflow.ESecurity",
                    "Aruba.Workflow.ESecurity.WFOrder.WFCancelUnpaidOrder",
                    false
                );

                Business.ReadModel.CustAreaOrderResponse deleted = null;

                // find order equal input and check if exists a unSucceeded
                if (   result != null 
                    && result.Success
                    && result.Body != null
                    && result.Body.Any()
                )
                    deleted = result.Body.FirstOrDefault(o => o.OrderId.Equals(orderId));

                return new ApiResponse<Business.ReadModel.CustAreaOrderResponse>()
                {
                    Body = new Business.ReadModel.CustAreaOrderResponse()
                    {
                        OrderId = orderId,
                        Succeeded = deleted != null && deleted.Succeeded,
                        ErrorMessage = deleted == null ? "order not found" : deleted.ErrorMessage
                    },
                    Success = true,
                    ResultCode = "0",
                    ExceptionMessage = result.ExceptionMessage,
                    MessageId = result.MessageId,
                    ResultMessage = result.ResultMessage,
                    Version = result.Version,
                    ResultMessageParameters = result.ResultMessageParameters,
                    IsAsync = result.IsAsync,
                    ValidationResultSummary = result.ValidationResultSummary,
                };

            }
            catch (Exception ex)
            {
                string err = string.Concat("Message : ", ex.Message, " StackTrace: ", ex.StackTrace);
                return new ApiResponse<Business.ReadModel.CustAreaOrderResponse>(MessageCodesESecurity.ERR_ORDER_CANCELUNPAID)
                {
                    Body = null,
                    Success = false,
                    ExceptionMessage = err,
                };
            }
        }

        public ApiResponse<string> GetDocFlyPanelUrl(int idCustomer)
        {
            var response = new ApiResponse<string>()
            {
                Success = false,
                Body = null,
            };

            SetContext();

            try
            {
                //Reading service information for customer
                var subConservationService = _readModelInterface.GetSubConservationServicesForCustomer(idCustomer, false);
                if (subConservationService == null || !subConservationService.Any())
                {
                    response = new ApiResponse<string>(MessageCodesPec.ERR_CUSTOMER_SUBCONSERVATION_NO_SERVICE_FOUND);
                }
                else
                {
                    //Retrieving username for docfly service
                    var subConsService = _readModelInterface.GetSubConservationService(subConservationService.First().ServiceID, false);
                    if (subConsService != null && !string.IsNullOrWhiteSpace(subConsService.UserName))
                    {
                        var parameter = new DTO.UsernameRequest
                        {
                            Username = subConsService.UserName,
                        };

                        ApiResponse<DTO.MigrationStatusResponse> resp = ExecuteWorkflow<DTO.UsernameRequest, DTO.MigrationStatusResponse>(parameter);
                        switch (resp.Body.GetDocFlyVersionFromMigrationStatus())
                        {
                            case 2:
                                response.Body = BasePanelUrl;
                                break;

                            case 3:
                                response.Body = BasePanelUrlDF3;
                                break;

                        }
                        response.Success = true;
                    }
                }
            }
            catch (Exception ex)
            {
                response = new ApiResponse<string>(MessageCodesPec.ERR_CUSTOMER_SUBCONSERVATION_GET_SERVICE_DETAILS_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
                response.ResultMessage = response.ResultMessage + ", ex: " + ex.ToString();
            }

            return response;
        }
    }
}
