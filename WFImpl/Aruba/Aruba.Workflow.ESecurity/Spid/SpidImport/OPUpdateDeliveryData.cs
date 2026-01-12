using System;
using System.Linq;
using System.Collections.Generic;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPUpdateDeliveryData : OperationBase<UpdateDeliveryServiceRequestWF, PostImportSpidServiceResponse, NullWorkflowOperationValidator<UpdateDeliveryServiceRequestWF>>
    {
        private Interfaces.ReadModel.DELIVERY_ReadModelInterface deliveryRMInterface = null;
        private Interfaces.Model.DELIVERY_ModelInterface deliveryWMInterface = null;

        List<string> _assignedCredentials = null;           //Used for mapping delivery service - imported service

        public OPUpdateDeliveryData(UpdateDeliveryServiceRequestWF parameter) : base(parameter)
        {
            deliveryRMInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryWMInterface = new Interfaces.Model.DELIVERY_ModelInterface(UserContext);

            _assignedCredentials = new List<string>();
        }

        public override void Run()
        {
            Result = new PostImportSpidServiceResponse();
            Result.UpdateServices = false;
            if (Parameter != null)
            {
                if (!String.IsNullOrWhiteSpace(Parameter.ImportedOrderID))
                {
                    //Get the services for the order
                    List<int?> services = GetSpidServicesForOrder(Parameter.ImportedOrderID);

                    if ((services != null) && (services.Any()))
                    {
                        foreach (int serviceId in services)
                        {
                            Business.ReadModel.GetSpidServiceDetailResult service = deliveryRMInterface.GetSpidServiceDetail(serviceId);
                            if (service != null)
                            {
                                //Checking the type.
                                if (service.IdentificationTypeId.HasValue)
                                {   //Is an identity service.
                                    UpdateIdentityData(service, Parameter.ImportRequest.IdentityService);
                                }

                                if (service.OTPServiceTypeId.HasValue)
                                {   //Is an OTP service.
                                    SpidOtpType otpType = (SpidOtpType)service.OTPServiceTypeId;

                                    SpidOTPServices itm = GetOtpService(service, Parameter.ImportRequest.OptServices, otpType);
                                    if (itm != null)
                                    {   //Found a match.
                                        UpdateOtpData(service, itm);
                                    }
                                }

                                if (service.L3ServiceTypeId.HasValue)
                                {   //is an L3 service
                                    throw new NotImplementedException();
                                }
                            }
                        }
                        Result.UpdateServices = true;
                    }
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_IMPORT_UPDATE_DELIVERY_ERROR.AddPar("OrderID is null or not valid."));
                }
            }
        }

        /// <summary>
        /// For the delivery service passed get one imported service with the same duration (checking that is not already used)
        /// </summary>
        /// <param name="service">Deliver service</param>
        /// <param name="importedServs">List of OtpService imported</param>
        /// <returns></returns>
        private SpidOTPServices GetOtpService(Business.ReadModel.GetSpidServiceDetailResult service, List<SpidOTPServices> importedServs, SpidOtpType otpType)
        {
            SpidOTPServices serviceToUpdate = null;
            List<SpidOTPServices> filteredList = importedServs.Where(x => x.OTPType == otpType).ToList();
            if (importedServs != null && filteredList.Any())
            {
                foreach (SpidOTPServices item in filteredList)
                {
                    if (item != null)
                    {
                        if ((item.DurationYears * 12) == service.Duration)          //service.Duration = duration in months
                        {   //Same duration: check if already used
                            if (!_assignedCredentials.Contains(item.CredentialID))
                            {
                                serviceToUpdate = item;
                                _assignedCredentials.Add(item.CredentialID);
                                break;
                            }
                        }
                    }
                }
            }
            return serviceToUpdate;
        }


        private List<int?> GetSpidServicesForOrder(string orderID)
        {
            Interfaces.ReadModel.TECHNO_PEC_ReadModelInterface technoRMInterface = new TECHNO_PEC_ReadModelInterface(UserContext);
            List<int?> Services = technoRMInterface.USP_SPID_GetServicesByMultiOrderID(orderID);
            return Services;
        }

        private void UpdateIdentityData(Business.ReadModel.GetSpidServiceDetailResult service, IdentityService imported)
        {
            if (service != null && imported != null)
            {
                //Calculate real activation date  
                DateTime activatedOnUtc = imported.ExpiresDate.AddYears(imported.DurationYears * -1);

                string errorDescription = String.Empty;
                int errorCode = 0;
                if (!deliveryWMInterface.TryUpdateRootSpidServiceProvisioningDataExt(service.ServiceID,
                                                                                  imported.IdentityID,
                                                                                  imported.EncriptedIdentityID,
                                                                                  activatedOnUtc,
                                                                                  imported.DurationYears,
                                                                                  out errorCode,
                                                                                  out errorDescription))
                {
                    string logMsg = "Unable to persist Spid Provisioning data for Identity Service {0}".FormatEx(service.ServiceID);
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_IMPORT_UPDATE_DELIVERY_ERROR.AddPar(logMsg));
                }
            }
        }

        private void UpdateOtpData(Business.ReadModel.GetSpidServiceDetailResult service, SpidOTPServices importedOtp)
        {
            if (service != null && importedOtp != null)
            {
                DateTime activateOnUtc = importedOtp.ExpireDate.AddYears(importedOtp.DurationYears * -1);
                int credId = 0;
                if (!string.IsNullOrWhiteSpace(importedOtp.CredentialID))
                { int.TryParse(importedOtp.CredentialID, out credId); }

                int errorCode = 0;
                string errorDescription = String.Empty;
                if (!deliveryWMInterface.TryUpdateSpidOtpServiceProvisioningDataExt(service.ServiceID,
                                                                                    credId > 0 ? (int?)credId : null,
                                                                                    activateOnUtc,
                                                                                    out errorCode,
                                                                                    out errorDescription))
                {
                    string logMsg = "Unable to persist Spid Provisioning data for OTP Service {0}".FormatEx(service.ServiceID);
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_IMPORT_UPDATE_DELIVERY_ERROR.AddPar(logMsg));
                }
            }
        }

        public override bool CanRetry
        { get { return false; } }

        public override bool CanReverse
        { get { return false; } }

        public override void Reverse()
        { }

    }
}
