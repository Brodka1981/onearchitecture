using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Workflow.ESecurity.Spid.Import
{
    public class OPUpdateData : OperationBase<OPImportSpidUpdateDataRequest, OPImportSpidUpdateDataResponse, NullWorkflowOperationValidator<OPImportSpidUpdateDataRequest>>
    {
        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse() { }

        private readonly ISpidBusinessLayer _spidBl;

        public OPUpdateData(ISpidBusinessLayer spidBl, OPImportSpidUpdateDataRequest parameter) : base(parameter)
        {
            if (spidBl == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPUpdateData", "ISpidBusinessLayer"));
            _spidBl = spidBl;
        }

        public override void Run()
        {
            Result = new OPImportSpidUpdateDataResponse()
            {
                Severity = SeverityType.NONE,
                Message = string.Empty,
                StepName = this.GetType().Name,
                StepOrder = this.StepNumber,
                Updated = false,
            };

            if (Parameter == null)
            {
                AddInformation(SeverityType.WARNING, null, MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(Result.StepName, "Parameter").Message);
                return;
            }

            if (Parameter.CustomerID.Equals(0))
            {
                AddInformation(SeverityType.WARNING, null, MessageCodesESecurity.ERR_SPID_CHECK_IMPORT_ERROR.AddPar(string.Concat("CustomerID: ", Parameter.CustomerID, " not valid")).Message);
                return;
            }

            if (string.IsNullOrWhiteSpace(Parameter.OrderID))
            {
                AddInformation(SeverityType.WARNING, null, MessageCodesESecurity.ERR_SPID_CHECK_IMPORT_ERROR.AddPar(string.Concat("OrderID: null not valid")).Message);
                return;
            }

            if (Parameter.OptServices == null || !Parameter.OptServices.Any())
            {
                AddInformation(SeverityType.WARNING, null, MessageCodesESecurity.ERR_SPID_CHECK_IMPORT_ERROR.AddPar(string.Concat("OptServices: ", Parameter.OrderID, " is empty")).Message);
                return;
            }

            if (string.IsNullOrWhiteSpace(Parameter.ConventionCode))
            {
                AddInformation(SeverityType.WARNING, null, MessageCodesESecurity.ERR_SPID_CHECK_IMPORT_ERROR.AddPar(string.Concat("ConventionCode not found")).Message);
                return;
            }

            if (Parameter.IdentityService == null)
            {
                AddInformation(SeverityType.WARNING, null, MessageCodesESecurity.ERR_SPID_CHECK_IMPORT_ERROR.AddPar(string.Concat("IdentityService not found")).Message);
                return;
            }

            try
            {
                int tempOrderId = 0;
                DeliveryServiceOrder orderDelivery = null;
                // If parse return true, then the value of 'orderId' is a IDOrdine
                if (int.TryParse(Parameter.OrderID, out tempOrderId))
                {
                    tempOrderId = int.Parse(Parameter.OrderID);
                    orderDelivery = _spidBl.GetDeliveryServiceOrder(tempOrderId);
                }
                // if return false, then the value of 'orderId' is a MultiOrder (MOnnnnn)
                else
                    orderDelivery = _spidBl.GetOrdersByMultiOrderId(Parameter.OrderID);


                if (orderDelivery == null || orderDelivery.Lines == null || !orderDelivery.Lines.Any())
                {
                    AddInformation(SeverityType.ERROR, null, MessageCodesESecurity.ERR_SPID_ORDER_NOT_FOUND.Message + " " + Parameter.OrderID);
                    return;
                }

                var isConversion = _spidBl.IsConversionConvention(Parameter.ConventionCode);

                //check if expiredate must be write
                bool setExpireDate = _spidBl.IsImportedConventionForGenerateRenewOrder(Parameter.ConventionCode)
                                  || isConversion;

                // set all service like active
                int serviceStatusActive = (int)ServiceStatus.Active;
                int credentialIDConverted = 0;
                int durationConvertedInyears = 0;

                // list for clone OTP Credential
                // used for skip credentialid already updated
                List<string> otpCredential = new List<string>();
                if (Parameter.OptServices != null && Parameter.OptServices.Any())
                    Parameter.OptServices.ForEach(o => { otpCredential.Add(o.CredentialID); });

                // list for clone L3 Credential
                // used for skip credentialid already updated
                List<string> l3Credential = new List<string>();
                if (Parameter.L3Services != null && Parameter.L3Services.Any())
                    Parameter.L3Services.ForEach(l => { l3Credential.Add(l.CredentialID); });

                // object Delivery OTP
                SpidOTPServices otpToImport = null;

                // object Delivery L3
                SpidL3Services l3ToImport = null;

                SpidOtpType otpType;
                SpidL3Type l3Type;

                DateTime activationDateCalculated;

                bool identityProvisioned = false;

                foreach (var line in orderDelivery.Lines.OrderBy(h => h.ServiceLinkId))
                {

                    // reset
                    otpToImport = null;
                    l3ToImport = null;
                    credentialIDConverted = 0;
                    durationConvertedInyears = 0;

                    // check exists serviceid
                    if (!line.ServiceLinkId.HasValue)
                    {
                        AddInformation(SeverityType.WARNING, null, MessageCodesESecurity.ERR_SPID_PROVISIONING_ERROR.AddPar("Service not found for Order " + line.OrderId).Message);
                        continue;
                    }

                    var service = _spidBl.GetSpidServiceDetail(line.ServiceLinkId.Value);

                    // check exists service
                    if (service == null)
                    {
                        AddInformation(SeverityType.WARNING, null, MessageCodesESecurity.ERR_SPID_PROVISIONING_ERROR.AddPar("ServiceID  " + line.ServiceLinkId + "  not found").Message);
                        continue;
                    }

                    //Update Identity
                    if (!service.ParentServiceID.HasValue)
                    {
                        // skip identification and shipping cost
                        if (identityProvisioned)
                            continue;

                        try
                        {
                            // cambio aidp in caso di servizio trasferito
                            // NOTA: da sistemare quando i trasferimenti avranno uno stato proprio
                            // creare una operation apposita
                            if (isConversion)
                            {
                                var identityToDeprecated = _spidBl.GetSpidIdentityServiceByIdentityId(Parameter.IdentityService.IdentityID);
                                if (identityToDeprecated != null && identityToDeprecated.Any())
                                {
                                    foreach (var item in identityToDeprecated)
                                    {
                                        if (   !string.IsNullOrWhiteSpace(item.SpidIdentityId)
                                            && item.SpidIdentityId.Equals(Parameter.IdentityService.IdentityID, StringComparison.InvariantCultureIgnoreCase)
                                            && !string.IsNullOrWhiteSpace(item.SpidIdentityTypeCode)
                                        )
                                        {
                                            switch (_spidBl.ToIdentityType(item.SpidIdentityTypeCode))
                                            {
                                                case SpidIdentityType.SPID_IDENTITY_UNDERAGE:
                                                    // aggiornamento aidp con prefisso TRASF-
                                                    _spidBl.UpdateRootSpidService(
                                                    item.ServiceID,
                                                    string.Format("TRASF-{0}", Parameter.IdentityService.IdentityID),
                                                    Parameter.IdentityService.EncryptedIdentityID
                                                    );
                                                    break;
                                            }
                                        }
                                    }
                                }
                            }

                            //insert AIDP
                            _spidBl.FinalizeServiceIdentity(
                                    service.ServiceID,
                                    Parameter.IdentityService.IdentityID,
                                    Parameter.IdentityService.EncryptedIdentityID,
                                    Parameter.IdentityService.ActivatedDate,
                                    Parameter.IdentityService.DurationYears,
                                    serviceStatusActive);

                            // set expiredate
                            if (setExpireDate)
                                UpdateExpireDate(service.ServiceID, 1, Parameter.IdentityService.ActivatedDate, Parameter.IdentityService.ExpiresDate, serviceStatusActive);

                            identityProvisioned = true;


                        }
                        catch (Exception ex)
                        {
                            AddInformation(SeverityType.WARNING, ex, " Identity ServiceID:" + service.ServiceID);

                            if (ex.InnerException != null)
                                AddInformation(SeverityType.WARNING, ex.InnerException, " - Exception InnerException - ");
                        }
                    }
                    else
                    {
                        // check service has duration
                        if (!service.Duration.HasValue)
                        {
                            AddInformation(SeverityType.WARNING, null, MessageCodesESecurity.ERR_SPID_PROVISIONING_ERROR.AddPar("ServiceID  " + line.ServiceLinkId + "  not has duration").Message);
                            continue;
                        }

                        // calc duration in years
                        durationConvertedInyears = service.Duration.Value / 12;

                        // work with OTP
                        if (Parameter.OptServices != null && Parameter.OptServices.Any() && service.OTPServiceTypeId.HasValue && otpCredential.Any())
                        {
                            try
                            {
                                // calc otp type
                                otpType = _spidBl.ToSpidOtpType(service.OTPServiceTypeId.Value);

                                // get same OTP
                                otpToImport = Parameter.OptServices.Where(y =>
                                    otpCredential.Contains(y.CredentialID) // in list to elaborate
                                && otpType.Equals(y.OTPType) // same type                                    
                                && y.DurationYears.Equals(durationConvertedInyears) // same duration
                                && (!service.OTPExternatID.HasValue // not have credential
                                    || service.OTPExternatID.Value.ToString().Equals(y.CredentialID, StringComparison.InvariantCultureIgnoreCase) // or equal
                                    )
                                ).FirstOrDefault();

                                // if no data found and credentialid in ArubaDelivery is null
                                if (otpToImport == null && !service.OTPExternatID.HasValue)
                                {
                                    AddInformation(SeverityType.WARNING, null,
                                        MessageCodesESecurity.ERR_SPID_PROVISIONING_ERROR.AddPar(
                                            string.Format("No data found from OTP To import for ServiceID: {0}", service.ServiceID)
                                            ).Message
                                        );
                                    continue;
                                }

                                credentialIDConverted = int.Parse(otpToImport.CredentialID);

                                activationDateCalculated = otpToImport.ExpireDate.AddYears(otpToImport.DurationYears * -1);

                                //Update service with credentialid
                                _spidBl.FinalizeServiceOTP(service.ServiceID, credentialIDConverted, activationDateCalculated, serviceStatusActive);

                                //set expiredate
                                if (setExpireDate)
                                    UpdateExpireDate(service.ServiceID, 2, activationDateCalculated, otpToImport.ExpireDate, serviceStatusActive);

                            }
                            catch (Exception ex)
                            {
                                AddInformation(SeverityType.WARNING, ex, " OTP ServiceID:" + service.ServiceID);

                                if (ex.InnerException != null)
                                    AddInformation(SeverityType.WARNING, ex.InnerException, " - Exception InnerException - ");
                            }


                            //remove from list
                            if (otpToImport != null)
                                otpCredential.Remove(otpToImport.CredentialID);

                        }

                        // work with L3
                        if (Parameter.L3Services != null && Parameter.L3Services.Any() && service.L3ServiceTypeId.HasValue && l3Credential.Any())
                        {
                            try
                            {
                                // calc l3 type
                                l3Type = _spidBl.ToSpidL3Type(service.L3ServiceTypeId.Value);

                                // get same L3
                                l3ToImport = Parameter.L3Services.Where(u =>
                                    l3Credential.Contains(u.CredentialID) // in list to elaborate
                                && l3Type.Equals(u.Type) // same type                                    
                                && u.DurationYears.Equals(durationConvertedInyears) // same duration
                                && (!service.L3ExternalId.HasValue // not have credential
                                    || service.L3ExternalId.Value.ToString().Equals(u.CredentialID, StringComparison.InvariantCultureIgnoreCase) //or equal
                                    )
                                ).FirstOrDefault();

                                // if no data found and credentialid in ArubaDelivery is null
                                if (l3ToImport == null && !service.L3ExternalId.HasValue)
                                {
                                    AddInformation(SeverityType.WARNING, null,
                                      MessageCodesESecurity.ERR_SPID_PROVISIONING_ERROR.AddPar(
                                          string.Format("No data found from L3 To import for ServiceID: {0}", service.ServiceID)
                                          ).Message
                                      );
                                    continue;
                                }

                                credentialIDConverted = int.Parse(l3ToImport.CredentialID);

                                activationDateCalculated = l3ToImport.ExpireDate.AddYears(l3ToImport.DurationYears * -1);

                                //Update service with credentialid
                                _spidBl.FinalizeServiceL3(service.ServiceID, credentialIDConverted, serviceStatusActive);

                                // set expiredate
                                if (setExpireDate)
                                    UpdateExpireDate(service.ServiceID, 3, activationDateCalculated, l3ToImport.ExpireDate, serviceStatusActive);

                            }
                            catch (Exception ex)
                            {
                                AddInformation(SeverityType.WARNING, ex, " L3 ServiceID:" + service.ServiceID);

                                if (ex.InnerException != null)
                                    AddInformation(SeverityType.WARNING, ex.InnerException, " - Exception InnerException - ");
                            }

                            //if updated, then remove from list
                            if (l3ToImport != null)
                                l3Credential.Remove(l3ToImport.CredentialID);
                        }
                    }

                }

                Result.Updated = Result.Severity <= SeverityType.INFO;

            }
            catch (WorkflowOperationException wex)
            {
                AddInformation(SeverityType.ERROR, wex, wex.GetDescription());

                if (wex.InnerException != null)
                    AddInformation(SeverityType.ERROR, wex.InnerException, " - WorkflowOperationException InnerException - ");
            }
            catch (Exception ex)
            {
                AddInformation(SeverityType.FATAL, ex, string.Empty);

                if (ex.InnerException != null)
                    AddInformation(SeverityType.FATAL, ex.InnerException, " - Exception InnerException - ");
            }

        }


        private void UpdateExpireDate(int serviceId, int levelType, DateTime? activatedUtc, DateTime? expireUtc, int state)
        {
            _spidBl.UpdateSpidService(new UpdateSpidService()
            {
                ServiceId = serviceId,
                LevelType = levelType,
                ActivationDateUtc = activatedUtc,
                ExpirationDateUtc = expireUtc,
                Status = state
            });
        }

        private void AddInformation(SeverityType typeSeverity, Exception ex, string extraMessage)
        {
            if (typeSeverity > Result.Severity)
                Result.Severity = typeSeverity;

            var appender = new StringBuilder(Result.Message);

            if (!string.IsNullOrWhiteSpace(extraMessage))
                appender.Append(extraMessage);

            if (ex != null)
            {
                if (ex.Message != null && !string.IsNullOrWhiteSpace(ex.Message))
                {
                    appender.Append(" Message: ");
                    appender.Append(ex.Message);
                }
                if (ex.StackTrace != null && !string.IsNullOrWhiteSpace(ex.StackTrace))
                {
                    appender.Append(" StackTrace: ");
                    appender.Append(ex.StackTrace);
                }
            }

            Result.Message = appender.ToString();


        }

    }
}
