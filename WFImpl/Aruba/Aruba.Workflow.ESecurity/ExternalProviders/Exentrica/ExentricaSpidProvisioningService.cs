using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.ServiceModel;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.ExentricaAdminService;
using Aruba.ServiceReferences.ExentricaSignUpService;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Text.RegularExpressions;

namespace Aruba.Workflow.ESecurity.ExternalProviders.Exentrica
{
    public class ExentricaSpidProvisioningService
       :IDisposable
    {
        private const string logPrefix = "ExentricaSpidProvisioningService: ";  // could use nameof operator

        private bool disposed;
        private readonly string domain;
        private readonly string idpCode;

        private AIdPAdminService adminClient;
        private AIdPSignUpService signUpClient;
        private readonly ServiceReferences.ExentricaAdminService.spidAuthSysSecret adminAuthSecret;
        private readonly ServiceReferences.ExentricaSignUpService.spidAuthSysSecret signUpAuthSecret;
        private readonly ServiceReferences.ExentricaSignUpService.spidAuthSysUser signUpSysUser;

        private tipiStepPratiche[] steps;
        private bool executeAllSteps = false;

        public delegate bool DelegUpdateDeliverySpidServiceData(int serviceId, string identityId, string encryptedIdentityId, out int errorCode, out string errorMessage);

        public DelegUpdateDeliverySpidServiceData SaveSpidServiceDataHandler;
        
        public ExentricaSpidProvisioningService(string domain, string username, string password, string idpCode = "AIDP", bool ignoreSslErrors = false)
        {
            this.disposed = false;
            this.domain = domain;
            this.idpCode = idpCode;

            var serviceManager = new ServiceManager();
            adminClient = serviceManager.GetExentricaAdminService();
            signUpClient = serviceManager.GetExentricaSignUpService();


            //OperationContext.Current.OutgoingMessageProperties.Add(ServiceManager.Aruba_ServerCertificateValidationCallback, ignoreSslErrors);

            // usata solo per crypt
            adminAuthSecret = new ServiceReferences.ExentricaAdminService.spidAuthSysSecret
            {
                sysDomain = domain,
                sysUsername = username,
                sysPassword = password
            };

            signUpSysUser = new ServiceReferences.ExentricaSignUpService.spidAuthSysUser
            {
                sysDomain = domain,
                sysUsername = username,
                sysPassword = password
            };

            signUpAuthSecret = new ServiceReferences.ExentricaSignUpService.spidAuthSysSecret
            {
                sysDomain = domain,
                sysUsername = username,
                sysPassword = password
            };
        }

        public AddIdentityCredentialResponse AddIdentityCredential(AddIdentityCredentialRequest request)
        {
            if (this.disposed)
            { throw new ObjectDisposedException("ExentricaSpidProvisioningService"); }

            var addCredentialRequest = new spidRequestAddIdentityCredential
            {
                tipoCredenziale = request.TipoCredenziale,
                durataCredenziale = request.DurataCredenziale, /* Exentrica expects months */
                idSpid = request.SpidId,
                tipoToken = request.TipoToken,
                tipoTokenSpecified = request.TipoToken != tipoTokenEnum.UNDEFINED,
                scadenzaSupporto = request.ScadenzaSupporto.GetValueOrDefault(),
                scadenzaSupportoSpecified = request.ScadenzaSupporto.HasValue
            };

            var addCredentialResponse = signUpClient.addIdentityCredential(signUpSysUser, addCredentialRequest);

            return new AddIdentityCredentialResponse
            {
                Success = "ok".Equals(addCredentialResponse.status, StringComparison.InvariantCultureIgnoreCase),
                ErrorCode = addCredentialResponse.code,
                ErrorMessage = addCredentialResponse.message,
                CredentialId = addCredentialResponse.idCredenziale
            };            
        }

        public AllocateAidpDeVisuResponse AllocateAidpDeVisu(AllocateAidpDeVisuRequest request)
        {
            if (this.disposed)
                throw new ObjectDisposedException("ExentricaSpidProvisioningService");

            var aidpDeVisuType = request.DeVisuType.ToExentricaDeVisuType();
            var devisuRequest = new spidRequestIdentityDevisuType
            {
                idSpid = request.IdentityId,
                tipoDevisu = aidpDeVisuType
            };

            if (aidpDeVisuType == tipoDevisuEnum.DI_PERSONA)
            {
                devisuRequest.tipoDelegatoDevisu = ServiceReferences.ExentricaSignUpService.tipoDelegatoDevisuEnum.CGN;
                devisuRequest.tipoDelegatoDevisuSpecified = true;
            }

            var addDeVisuResponse = signUpClient.addIdentityDevisuType(signUpSysUser, devisuRequest);
            var success = "ok".Equals(addDeVisuResponse.status, StringComparison.InvariantCultureIgnoreCase) || addDeVisuResponse.code == "0387"; //0387 = already active

            return new AllocateAidpDeVisuResponse
            {
                Success = success,
                ErrorCode = success ? null : addDeVisuResponse.code,
                ErrorMessage = success ? null : addDeVisuResponse.message,
                IdentityId = request.IdentityId
            };
        }

        public ExternalProviders.Exentrica.DeleteSpidService DeleteSpidService(string IdSpid)
        {
            var deleteIdentityFullResponse = signUpClient.deleteIdentityFull(signUpSysUser,
                new spidRequestIdentityDelete() { idSpid = IdSpid });

            var success = "ok".Equals(deleteIdentityFullResponse.status, StringComparison.InvariantCultureIgnoreCase)
                            || deleteIdentityFullResponse.code == "0251"; //0251 = id not found

            return new Exentrica.DeleteSpidService
            {
                Success = success,
                ErrorCode = success ? null : deleteIdentityFullResponse.code,
                ErrorMessage = success ? null : deleteIdentityFullResponse.message
            };
        }

        private bool IsStepToDo(string stepCode)
        {
           return steps.Any(x => x.codice.Equals(stepCode));
        }
        private bool IsStepToDo(Aruba.ServiceReferences.ExentricaSignUpService.tipoStepPraticaEnum step)
        {
            if (executeAllSteps)
                return true;

            return steps.Any(x => x.codiceEnum.Equals(step));
        }

        public AllocateAidpIdentityResponse AllocateAidpIdentity(AllocateAidpIdentityRequest request/*,DeliveryServiceOrder order,int serviceId*/)
        {
            if (this.disposed)
                throw new ObjectDisposedException("ExentricaSpidProvisioningService");

            var customer = request.Customer;
            if (customer.Type == AidpCustomerType.Unknown)
            {
                throw new InvalidOperationException("Customer {0} has no Customer Type.".FormatEx(customer.Id));
            }

            var isIndividual = customer.Type == AidpCustomerType.Individual;
            var identityTypeEx = customer.Type.ToExentricaIdentityType();
            var devisuTypeEx = request.DeVisuType.ToExentricaDeVisuType();

            var allocReq = new spidRequestAllocateIdentity
            {
                codiceIdp = request.IdpCode ?? this.idpCode,
                dominio = request.Domain ?? this.domain,
                externalId = request.ExternalId,
                tipoDevisu = devisuTypeEx,
                tipoDevisuSpecified = true,
                tipoIdentita = identityTypeEx,
                tipoIdentitaSpecified = true,
                durataContrattuale = request.DurataContrattuale
            };

            if (devisuTypeEx == tipoDevisuEnum.DI_PERSONA)
            {
                allocReq.tipoDelegatoDevisu = ServiceReferences.ExentricaSignUpService.tipoDelegatoDevisuEnum.CGN;
                allocReq.tipoDelegatoDevisuSpecified = true;
            }

            int? countryId = GetExentricaCountryId(customer.Country);
            int? municipalityId = GetExentricaMunicipalityIdFromCode(customer.MunicipalityCode)
                ?? GetExentricaMunicipalityIdFromName(customer.Municipality);
            int? zipCodeId = GetExentricaZipCodeId(municipalityId, customer.ZipCode);

            //fill steps array
            //if a step is present in the array then that step is to be executed
            string getStepsSpidIdentityId = GetSteps(request);

            spidResultIdentity allocIdentityResponse;
            bool success = false;
            string errMsg = string.Empty;
            string spidId = string.Empty;
            string encryptedSpidId = string.Empty;
            //SWVS-398
            if (!String.IsNullOrEmpty(getStepsSpidIdentityId))
            {
                allocIdentityResponse = new spidResultIdentity
                {
                    code = "0000",
                    message = string.Empty,
                    status = "OK",
                    idSpid = getStepsSpidIdentityId,
                };
                spidId = getStepsSpidIdentityId;
                success = true;
                //encryptedSpidId = request.SpidEncryptedIdentityId;
                spidResultCipher cryptResponse = EncriptIdentityId(spidId);
                encryptedSpidId = cryptResponse.output;
            }
            else
            {
                allocIdentityResponse = signUpClient.allocateIdentity(
                    signUpSysUser,
                    allocReq);

                spidId = allocIdentityResponse.idSpid;
                success = !string.IsNullOrWhiteSpace(spidId);
                errMsg = "{0} - {1}".FormatEx(
                    allocIdentityResponse.status ?? "unknown status",
                    allocIdentityResponse.message ?? "no message");

                if (!success)
                {
                    if (allocIdentityResponse.code == "1052" || allocIdentityResponse.code == "0384")
                    {
                        success = TryRecoverIdentityId(allocReq.dominio, request.ExternalId, out spidId);

                        if (!success)
                        {
                            return new AllocateAidpIdentityResponse
                            {
                                Success = false,
                                ErrorMessage = errMsg,
                                ErrorCode = allocIdentityResponse.code ?? "unknown error code"
                            };
                        }
                    }
                    else
                    {
                        return new AllocateAidpIdentityResponse
                        {
                            Success = false,
                            ErrorMessage = errMsg,
                            ErrorCode = allocIdentityResponse.code ?? "unknown error code"
                        };
                    }

                }
                spidResultCipher cryptResponse = EncriptIdentityId(spidId);
                encryptedSpidId = cryptResponse.output;

                if (SaveSpidServiceDataHandler == null)
                    throw new Exception("Delegate for saving delivery IdentityId is missing");

                int errorCode;
                string errorMessage = string.Empty;
                if (!SaveSpidServiceDataHandler(request.serviceId, spidId, encryptedSpidId, out errorCode, out errorMessage))
                {
                    errMsg = "Unable to persist Spid Provisioning IdentityId for Service {0}".FormatEx(
                        request.serviceId);
                    Trace.TraceError(errMsg);

                    throw new WorkflowOperationException(
                        MessageCodesESecurity.ERR_SPID_ORDER_PROVISIONING_FAILED_DELIVERY_CANNOT_UPDATE_DATA,
                        errMsg);
                }
            }

            // set and lock customer data:
            // Nome, Cognome, Ragione Sociale, Nazione, Provincia, Comune, Indirizzo,
            // CAP, Partita IVA, Codice Fiscale, Telefono, Cellulare, Fax, Email

            if (IsStepToDo(tipoStepPraticaEnum.DATI_ANAGRAFICI_ALLOCATI))
            {
                var legalRepFiscalCode = customer.Type == AidpCustomerType.Individual
                    || customer.TypeInOrder == ReadModel.Enums.SubjectLegalType.Freelance
                    || customer.TypeInOrder == ReadModel.Enums.SubjectLegalType.IndividualBusiness
                        ? customer.FiscalCode
                        : string.Empty;

                var hasLegalRepFiscalCode = !string.IsNullOrWhiteSpace(legalRepFiscalCode);
                var fullName = (customer.FirstName ?? "" + customer.LastName ?? "").Trim();
                var hasName = !string.IsNullOrWhiteSpace(fullName);
                if (hasName || hasLegalRepFiscalCode)
                {
                    var updateIdAnagraphicalDataResponse = signUpClient.updateIdentityAnagraphicalData(
                        signUpSysUser,
                        new spidRequestUpdateIdentityAnagraphicalData
                        {
                            idSpid = spidId,
                            codiceFiscale = legalRepFiscalCode,
                            dataNascitaSpecified = false,
                            sessoSpecified = false,
                            locked = true
                        });

                    // E' capitato che l'update non andasse a buon fine se l'idspid era stato recuperato con la TryRecoverIdentityId.
                    // Le informazioni dovrebbero comunque essere state scritte in precedenza (codice errore 0233).

                // Non sollevare eccezione per i codici 0593 e 0592 (err code per registrazione già avvenuta in precedenza->continuare).
                if (updateIdAnagraphicalDataResponse.status != "OK"
                        && updateIdAnagraphicalDataResponse.code != "0233"
                        && updateIdAnagraphicalDataResponse.code != "0592"
                        && updateIdAnagraphicalDataResponse.code != "0593")
                    {
                        errMsg = string.Format("Unable to update SPID (SPIDID:{1}) Identity Anagraphical Data. {0}",
                             updateIdAnagraphicalDataResponse.ToSpidResultString(), spidId);

                        throw new WorkflowAnagraphicDataUpdateException(updateIdAnagraphicalDataResponse.message, new InvalidOperationException(errMsg));
                    }

                    updateIdAnagraphicalDataResponse = signUpClient.updateIdentityAnagraphicalData(
                      signUpSysUser,
                      new spidRequestUpdateIdentityAnagraphicalData
                      {
                          idSpid = spidId,
                          nome = customer.FirstName,
                          cognome = customer.LastName,
                          dataNascitaSpecified = false,
                          sessoSpecified = false,
                          locked = false
                      });

                if (updateIdAnagraphicalDataResponse.status != "OK"
                    && updateIdAnagraphicalDataResponse.code != "0233"
                    && updateIdAnagraphicalDataResponse.code != "0592"
                    && updateIdAnagraphicalDataResponse.code != "0593")
                    {
                        Trace.WriteLine(string.Format("Error while updating SPID Identity Anagraphical Data. {0}",
                                updateIdAnagraphicalDataResponse.ToSpidResultString()));
                    }
                }
            }

            if (customer.Type == AidpCustomerType.Individual && IsStepToDo(tipoStepPraticaEnum.DATI_RESIDENZA_E_DOMICILIO_ALLOCATI))
            {
                string streetNumber;
                string streetName;
                GetStreetNumber(customer.Address, out streetNumber, out streetName);

                var updateIdResidentialDataReq = new spidRequestUpdateIdentityResidentialData
                {
                    idSpid = spidId,
                    indirizzoResidenza = streetName,
                    civicoResidenza = streetNumber,
                    vlCapResidenza = zipCodeId.HasValue ? null : customer.ZipCode,
                    locked = false
                };

                if (countryId.HasValue)
                {
                    updateIdResidentialDataReq.idNazioneResidenza = countryId.GetValueOrDefault(0);
                    updateIdResidentialDataReq.idNazioneResidenzaSpecified = true;
                }

                if (municipalityId.HasValue)
                {
                    updateIdResidentialDataReq.idComuneResidenza = municipalityId.GetValueOrDefault(0);
                    updateIdResidentialDataReq.idComuneResidenzaSpecified = true;

                }

                if (zipCodeId.HasValue)
                {
                    updateIdResidentialDataReq.idCapResidenza = zipCodeId.GetValueOrDefault(0);
                    updateIdResidentialDataReq.idCapResidenzaSpecified = true;
                }

                // SWVS-400 - copy residential dato to domicile data
                CopyResidentialDataToDomicileFields(updateIdResidentialDataReq);

                var updateIdentityResidentialDataResp = signUpClient.updateIdentityResidentialData(
                    signUpSysUser,
                    updateIdResidentialDataReq);

                if (updateIdentityResidentialDataResp.status != "OK")
                {
                    // non sono campi locked quindi non diamo errore in nel caso in sui non siano validi
                    errMsg = string.Format("Unable to update SPID Identity Residential Data. {0}",
                            updateIdentityResidentialDataResp.ToSpidResultString());
                    Trace.WriteLine(errMsg);
                }

            }
            else if (customer.Type == AidpCustomerType.LegalEntity && IsStepToDo(tipoStepPraticaEnum.DATI_AZIENDA_ALLOCATI))
            {

                var updateIdCompanyLockedDataReq = new spidRequestUpdateIdentityCompanyData
                {
                    idSpid = spidId,
                    partitaIva = customer.VatNo,
                    locked = true,
                };

                // update locked fields first
                var updateIdentityCompanyLockedDataResp = signUpClient.updateIdentityCompanyData(
                    signUpSysUser,
                    updateIdCompanyLockedDataReq);

                if (updateIdentityCompanyLockedDataResp.status != "OK")
                {
                    errMsg = string.Format("Unable to update SPID Identity Company Data (locked fields). {0}",
                            updateIdentityCompanyLockedDataResp.ToSpidResultString());
                    throw new WorkflowAnagraphicDataUpdateException(updateIdentityCompanyLockedDataResp.message, new InvalidOperationException(errMsg));

                }

                string streetNumber;
                string streetName;
                GetStreetNumber(customer.Address, out streetNumber, out streetName);

                var updateIdCompanyNonLockedDataReq = new spidRequestUpdateIdentityCompanyData
                {
                    idSpid = spidId,
                    ragioneSociale = customer.BusinessName,
                    indirizzoSedeLegale = streetName,
                    civicoSedeLegale = streetNumber,
                    vlCapSedeLegale = zipCodeId.HasValue ? null : customer.ZipCode,
                    codiceFiscale = !string.IsNullOrWhiteSpace(customer.FiscalCode) ? customer.FiscalCode : customer.VatNo,
                    locked = false
                };

                if (countryId.HasValue) updateIdCompanyNonLockedDataReq.idNazioneSedeLegale = countryId.GetValueOrDefault(0);
                if (municipalityId.HasValue) updateIdCompanyNonLockedDataReq.idComuneSedeLegale = municipalityId.GetValueOrDefault(0);
                if (zipCodeId.HasValue) updateIdCompanyNonLockedDataReq.idCapSedeLegale = zipCodeId.GetValueOrDefault(0);

                // then update non-locked data
                var updateIdentityCompanyNonLockedDataResp = signUpClient.updateIdentityCompanyData(
                    signUpSysUser,
                    updateIdCompanyNonLockedDataReq);

                if (updateIdentityCompanyNonLockedDataResp.status != "OK")
                {
                    Trace.WriteLine(string.Format("Error while updating SPID Identity Company Data: {0}",
                        updateIdentityCompanyNonLockedDataResp.ToSpidResultString()));
                }
            }

            //https://arubasw.atlassian.net/browse/VS-192
            if (!string.IsNullOrWhiteSpace(request.Customer.RegistryCellNumber) && IsStepToDo(tipoStepPraticaEnum.TELEFONO_ALLOCATO))
            {
                try
                {
                    var updateMobilePhoneResult = signUpClient.modifyIdentityPhoneRequest(signUpSysUser,
                        new spidRequestIdentityPhone()
                        {
                            idSpid = spidId,
                            telefono = request.Customer.RegistryCellNumber
                        });
                    if (!"ok".Equals(updateMobilePhoneResult.status, StringComparison.InvariantCultureIgnoreCase))
                    {
                        Trace.WriteLine("Cell number not updated");
                    }
                }
                catch (Exception ex)
                {
                    Trace.WriteLine("Unable to update cell number: {0}".FormatEx(ex));
                }
            }
            if (!string.IsNullOrWhiteSpace(request.Customer.RegistryEmail) && IsStepToDo(tipoStepPraticaEnum.EMAIL_ALLOCATA))
            {
                try
                {
                    var updateEmailResult = signUpClient.modifyIdentityEmailRequest(signUpSysUser,
                        new spidRequestIdentityEmail()
                        {
                            idSpid = spidId,
                            email = request.Customer.RegistryEmail
                        });
                    if (!"ok".Equals(updateEmailResult.status, StringComparison.InvariantCultureIgnoreCase))
                    {
                        Trace.WriteLine("Email address not updated");
                    }
                }
                catch (Exception ex)
                {
                    Trace.WriteLine("Unable to update email address: {0}".FormatEx(ex));
                }

            }

            return new AllocateAidpIdentityResponse
            {
                IdentityId = spidId,
                EncryptedIdentityId = encryptedSpidId,
                Success = success,
                ErrorMessage = errMsg,
                ErrorCode = allocIdentityResponse.code ?? "unknown error code"
            };
        }

        private string GetSteps(AllocateAidpIdentityRequest request)
        {
            string outAidp = null;
            steps = GetIdentityPendingAllocateSteps(null, request.ExternalId, out outAidp).listaTipiStepPratiche;

            if (string.IsNullOrEmpty(outAidp))
                executeAllSteps = true;
            else
                executeAllSteps = false;

            return outAidp;
        }

        private spidResultCipher EncriptIdentityId(string spidId)
        {
            var cryptResponse = adminClient.crypt(
                adminAuthSecret,
                new spidRequestCipher { input = spidId });

            if (cryptResponse.status != "OK")
            {
                throw new InvalidOperationException(string.Format("Unable to encrypt SPID Identity ID. {0}",
                    cryptResponse.ToSpidResultString()));
            }

            return cryptResponse;
        }

        private static void CopyResidentialDataToDomicileFields(spidRequestUpdateIdentityResidentialData updateIdResidentialDataReq)
        {
            updateIdResidentialDataReq.indirizzoDomicilio = updateIdResidentialDataReq.indirizzoResidenza;
            updateIdResidentialDataReq.civicoDomicilio = updateIdResidentialDataReq.civicoResidenza;
            updateIdResidentialDataReq.vlCapDomicilio = updateIdResidentialDataReq.vlCapResidenza;

            if (updateIdResidentialDataReq.idComuneResidenzaSpecified)
            {
                updateIdResidentialDataReq.idComuneDomicilio = updateIdResidentialDataReq.idComuneResidenza;
                updateIdResidentialDataReq.idComuneDomicilioSpecified = true;
            }

            if (updateIdResidentialDataReq.idCapResidenzaSpecified)
            {
                updateIdResidentialDataReq.idCapDomicilio = updateIdResidentialDataReq.idCapResidenza;
                updateIdResidentialDataReq.idCapDomicilioSpecified = true;
            }

            if (updateIdResidentialDataReq.idNazioneResidenzaSpecified)
            {
                updateIdResidentialDataReq.idNazioneDomicilio = updateIdResidentialDataReq.idNazioneResidenza;
                updateIdResidentialDataReq.idNazioneDomicilioSpecified = true;
            }
        }

        public bool GetStreetNumber(string fullAddress, out string streetNumber, out string streetName)
        {
            streetNumber = string.Empty;
            streetName = string.Empty;

            if (string.IsNullOrWhiteSpace(fullAddress))
                return false;

            try
            {
                string filterAddressNumber = @"[0-9]+[\/a-zA-Z0-9]{0,4}[\s]*$";
                string filterAddressName = @"^[\w\W]+[\w]{1}(?=[\W\s]+[0-9]+[\/a-zA-Z0-9]{0,4}[\s]*$)";

                Regex filter = new Regex(filterAddressNumber);

                Match match = filter.Match(fullAddress);
                if (match.Success)
                {
                    streetNumber = match.Value;
                    streetName = fullAddress.Substring(0, fullAddress.Length - streetNumber.Length);

                    filter = new Regex(filterAddressName);
                    match = filter.Match(fullAddress);
                    if (match.Success)
                    {
                        streetName = match.Value;
                        return true;
                    }
                    return true;
                }
            }
            catch{}

            streetName = fullAddress;
            return false;
        }

        public AddOtpDeviceResponse AddOtpDevice(AddOtpDeviceRequest request)
        {
            if (this.disposed)
                throw new ObjectDisposedException("ExentricaSpidProvisioningService");

            bool success;

            var levelResponse = signUpClient.addIdentitySpidLevel(signUpSysUser,
                new spidRequestIdentitySpidLevel
                {
                    idSpid = request.IdentityId,
                    tipoLivelloSpid = tipoLivelloSpidEnum.SPID2
                });
            //errorcode 0260: spid is already level 2
            success = string.Equals("ok", levelResponse.status, StringComparison.InvariantCultureIgnoreCase) ||
                        levelResponse.code == "0260";
            if (!success)
            {
                var errorMsg = "unable to add {0} to identity {1}: {2} - {3}".FormatEx(
                                    request.DeviceType,
                                    request.IdentityId,
                                    levelResponse.status ?? "unknown status",
                                    levelResponse.message ?? "no message");
                return new AddOtpDeviceResponse
                {
                    Success = false,
                    ErrorCode = levelResponse.code,
                    ErrorMessage = errorMsg
                };
            }

            var tokenType = request.DeviceType.ToExentricaTokenType();
            var response = signUpClient.addIdentityCredential(
                    signUpSysUser,
                    new spidRequestAddIdentityCredential
                    {
                        durataCredenziale = request.DurationInYears /* Exentrica expects months */,
                        idSpid = request.IdentityId,
                        tipoCredenziale = request.DeviceType.ToExentricaCredentialType(),
                        tipoToken = tokenType,
                        tipoTokenSpecified = (tokenType != tipoTokenEnum.UNDEFINED)
                    });

            Trace.WriteLine(string.Format("addIdentityCredential: idSpid {0},tipoCredenziale {1},tipoToken {2}  ",
                          request.IdentityId, request.DeviceType.ToExentricaCredentialType(), tokenType));

            success = !string.IsNullOrWhiteSpace(response.idSpid);
            var errMsg = "unable to add {0} to identity {1}: {2} - {3}".FormatEx(
                request.DeviceType,
                request.IdentityId,
                response.status ?? "unknown status",
                response.message ?? "no message");

            return new AddOtpDeviceResponse
            {
                DeviceId = success ? (int?)response.idCredenziale : null,
                Success = success,
                ErrorMessage = errMsg,
                ErrorCode = response.code ?? "unknown error code"
            };
        }

        ///
        /// 
        /// 
        /// <summary>
        /// Return a List Credentials based on IdentityId and Spid Level. If not find any, return empty list.
        /// </summary>
        /// <param name="idSpid">IdentityId</param>
        /// <param name="tipoLivello">tipoLivello</param>
        public List<utentiCredenziali> GetIdentityCredential(string idSpid, tipoLivelloSpidEnum tipoLivello)
        {
            List<utentiCredenziali> result = new List<utentiCredenziali>();

            var response = signUpClient.getIdentityCredentials(signUpAuthSecret,
                new spidRequestIdentitySpidLevel
                {
                    idSpid = idSpid,
                    tipoLivelloSpid = tipoLivello
                });

            if (response.status == "OK")
            {
                if (response.listaLivelli.Any())
                {
                    if (response.listaLivelli.First().listaCredenziali.Any())
                    {
                        result = response.listaLivelli.First().listaCredenziali.ToList();
                    }
                }
            }
            else
            {
                throw new InvalidOperationException(string.Format("Unable to retrieve credential for SPID services {0}. {1}",
                    idSpid,
                    response.ToSpidResultString()));
            }

            return result;
        }

        public tipiStatiCredenziali GetIdentityCredentialStatus(string idSpid, int idCredenziale)
        {
            var response = signUpClient.getIdentityCredentialStatus(signUpAuthSecret, new spidRequestIdentityCredential
            {
                idCredenziale = idCredenziale,
                idSpid = idSpid
            });

            if (response.status == "OK")
            {
                return response.statoCredenziale;
            }
            else
            {
                throw new InvalidOperationException(string.Format("Unable to retrieve credential status for SPID Services {0} with credentials {1}. {2}",
                    idSpid,
                    idCredenziale,
                    response.ToSpidResultString()));
            }
        }

        private int? GetExentricaCountryId(string country)
        {
            var response = signUpClient.listElencoNazioni(signUpAuthSecret,
                new spidRequestListaNazioni
                {
                    denominazioneNazione = country,
                });

            if (response.code != "0000")
            {
                throw new InvalidOperationException(string.Format("Unable to obtain a Country Id from string \"{0}\". {1}",
                    country,
                    response.ToSpidResultString()));
            }

            var countryId = (response.listaNazioni ?? new nazioni[0])
                .Where(c => (c.codiceAlpha2 ?? "").ToUpperInvariant() == country.ToUpperInvariant())
                .Select(c => c.idNazioneSpecified ? (int?)c.idNazione : null).FirstOrDefault();

            return countryId;
        }

        private int? GetExentricaMunicipalityIdFromCode(string municipalityCode)
        {
            var req = new spidRequestListaComuni
            {
                codiceIstatComune = municipalityCode,
                includiSoppressi = ServiceReferences.ExentricaSignUpService.trueFalseEnum.FALSE,
            };

            var resp = signUpClient.listElencoComuni(
                signUpAuthSecret,
                req);

            var municipalities = (resp.listaComuni ?? new comuni[0]);
            var municipalityId = municipalities
                .Where(c => municipalities.Count() == 1)
                .Select(c => c.idComuneSpecified ? (int?)c.idComune : null)
                .FirstOrDefault();

            return municipalityId;
        }

        private int? GetExentricaMunicipalityIdFromName(string municipality)
        {
            var id = GetExentricaMunicipalityIdFromNameCore(municipality);
            if (id != null) return id;
            var fixedMunicipality = ExentricaExtensions.TurnVowelAndApostropheToAccentedVowel(municipality);
            Trace.WriteLine("Customer Municipality \"{0}\" changed to \"{1}\".".FormatEx(municipality, fixedMunicipality));
            id = GetExentricaMunicipalityIdFromNameCore(fixedMunicipality);
            return id;
        }

        private int? GetExentricaMunicipalityIdFromNameCore(string municipality)
        {
            var response = signUpClient.listElencoComuni(
                signUpAuthSecret,
                new spidRequestListaComuni
                {
                    denominazioneComune = municipality,
                    includiSoppressi = ServiceReferences.ExentricaSignUpService.trueFalseEnum.FALSE,
                });

            var municipalities = (response.listaComuni ?? new comuni[0]);
            var municipalityId = municipalities
                .Where(c => municipalities.Count() == 1)
                .Select(c => c.idComuneSpecified ? (int?)c.idComune : null)
                .FirstOrDefault();

            return municipalityId;
        }

        private int? GetExentricaZipCodeId(int? municipalityId, string zipCode)
        {
            var req = new spidRequestListaCap()
            {
                idComune = municipalityId.GetValueOrDefault(0)
            };
            var resp = signUpClient.listElencoCap(signUpAuthSecret, req);

            var zipCodeId = (resp.listaCap ?? new cap[0])
                .Where(zc => (zc.cap1 ?? "").Trim() == zipCode.Trim())
                .Select(zc => zc.idCapSpecified ? (int?)zc.idCap : null)
                .FirstOrDefault();

            return zipCodeId;
        }

        private bool TryRecoverIdentityId(string domain, string externalId, out string spidId)
        {
            var response = signUpClient.getIdentityPendingAllocateSteps(signUpAuthSecret,
                new spidRequestIdentityExternal
                {
                    dominio = domain,
                    externalId = externalId
                });

            spidId = response.idSpid;
            return response.status == "OK";
        }

        public spidResultIdentityDossiersStepsTypes GetIdentityPendingAllocateSteps(string domain, string externalId, out string spidId)
        {
            spidResultIdentityDossiersStepsTypes response = signUpClient.getIdentityPendingAllocateSteps(signUpAuthSecret,
                new spidRequestIdentityExternal
                {
                    dominio = domain ?? this.domain,
                    externalId = externalId
                });

            spidId = response.idSpid;
            return response;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposed)
                return;

            if (disposing)
            {
                try
                {
                    //wcf service disposal may throw exceptions..
                    ((IDisposable)signUpClient).Dispose();

                    ((IDisposable)adminClient).Dispose();
                }
                catch { }
            }
            disposed = true;
        }


