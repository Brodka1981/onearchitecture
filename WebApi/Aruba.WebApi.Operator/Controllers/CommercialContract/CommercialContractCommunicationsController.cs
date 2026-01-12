using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Web.Http;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Operator.Controllers.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Operator.Controllers.CommercialContract
{
    public class CommercialContractCommunicationsController : ApiControllerBase
    {

        public ApiResponse<ReadModel.CommercialContractCommunicationResult> PostContractCommunication([FromBody]DTO.CommercialContractCommunication request)
        {
            return ExecuteWorkflow<DTO.CommercialContractCommunication, ReadModel.CommercialContractCommunicationResult>(request, new PostContractCommunicationValidator(this));
        }

        public ApiResponse<ReadModel.CommercialContractCommunicationInfoResult> GetContractCommunications(int commercialContractId, int? commContractsVersionID, string multiOrdersID, bool? deliveryFailed, int? recipientType, int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<ReadModel.CommercialContractCommunicationInfoResult>();

            try
            {
                var technorailReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

                response.Body = technorailReadModel.GetCommercialContractCommunications(commercialContractId, commContractsVersionID, multiOrdersID, deliveryFailed, recipientType, currentPage, pageSize, sortBy, sortMode);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTCOMMUNICATION_GET_COMMCONTRACT_COMMUNICATIONS, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        //get single communication for by communicationId
        public ApiResponse<ReadModel.CommercialContractCommunicationDetails> GetContractCommunication(int communicationId)
        {
            var response = new ApiResponse<ReadModel.CommercialContractCommunicationDetails>();

            try
            {
                var technorailReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

                response.Body = technorailReadModel.GetCommunicationDetails(communicationId);
                response.Success = true;

            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTCOMMUNICATION_COMMERCIALCONTRACTCOMMUNICATIONDETAILS_EXCEPTION);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }
        
        public ApiResponse<ReadModel.CommercialContractCommunicationDetails> GetContractCommunicationLast(int? commContractsID, int? customerID, int? loginID, string recipient, string serviceTypeCode, string notificationTypeCode, bool? deliveryFailed, int? commContractsVersionID, string multiOrdersID, int? recipientType)
        {
            var response = new ApiResponse<ReadModel.CommercialContractCommunicationDetails>();

            try
            {
                var technorailReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

                response.Body = technorailReadModel.GetLastCommunication(commContractsID, customerID, loginID , recipient, serviceTypeCode, notificationTypeCode, deliveryFailed, commContractsVersionID, multiOrdersID, recipientType);
                response.Success = true;

            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTCOMMUNICATION_COMMERCIALCONTRACTCOMMUNICATIONDETAILS_EXCEPTION);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.GetAnagraficaByLoginIdResult>GetAnagraficaByLogin(int loginId)
        {
            var response = new ApiResponse<ReadModel.GetAnagraficaByLoginIdResult>();
            try
            {
                var technorailReadModel = new TECHNO_CUST_ReadModelInterface(UserContext);
                response.Body = technorailReadModel.GetAnagraficaByLoginId(loginId);
                response.Success = true;
            }
            catch(Exception e)
            {
                response.SetMessageCode(MessageCodesCustomer.ERR_CUSTOMER_GET_CUSTOMER_BYLOGINID);
                response.ExceptionMessage = e.ToString();
            }
            return response;
            
        }
        public ApiResponse<ReadModel.CommercialContractNullWorkflowResult> PostContractCommunicationSendEmail([FromBody]DTO.CommercialContractCommunicationSendEmailRequest sendEmailData)
        {
            return ExecuteWorkflow<DTO.CommercialContractCommunicationSendEmailRequest, ReadModel.CommercialContractNullWorkflowResult>(sendEmailData);
        }

        public ApiResponse<List<ReadModel.CommercialContractMultiOrderItem>> GetContractMultiOrderItems(int itemId)
        {
            var response = new ApiResponse<List<ReadModel.CommercialContractMultiOrderItem>>();

            try
            {
                var technorailReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

                response.Body = technorailReadModel.GetCommercialContractMultiOrderItems(itemId);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACT_MULTIORDERITEMSFROMITEM, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

    }
}
