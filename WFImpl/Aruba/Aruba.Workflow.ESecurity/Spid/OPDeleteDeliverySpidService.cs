using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.Spid.OPValidators;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPDeleteDeliverySpidService : OperationBase<DeleteSpidServiceRequest, DeleteSpidServiceResult, OPDeleteSpidServiceValidator>
    {
        private readonly ISpidBusinessLayer _spidBl;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }
        public override void Reverse() { }

        public OPDeleteDeliverySpidService(ISpidBusinessLayer spidBl, DeleteSpidServiceRequest parameter) : base(parameter)
        {
            if (spidBl == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPDeleteDeliverySpidService", "ISpidBusinessLayer"));

            _spidBl = spidBl;

        }

        public override void Run()
        {
            Result = new DeleteSpidServiceResult()
            {
                DeleteDeliveryService = new List<DeleteSpidService>()
            };

            if (Parameter.ListOfServiceID.Any())
            {
                bool success;
                int errCode;
                int parentId;
                string errMess;
                GetSpidServiceDetailResult data;
                List<int> listServiceIdToDelete;
                IEnumerable<GetSpidServiceResult> childServices;

                foreach (var serviceID in Parameter.ListOfServiceID)
                {
                    // if already elaborate
                    if (Result.DeleteDeliveryService.Exists(a => a.ServiceID.Equals(serviceID)))
                        continue;

                    // get service from AruaDelivery
                    data = _spidBl.GetSpidServiceDetail(serviceID);

                    // if not exists
                    if (data == null)
                    {
                        Result.DeleteDeliveryService.Add(new DeleteSpidService()
                        {
                            Exception = MessageCodesESecurity.ERR_SPID_SERVICE_GET_DETAILS_FAILED.AddPar(Parameter.ListOfServiceID, "ListOfServiceID not founded").Message,
                            ServiceID = serviceID,
                            Success = false
                        });
                    }
                    else
                    {
                        listServiceIdToDelete = new List<int>() { serviceID };

                        // if is identity or otp mobile service
                        if (!data.ParentServiceID.HasValue || (data.OTPServiceTypeId.HasValue && data.OTPServiceTypeId.Value.Equals((int)SpidOtpType.SPID_OTP_MOBILE)))
                        {
                            // get parent
                            parentId = data.ParentServiceID ?? data.ServiceID;

                            // add parent to list
                            if (!listServiceIdToDelete.Contains(parentId))
                                listServiceIdToDelete.Add(parentId);

                            // get childs
                            childServices = _spidBl.GetSpidChildServices(parentId);

                            // add childs to list
                            if (childServices != null && childServices.Any())
                                foreach (var s in childServices)
                                    if (!listServiceIdToDelete.Contains(s.ServiceID))
                                        listServiceIdToDelete.Add(s.ServiceID);

                            #region SubAccounts not provisioned

                            // in this case, if Provider hasn't data of subaccounts , cancel subaccounts and relative elements                       

                            data = _spidBl.GetSpidServiceDetail(parentId);
                            
                            // check is parent identity
                            if (    data.SpidIdentityTypesId.HasValue
                                && !data.SpidIdentityTypesId.Value.Equals((int)AidpPersonType.None)                                
                                && !_spidBl.IsSubAccount(_spidBl.ToIdentityType(data.SpidIdentityTypesId.Value))                               
                            )
                            {
                                // get all sub accounts
                                var sub = _spidBl.GetIdentitySubAccountsFromParentServiceId(data.ServiceID);
                                if (sub != null && sub.Any())
                                {
                                    // foreach
                                    foreach (var s in sub)
                                    {
                                        // get entire subaccount  ( identity + credentials )
                                        var subAccountDetails = _spidBl.GetSpidServiceDetails(data.CustomerID, s.ServiceId);

                                        if (subAccountDetails != null)
                                        {
                                            // only identity not provisioned
                                            if (string.IsNullOrWhiteSpace(subAccountDetails.SpidIdentityId)
                                            && subAccountDetails.ServiceStatusID.Equals((int)ServiceStatus.Activating)
                                            && !listServiceIdToDelete.Contains(subAccountDetails.ServiceID)
                                            )
                                                listServiceIdToDelete.Add(subAccountDetails.ServiceID);

                                            // only not provisioned
                                            foreach (var o in subAccountDetails.OtpServices)
                                                if (!o.CredentialID.HasValue
                                                && o.ServiceStatusID.Equals((int)ServiceStatus.Activating)
                                                && !listServiceIdToDelete.Contains(o.ServiceID)
                                                )
                                                    listServiceIdToDelete.Add(o.ServiceID);

                                            // only not provisioned
                                            foreach (var l in subAccountDetails.L3Services)
                                                if (!l.CredentialID.HasValue
                                                    && l.ServiceStatusID.Equals((int)ServiceStatus.Activating)
                                                    && !listServiceIdToDelete.Contains(l.ServiceID)
                                                )
                                                    listServiceIdToDelete.Add(l.ServiceID);
                                        }
                                    }
                                }
                            }

                            #endregion SubAccounts not provisioned

                        }


                        foreach (int srvToDel in listServiceIdToDelete)
                        {
                            // reset
                            errCode = 0;
                            errMess = string.Empty;
                            success = _spidBl.DeleteSpidServices(srvToDel, out errCode, out errMess);

                            Result.DeleteDeliveryService.Add(new DeleteSpidService()
                            {
                                Success = success,
                                Exception = errMess,
                                ServiceID = srvToDel,
                            });

                        }

                    }

                }
            }

        }


    }
}