        public RenewIdentityCredentialResponse UpdateIdentityCredential(RenewIdentityCredentialRequest toUpdate)
        {
            try
            {
                spidResultRenewIdentityCredential res = signUpClient.renewIdentityCredential(signUpSysUser, new spidRequestRenewIdentityCredential
                {
                    durataCredenziale = toUpdate.DurataCredenziale,
                    idCredenziale = toUpdate.IdCredenziale,
                    idSpid = toUpdate.IdSpid
                });

                return new RenewIdentityCredentialResponse {
                    Code = res.code.ToInt(),
                    Message = res.message,
                    Status = res.status
                };
            }
            catch (Exception ex)
            {
                Trace.WriteLine("Unable to update IdentityCredential: {0}".FormatEx(toUpdate.IdCredenziale));
                 return new RenewIdentityCredentialResponse
                {
                    Code = -1,
                    Message = ex.Message,
                    Status = "KO"
                };              
            }

        }

        /// <summary>
        /// Get Dvo's Identity  from Exentrica
        /// </summary>
        /// <param name="spidID">Service ID of SPID service on Delivery</param>
        /// <returns>ExentricaSpidDvoIdentity</returns>
        public Entities.ExentricaSpidDvoIdentity GetExentricaIdentityDevisu(string spidID, tipoDevisuEnum type)
        {
            // init
            string formatMessage = "[GetExentricaIdentityDevisu] Error with SpidId : {0} Message : {1}";
            Entities.ExentricaSpidDvoIdentity res = null;
            try
            {
                // check services
                if (signUpClient == null)
                    throw new Exception("signUpClient not initialized");

                // check input
                if (string.IsNullOrEmpty(spidID))
                    throw new ArgumentNullException("spidID");

                // create object identity
                spidRequestIdentity identity = new spidRequestIdentity() { idSpid = spidID };

                // call service 'loadIdentityDevisu'
                spidResultIdentityDevisu respIdentity = signUpClient.loadIdentityDevisu(signUpAuthSecret, identity);

                // if not OK - nel caso logghiamo che è andata KO
                if (respIdentity == null)
                    throw new Exception("Error calling 'loadIdentityDevisu' ");

                if (!respIdentity.status.Equals("OK"))
                    throw new Exception(respIdentity.status + " - " + respIdentity.message);

                if (!respIdentity.listaDevisu.Any())
                    throw new Exception("Devisu not founded");

                // Get devisu online
                utentiDevisu devisu = respIdentity.listaDevisu.FirstOrDefault(o => o.tipoDevisu.codiceEnum.Equals(type));

                // if exists and dvo code ( attributo ) is not empty
                if (devisu == null)
                    throw new Exception("Exentrica Dvo session not founded");

                //Mapping
                res = new Entities.ExentricaSpidDvoIdentity(){
                      Attributo = devisu.attributo
                    , IdDevisu = devisu.idDevisu
                    , Retry = devisu.retry
                    , tsDevisu = devisu.tsDevisu
                };

                if (devisu.tipoDevisu != null)
                    res.TypeDevisu = new Entities.ExentricaSpidDvoIdentityType()  {
                          Codice = devisu.tipoDevisu.codice
                        , Id = devisu.tipoDevisu.id
                        , Descrizione = devisu.tipoDevisu.descrizione
                        , Weight = devisu.tipoDevisu.weight
                        , CodiceEnum = devisu.tipoDevisu.codiceEnum.ToString() // tipoDevisuEnum                          
                    };

                if(devisu.tipoEsitoDevisu != null) 
                    res.TypeResultDevisu = new Entities.ExentricaSpidDvoIdentityTypeResult() {
                          Id = devisu.tipoEsitoDevisu.id
                        , Codice = devisu.tipoEsitoDevisu.codice
                        , CodiceEnum = devisu.tipoEsitoDevisu.codiceEnum.ToString() // tipoEsitoDevisuEnum
                        , Descrizione = devisu.tipoEsitoDevisu.descrizione
                        , Reconfirm = devisu.tipoEsitoDevisu.reconfirm.Equals(ServiceReferences.ExentricaSignUpService.trueFalseEnum.TRUE)
                        , Reusable = devisu.tipoEsitoDevisu.reusable.Equals(ServiceReferences.ExentricaSignUpService.trueFalseEnum.TRUE)
                    };

            }// catch error's type
            catch (ArgumentNullException argEx)
            {
                throw new Exception(string.Format(formatMessage, spidID, "Missing input " + argEx.ParamName));
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format(formatMessage, spidID, ex.Message));
            }

