using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.Spid.OPValidators;
using System;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPDeleteSpidService : OperationBase<DeleteSpidServiceRequest, DeleteExentricaServiceResult, OPDeleteSpidServiceValidator>
    {
        private readonly ISpidBusinessLayer _spidBl;
        private readonly ISpidProvisioningProvider _spidProvider;

        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return false; } }

        public override void Reverse() { }

        public OPDeleteSpidService(ISpidBusinessLayer spidBl, ISpidProvisioningProvider spidProvider, DeleteSpidServiceRequest parameter) : base(parameter)
        {
            if (spidBl == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPDeleteSpidService", "ISpidBusinessLayer"));
            _spidBl = spidBl;

            if (spidProvider == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPDeleteSpidService", "ISpidProvisioningProvider"));
            _spidProvider = spidProvider;
        }

        public override void Run()
        {
            bool opResult;
            string aidp;
            MessageCode messageError;
            GetSpidServiceDetailResult data;
            Result = new DeleteExentricaServiceResult() { ListResult = new System.Collections.Generic.List<DeleteExentricaService>() };

            foreach (var serviceID in Parameter.ListOfServiceID)
            {
                opResult = false;
                messageError = null;
                data = _spidBl.GetSpidServiceDetail(serviceID);

                if (data == null)
                    messageError = MessageCodesESecurity.ERR_SPID_SERVICE_GET_DETAILS_FAILED.AddPar(serviceID, "serviceID not founded");
                else
                {
                    aidp = _spidBl.GetSpidIdentityIdFromServiceId(serviceID);

                        // in this case, the providerService uknown the service.
                    if (    string.IsNullOrWhiteSpace(aidp)
                        && !data.OTPExternatID.HasValue
                        && !data.L3ExternalId.HasValue
                        )                    
                        // Set true to continue
                        opResult = true;                    
                    else
                    {
                        // get aidp
                        if (string.IsNullOrWhiteSpace(aidp))
                            messageError = MessageCodesESecurity.ERR_SPID_IDENTITYID_NOT_FOUND.AddPar(serviceID);

                        // delete identity and childs
                        if (// the parent service hasn't value
                            !data.ParentServiceID.HasValue  
                            ||
                            // if entry otp_mobile, get identity
                            (data.OTPServiceTypeId.HasValue && data.OTPServiceTypeId.Value.Equals((int)SpidOtpType.SPID_OTP_MOBILE)) 
                            )
                        {
                            Business.DTO.ExternalServices.Exentrica.SpidIdentityStatus identityStatus = null;
                            try
                            {
                                identityStatus = _spidProvider.GetIdentityStatus(aidp);
                            }
                            catch(Exception ex)
                            {
                                messageError = MessageCodesESecurity.ERR_SPID_GENERIC_ERROR.AddPar(serviceID);
                                messageError.Message += ";Inner Exception: " + ex.Message;
                                opResult = false;
                                continue;
                            }

                            // if already not exists on SPID BE
                            if (identityStatus == null || identityStatus.Status.Equals(AidpIdentityStates.REVOCATA))
                                opResult = true;
                            // Delete devisu con webcam
                            else
                            {
                                var identificationtype = _spidBl.GetSpidIdentificationTypeFromParentServiceID(data.ParentServiceID ?? data.ServiceID);

                                if (identificationtype.Equals(SpidDevisuType.DEVISU_ONLINE) && identityStatus.Status.Equals(AidpIdentityStates.RICHIESTA))
                                {
                                    var identification = _spidProvider.GetDevisuDetails(aidp, identificationtype);

                                    if (identification != null)
                                        _spidProvider.RemoveIdentityDevisuType(aidp, identification.Id);
                                }

                                // request to SPID BE
                                var response = _spidProvider.DeleteIdentity(aidp);

                                if (response == null || !response.Success)
                                    messageError = MessageCodesESecurity.ERR_SPID_DELETE_SERVICE_ERRORS.AddPar(serviceID);
                                else
                                    opResult = response.Success;
                            }
                        }                        
                        // delete credential
                        else
                        {
                            // check exists credentialID
                            if (!data.OTPExternatID.HasValue && !data.L3ExternalId.HasValue)
                                messageError = MessageCodesESecurity.ERR_SPID_SERVICE_GET_DETAILS_FAILED.AddPar(
                                    Parameter.ListOfServiceID,
                                    "OTPExternatID and L3ExternalId are both null"
                                    );
                            else
                            {
                                // request delete
                                var response = _spidProvider.RevokeIdentityCredential(
                                    aidp,
                                    data.OTPExternatID ?? data.L3ExternalId.Value
                                    );

                                if (response == null || !response.Success)
                                    messageError = MessageCodesESecurity.ERR_SPID_DELETE_SERVICE_ERRORS.AddPar(serviceID);
                                else
                                    opResult = response.Success;
                            }
                        }
                    }
                }

                Result.ListResult.Add(new DeleteExentricaService()
                {
                    Success = opResult,
                    ServiceID = serviceID,
                    ErrorMessage = opResult ? string.Empty : messageError.Message,
                    ErrorCode = opResult ? string.Empty : messageError.Code
                });
            }

        }



    }
}
