using System;
using System.Linq;
using System.Collections.Generic;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.Spid.OPValidators;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPCreateRequestForUpdateSpidData : OperationBase<MergeSpidDataRequest, MergeSpidDataResult, OPCreateRequestForUpdateSpidDataValidator>
    {
        private readonly ISpidBusinessLayer _spidBl;

        private readonly int _idArticleOrder;

        public override void Reverse() { }

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public OPCreateRequestForUpdateSpidData(ISpidBusinessLayer spidBl, MergeSpidDataRequest parameter) : base(parameter)
        {
            if (spidBl == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(this.GetType().Name, nameof(ISpidBusinessLayer)));
            _spidBl = spidBl;

            _idArticleOrder = int.Parse(System.Configuration.ConfigurationManager.AppSettings["Spid.IDArticleOrder"]);
        }

        public override void Run()
        {
            Result = new MergeSpidDataResult()
            {
                Severity = SeverityType.NONE,
                Message = string.Empty,
                StepName = this.GetType().Name,
                StepOrder = this.StepNumber,
                ToUpdate = null,
                ToDelete = null
            };

            if (Parameter.SpidsFromProvider == null || !Parameter.SpidsFromProvider.Any())
            {
                AddInformation(SeverityType.INFO, "No data to merge");
                return;
            }

            try
            {
                var serviceDetails = _spidBl.GetSpidServiceFromCustomerId(Parameter.IDAnagraficaTechnorail);

                if (serviceDetails == null || !serviceDetails.Any())
                    AddInformation(SeverityType.WARNING, MessageCodesESecurity.ERR_SPID_SERVICES_EMPTY_FROM_CUSTOMERID.AddPar(Parameter.IDAnagraficaTechnorail).Message);
                else
                {

                    // get all unprovisioned orders
                    var unprovisionedOrders = _spidBl.GetSpidOrdersToProcess(serviceDetails.Select(a => a.ServiceID).Distinct().ToList())
                        .Where(o => !o.DataEvasione.HasValue); // GetSpidOrdersToProcess ha il filtro solo sul flagEvaso, non sulla data di evasione


                    var toUpdate = new List<UpdateSpidService>();
                    var toDelete = new List<UpdateSpidService>();
                    DateTime? dateExpire;
                    SpidServiceData cred = null;
                    ServiceStatus st;
                    SpidServiceToProcess unprovisionedOrder = null;

                    foreach (var fromProvider in Parameter.SpidsFromProvider)
                    {
                        // reset
                        cred = null;
                        dateExpire = new DateTime();
                        unprovisionedOrder = null;

                        #region Idenitity

                        if (string.IsNullOrWhiteSpace(fromProvider.Identity.AIDP))
                            AddInformation(SeverityType.INFO, MessageCodesESecurity.ERR_SPID_PARENT_SERVICE_NOT_FOUND.Message, "AIDP is null");
                        else
                        {
                            // identity used as a credential , don't worry 
                            cred = serviceDetails.Where(s =>
                               !s.ParentServiceId.HasValue
                            && !string.IsNullOrWhiteSpace(s.SpidId)
                            && s.SpidId.Equals(fromProvider.Identity.AIDP))
                                .FirstOrDefault();

                            if (cred == null)
                                AddInformation(SeverityType.INFO, MessageCodesESecurity.ERR_SPID_PARENT_SERVICE_NOT_FOUND.Message, "AIDP :", fromProvider.Identity.AIDP);
                            else
                            {
                                // filtro anche su id articolo perché, ad esempio, per le spese di spedizione c'è l'id articolo dell'identità nell'item
                                var identityArticles = _spidBl.GetIdentityArticleIds();
                                unprovisionedOrder = unprovisionedOrders.Where(x => x.ServiceID == cred.ServiceID)
                                    .Where(x => x.IDArticolo_Items.HasValue && identityArticles.Contains(x.IDArticolo_Items.Value))
                                    .OrderByDescending(x => x.IDOrdine)
                                    .FirstOrDefault();
                                dateExpire = cred.ExpireDate;

                                /*
                                   skip updating the expiration date if there is an existing order that has not yet been provisioned
                               */
                                if (unprovisionedOrder != null)
                                {
                                    AddInformation(SeverityType.INFO,
                                        "IDENTITY ",
                                        fromProvider.Identity.AIDP,
                                        " has OrderId :",
                                        unprovisionedOrder.IDOrdine,
                                        " NOT YET PROVISIONED. AS A RESULT THE EXPIRATION DATE UPDATE HAS BEEN SKIPPED"
                                        );
                                }
                                else if (fromProvider.Identity != null
                                    && fromProvider.Identity.ExpireUtcTime != null
                                    && !fromProvider.Identity.ExpireUtcTime.Equals(DateTime.MinValue))
                                {
                                    dateExpire = fromProvider.Identity.ExpireUtcTime;
                                }



                                st = _spidBl.ToArubaDeliveryIdentityStateID(fromProvider.Identity.Status);

                                if ( cred.IdServiceState.HasValue 
                                &&  !cred.IdServiceState.Equals((int)ServiceStatus.Deleted)
                                && st.Equals(ServiceStatus.Deleted)
                                )
                                {
                                    toDelete.Add(new UpdateSpidService()
                                    {
                                        ServiceId = cred.ServiceID,
                                        CredentialId = fromProvider.Identity.AIDP,
                                        ExpirationDateUtc = dateExpire,
                                        Status = (int)st,
                                        LevelType = 1,
                                    });
                                }
                                else
                                {
                                    toUpdate.Add(new UpdateSpidService()
                                    {
                                        ServiceId = cred.ServiceID,
                                        CredentialId = fromProvider.Identity.AIDP,
                                        ExpirationDateUtc = dateExpire,
                                        Status = (int)st,
                                        LevelType = 1,
                                    });
                                }
                            }
                        }
                        #endregion Identity

                        #region OTP
                        if (fromProvider.OTPs != null)
                        {
                            foreach (var otp in fromProvider.OTPs)
                            {
                                unprovisionedOrder = null;
                                cred = serviceDetails.Where(o => o.OTPExternalID.HasValue && o.OTPExternalID.Value.Equals(otp.CredentialID)).FirstOrDefault();
                                if (cred == null)
                                    AddInformation(SeverityType.INFO, "OTP WITH CREDENTIALID", otp.CredentialID, " NOT FOUND FOR AIDP :", fromProvider.Identity.AIDP);
                                else
                                {
                                    if (unprovisionedOrders != null && unprovisionedOrders.Any())
                                    {
                                        unprovisionedOrder = unprovisionedOrders.Where(x => x.ServiceID == cred.ServiceID)
                                            .OrderByDescending(x => x.IDOrdine)
                                            .FirstOrDefault();
                                    }

                                    dateExpire = cred.ExpireDate;
                                    /*
                                    skip update if present an order not yet provisioned
                                    */
                                    if (unprovisionedOrder != null)
                                    {
                                        AddInformation(SeverityType.INFO,
                                            "OTP WITH CREDENTIALID ",
                                            otp.CredentialID,
                                            " has OrderId :",
                                            unprovisionedOrder.IDOrdine,
                                            " NOT YET PROVISIONED. AS A RESULT THE EXPIRATION DATE UPDATE HAS BEEN SKIPPED"
                                            );
                                    }
                                    else if (otp.ExpireUtcTime != null && !otp.ExpireUtcTime.Equals(DateTime.MinValue))
                                    {
                                        dateExpire = otp.ExpireUtcTime;
                                    }

                                    st = _spidBl.ToArubaDeliveryCredentialStateID(
                                               _spidBl.ToServiceState(cred.IdServiceState.Value),
                                                otp.DeviceType,
                                                otp.Status);


                                    if ( cred.IdServiceState.HasValue
                                    && !cred.IdServiceState.Equals((int)ServiceStatus.Deleted)
                                    && st.Equals(ServiceStatus.Deleted)                                    
                                    )
                                    {
                                        toDelete.Add(new UpdateSpidService()
                                        {
                                            ServiceId = cred.ServiceID,
                                            CredentialId = cred.OTPExternalID.ToString(),
                                            LevelType = 2,
                                            ExpirationDateUtc = dateExpire,
                                            Status = (int)st,
                                        });
                                    }
                                    else
                                    {
                                        toUpdate.Add(new UpdateSpidService()
                                        {
                                            ServiceId = cred.ServiceID,
                                            CredentialId = cred.OTPExternalID.ToString(),
                                            LevelType = 2,
                                            ExpirationDateUtc = dateExpire,
                                            Status = (int)st,
                                        });
                                    }
                                }
                            }
                        }
                        #endregion OTP

                        #region L3
                        if (fromProvider.L3s != null)
                        {
                            foreach (var l3 in fromProvider.L3s)
                            {
                                unprovisionedOrder = null;
                                cred = serviceDetails.Where(o => o.L3ExternalId.HasValue && o.L3ExternalId.Equals(l3.CredentialID)).FirstOrDefault();
                                if (cred == null)
                                    AddInformation(SeverityType.INFO, "L3 WITH CREDENTIALID ", l3.CredentialID, " NOT FOUND FOR AIDP :", fromProvider.Identity.AIDP);
                                else
                                {
                                    if (unprovisionedOrders != null && unprovisionedOrders.Any())
                                    {
                                        unprovisionedOrder = unprovisionedOrders.Where(x => x.ServiceID == cred.ServiceID)
                                            .OrderByDescending(x => x.IDOrdine)
                                            .FirstOrDefault();
                                    }

                                    dateExpire = cred.ExpireDate;
                                    /*
                                    skip expiration date update if exists an order not yet provisioned
                                    */
                                    if (unprovisionedOrder != null)
                                    {
                                        AddInformation(SeverityType.INFO,
                                              "L3 WITH CREDENTIALID ",
                                              l3.CredentialID,
                                              " has OrderId :",
                                              unprovisionedOrder.IDOrdine,
                                              " NOT YET PROVISIONED. AS A RESULT THE EXPIRATION DATE UPDATE HAS BEEN SKIPPED"
                                              );
                                    }
                                    else if (l3.ExpireUtcTime != null && !l3.ExpireUtcTime.Equals(DateTime.MinValue))
                                    {
                                        dateExpire = l3.ExpireUtcTime;
                                    }

                                    st = _spidBl.ToArubaDeliveryCredentialStateID(
                                               _spidBl.ToServiceState(cred.IdServiceState.Value),
                                                l3.DeviceType,
                                                l3.Status);

                                    if ( cred.IdServiceState.HasValue 
                                    &&  !cred.IdServiceState.Equals((int)ServiceStatus.Deleted)
                                    && st.Equals(ServiceStatus.Deleted)
                                    )
                                    {
                                        toDelete.Add(new UpdateSpidService()
                                        {
                                            ServiceId = cred.ServiceID,
                                            CredentialId = cred.L3ExternalId.ToString(),
                                            LevelType = 3,
                                            ExpirationDateUtc = dateExpire,
                                            Status = (int)st,
                                        });
                                    }
                                    else
                                    {
                                        toUpdate.Add(new UpdateSpidService()
                                        {
                                            ServiceId = cred.ServiceID,
                                            CredentialId = cred.L3ExternalId.ToString(),
                                            LevelType = 3,
                                            ExpirationDateUtc = dateExpire,
                                            Status = (int)st,
                                        });
                                    }
                                }
                            }
                        }
                        #endregion L3
                    }

                    Result.ToUpdate = new List<UpdateSpidService>(toUpdate);
                    Result.ToDelete = new List<UpdateSpidService>(toDelete);
                }
            }
            catch (Exception ex)
            {
                AddInformation(SeverityType.ERROR, "Message: ", ex.Message, "StackTrace: ", ex.StackTrace);
            }
        }

        private void AddInformation(SeverityType typeSeverity, params object[] par)
        {
            System.Text.StringBuilder appender = new System.Text.StringBuilder(Result.Message);

            foreach (object item in par)
                appender.Append(item.ToString());

            if (typeSeverity > Result.Severity)
                Result.Severity = typeSeverity;

            Result.Message = appender.ToString();
        }
    }
}