            return res;
        }

        /// <summary>
        /// Get Dvo's Details from Exentrica, mainly the link.
        /// </summary>
        /// <param name="spidID">Service ID of SPID service on Delivery</param>
        /// <param name="dvoCode">Dvo code of SPID's Recognitazione service on Delivery</param>
        /// <returns>ExentricaSpidDvoDetails</returns>
        public Entities.ExentricaSpidDvoDetails GetExentricaDevisuDetails(string spidID, string dvoCode)
        {

            //init
            string formatMessage = "[GetExentricaDevisuDetails] Error with SpidId : {0} - Error : {1}";
            Entities.ExentricaSpidDvoDetails res = null;

            try
            {
                // check input
                if (string.IsNullOrEmpty(spidID))
                    throw new ArgumentNullException("spidID");

                if (string.IsNullOrEmpty(dvoCode))
                    throw new ArgumentNullException("dvoCode");

                // with dvo code, request link if exists
                spidRequestIdentityDvoCode dvoRequest = new spidRequestIdentityDvoCode(){
                         idSpid = spidID
                        ,codiceDVO = dvoCode
                };

                // call 'getIdentityDevisuOnLineLink'
                spidResultIdentityDevisuInfo dvoResponse = signUpClient.getIdentityDevisuOnLineLink(signUpSysUser, dvoRequest);

                // check if is OK
                if (dvoResponse == null)
                    throw new Exception("Dvo session not founded");

                if (!dvoResponse.status.Equals("OK"))
                    throw new Exception(dvoResponse.status + " - " + dvoResponse.message);

                // Mapping
                if (dvoResponse.devisuInfo != null)                    
                    res = new Entities.ExentricaSpidDvoDetails()
                    {
                         SpidId = dvoResponse.devisuInfo.idSpid
                        ,DevisuId = dvoResponse.devisuInfo.idDevisu // id devisu exentrica
                        ,Retry = dvoResponse.devisuInfo.retry
                        ,Link = dvoResponse.devisuInfo.link
                        ,Attributo = dvoResponse.devisuInfo.attributo
                        ,Enabled = dvoResponse.devisuInfo.enabled.Equals(ServiceReferences.ExentricaSignUpService.trueFalseEnum.TRUE)
                    };
               
            } // catch error's type
            catch (ArgumentNullException argEx)
            {
                throw new Exception(string.Format(formatMessage, spidID, "Missing input " + argEx.ParamName));
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format(formatMessage, spidID, ex.Message));
            }

            return res;
        }

        public utentiSpid GetIdentityFull(string idSpid)
        {
            spidResultIdentityUser response = signUpClient.loadIdentityFull(signUpAuthSecret, new spidRequestIdentity { idSpid = idSpid });

            if (response == null || !response.status.ToUpperInvariant().Equals("OK"))
                throw new InvalidOperationException(string.Format("loadIdentityFull : unable to retrieve data for SPID Services {0} - Error : {1}", idSpid, response == null ? string.Empty : response.ToSpidResultString()));

            return response.utente;

        }

        /// <summary>
        /// the level 1 is not identity, but it's the level 1 "password" credential.
        /// For our purpose, the "password" credential exists together identity,
        /// so we update data from identity into password credential
        /// </summary>
        /// <param name="aidp">string</param>
        /// <returns>utentiCredenziali</returns>
        public utentiCredenziali GetIdentity(string aidp)
        {
            
            utentiCredenziali identityResult = null;
            utentiSpid resIdentity = null;
            List<utentiCredenziali> list = null;

            // get full identity spid data service
            resIdentity = GetIdentityFull(aidp);

            //Li devo prendere tutti
            list = GetIdentityCredential(aidp, tipoLivelloSpidEnum.SPID1);

            // Get Password like identity service
            // by ref, resCredenzialePrincipale update res1
            if(list != null && list.Any())
                identityResult = list.FirstOrDefault(c => c.tipoCredenziale.codiceEnum.Equals(tipoCredenzialeEnum.PASSWORD));

            if (identityResult != null && resIdentity != null)
            {
                identityResult.tipoStatoCredenziale.codiceEnumSpecified = resIdentity.tipiStatiIdentita.codiceEnumSpecified;

                // if exists
                if (identityResult.tipoStatoCredenziale.codiceEnumSpecified)
                {
                    // update status with real identity
                    switch (resIdentity.tipiStatiIdentita.codiceEnum)
                    {
                        default:
                            identityResult.tipoStatoCredenziale.codiceEnum = tipoStatoCredenzialeEnum.UNDEFINED;
                            break;
                        case tipoStatoIdentitaEnum.ATTIVA:
                        case tipoStatoIdentitaEnum.ALLOCATA:
                        case tipoStatoIdentitaEnum.RICHIESTA:
                        case tipoStatoIdentitaEnum.RIFIUTATA:
                            identityResult.tipoStatoCredenziale.codiceEnum = tipoStatoCredenzialeEnum.ATTIVA;
                            break;
                        case tipoStatoIdentitaEnum.REVOCATA:                        
                            identityResult.tipoStatoCredenziale.codiceEnum = tipoStatoCredenzialeEnum.REVOCATA;
                            break;
                        case tipoStatoIdentitaEnum.SOSPESA:
                            identityResult.tipoStatoCredenziale.codiceEnum = tipoStatoCredenzialeEnum.SOSPESA;
                            break;
                    }
                }

                identityResult.tipoStatoCredenziale.id = resIdentity.tipiStatiIdentita.id;
                identityResult.tipoStatoCredenziale.codice = resIdentity.tipiStatiIdentita.codice;
                identityResult.tipoStatoCredenziale.descrizione = resIdentity.tipiStatiIdentita.descrizione;
                
                // update data expire with real identity
                identityResult.tsScadenzaCredenziale = resIdentity.tsScadenzaContrattuale;

            }

            return identityResult;
        }
    }
}
