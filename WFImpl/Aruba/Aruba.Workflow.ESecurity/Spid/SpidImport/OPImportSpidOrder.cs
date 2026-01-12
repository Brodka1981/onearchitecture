using System;
using System.Linq;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPImportSpidOrder : OperationBase<DTO.PostImportSpidServiceRequestWF, DTO.PostImportSpidServiceResponse, NullWorkflowOperationValidator<DTO.PostImportSpidServiceRequestWF>>
    {
        public OPImportSpidOrder(DTO.PostImportSpidServiceRequestWF parameter) : base(parameter) { }

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse() { }

        public override void Run()
        {
            DTO.PostImportSpidServiceResponse opResult = new DTO.PostImportSpidServiceResponse();

            if (Parameter.CustomerData != null)
            {
                SpidImportHelper spidHelper = new SpidImportHelper();

                //creazione messaggio
                DTO.ESecurityOrder eSecurityOrder;
                try
                {
                    eSecurityOrder = spidHelper.MapImportOrderToESecurityOrder(Parameter.ImportRequest, Parameter.CustomerData);
                }
                catch (Exception ex)
                {
                    string msg = String.Concat("Error mapping order to eSecurity object. Error: ", ex.Message);
                    MessageCode codeEx = MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar(msg);
                    throw new WorkflowOperationException(codeEx, ex);
                }

                // setting order notification preferences
                eSecurityOrder.SkipNotification = !Parameter.ImportRequest.SendMailOrderConfirm;

                eSecurityOrder.UseImportTemplateForNotification = Parameter.ImportRequest.UseCustomTemplateForNotifications;

                //Validating order
                try
                {
                    var res = spidHelper.ValidateOrder(eSecurityOrder, Parameter.RequestClientIP);

                    if (res.Success == false)
                    {
                        if (res.ResultCode == MessageCodesESecurity.ERR_SPID_SERVICE_ALREADY_PRESENT.Code)
                        {

                            int orderID = IsRetryImport(Parameter);
                            opResult.OnImportRetrying = orderID > 0;

                            if (opResult.OnImportRetrying)
                            {
                                opResult.OrderID = orderID.ToString();
                                Result = opResult;
                                return;
                            }

                        }

                        throw new Exception(res.ResultMessage);
                    }
                }
                catch (Exception ex)
                {
                    string msg = String.Concat("Order validation failed. Error: ", ex.Message);
                    MessageCode codeEx = MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar(msg);
                    throw new WorkflowOperationException(codeEx, ex);

                }

                //Finding login id for customer
                TECHNO_CUST_ReadModelInterface technoCustRMInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                int? loginID = technoCustRMInterface.GetLoginFromAnagrafica(Parameter.CustomerData.UserName);

                if (!loginID.HasValue)
                {
                    string msg = "Order validation failed. Error: Unable to retrieve loginid for the customer";
                    MessageCode codeEx = MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar(msg);
                    throw new WorkflowOperationException(codeEx);
                }

                //Passing context data user in save order workflow 
                UserContext.IDLoginTechnorail = loginID;
                UserContext.UserName = Parameter.CustomerData.UserName;
                int idAnag = 0;
                if (int.TryParse(Parameter.CustomerData.CustomerCode, out idAnag))
                { UserContext.IDAnagraficaTechnorail = idAnag; }

                var workflowExecution = base.ExecuteWorkflow<DTO.ESecurityOrder>("Aruba.Workflow.ESecurity", "Aruba.Workflow.ESecurity.WFSaveOrderESecurity", eSecurityOrder, false);
                ESecurityOrderResult orderResult = workflowExecution.GetResultValue<ESecurityOrderResult>();

                if (orderResult == null || String.IsNullOrWhiteSpace(orderResult.OrderID))
                {
                    string msg = String.Concat("Save order WorkFlow was not successfull. Error: ", workflowExecution.ResultMessage);
                    MessageCode code = MessageCodesESecurity.ERR_SPID_IMPORT_CREATE_ANAG_ERROR.AddPar(msg);
                    throw new WorkflowOperationException(code);
                }

                opResult.OrderID = orderResult.OrderID;
            }

            Result = opResult;
        }

        private int IsRetryImport(DTO.PostImportSpidServiceRequestWF request)
        {
            int customerId = 0, orderId = 0;

            if (request == null
                || request.CustomerData == null
                || request.ImportRequest == null
                || !Int32.TryParse(request.CustomerData.CustomerCode, out customerId))
                throw new Exception("IsRetryImport: invalid request");

            TECHNO_PEC_ReadModelInterface technoReadModel = new TECHNO_PEC_ReadModelInterface(UserContext);
            var spidService = technoReadModel.GetSpidService(customerId);

            if (spidService == null || !spidService.Any())
                throw new Exception($"IsRetryImport: no spid service found for customerId: {customerId}");

            var importedCredentials = spidService.Where(s =>
                   s.Orders != null
                && !s.Orders.Count().Equals(0) // scarto i servizi con ordini annullati
                && s.Orders.All(h =>
                       (!h.Annullato.HasValue || !h.Annullato.Value)
                    && !string.IsNullOrWhiteSpace(request.ImportRequest.ConventionCode)
                    && !string.IsNullOrWhiteSpace(h.CodiceConvenzione)
                    && request.ImportRequest.ConventionCode.Equals(h.CodiceConvenzione)  // verifico la convenzione
                )
               );

            if (importedCredentials == null || !importedCredentials.Any())
                throw new Exception($"IsRetryImport: no valid services found for customerId: {customerId}");

            // get identity
            var importedIdentity = importedCredentials.FirstOrDefault(s => s.ParentServiceId == null && s.IdentificationTypeId.HasValue);

            if (importedIdentity == null)
                throw new Exception($"IsRetryImport: no identity found for customerId: {customerId}");

            // check if identityid is equal only when state is active
            if (request.ImportRequest.IdentityService != null
                && !string.IsNullOrWhiteSpace(request.ImportRequest.IdentityService.IdentityID)
                && !string.IsNullOrWhiteSpace(importedIdentity.SpidId)
                && !request.ImportRequest.IdentityService.IdentityID.Equals(importedIdentity.SpidId)
                )
                throw new Exception($"IsRetryImport: the IdentityId: {importedIdentity.SpidId} for customerId: {customerId} is not equal from request: {request.ImportRequest.IdentityService.IdentityID}");

            // get credentials
            var importedOtpCredentials = importedCredentials.Where(s => s.ParentServiceId != null && s.OTPServiceTypeId != null);

            // the spid must have otp mobile
            if (importedOtpCredentials == null || !importedOtpCredentials.Any())
                throw new Exception($"IsRetryImport: no credentials founded for customerId: {customerId} with IdentityId: {importedIdentity.SpidId}");

            // check if all otp are same credentialId only when state is active
            if (request.ImportRequest.OptServices != null && request.ImportRequest.OptServices.Any())
            {
                var distinctCredentialId = request.ImportRequest.OptServices.Select(o => o.CredentialID.ToUpper()).Distinct().ToList();
                foreach (var item in importedCredentials)
                {
                    if (item.OTPExternalID.HasValue
                        // && item.IdServiceState.Equals((int)DTO.Enums.ServiceStatus.Active)
                        && !distinctCredentialId.Contains(item.OTPExternalID.Value.ToString().ToUpper())
                    )
                    {
                        throw new Exception($"IsRetryImport: OTP Service: {item.ServiceID} already exists and active but the CredentialID found: {item.OTPExternalID.Value} is not present in the request");
                    }
                }
            }

            //Compare the imported service credentials quantity with SPID imported order.
            if (
                (
                (importedIdentity != null && request.ImportRequest.IdentityService != null) || (importedIdentity == null && request.ImportRequest.IdentityService == null)
                )
                &&
                (
                (importedOtpCredentials.Count().Equals(0) && request.ImportRequest.OptServices == null) || importedOtpCredentials.Count().Equals(request.ImportRequest.OptServices.Count())
                )
                )
            {
                orderId = importedCredentials.Select(c => c.Orders.First().IdOrdine).First();
            }

            return orderId;
        }



    }

}
