using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ExternalServices.Exentrica;
using Aruba.Business.DTO.ExternalServices.Request.Exentrica;
using Aruba.Business.DTO.ExternalServices.Response.Excentrica;
using Aruba.Business.Entities.Mapping.Esecurity.Spid.Interface;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.ExentricaAdminService;
using Aruba.ServiceReferences.ExentricaSignUpService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Aruba.Interfaces.Esecurity
{
    public class ExentricaSpidProvider : ISpidProvisioningProvider
    {
        private readonly IProviderMapper _providerMapper;
        private readonly IBusinessMapper _businessMapper;
        private readonly string domain;
        private readonly string idpCode;
        private readonly string confirmAction;
        private readonly string confirmCode;
        private readonly string notFoundCode;
        private readonly string alreadyRevokedCode;
        private readonly AIdPAdminService adminClient;
        private readonly AIdPSignUpService signUpClient;
        private readonly ServiceReferences.ExentricaAdminService.spidAuthSysSecret adminAuthSecret;
        private readonly ServiceReferences.ExentricaSignUpService.spidAuthSysSecret signUpAuthSecret;
        private readonly ServiceReferences.ExentricaSignUpService.spidAuthSysUser signUpSysUser;
        private readonly Regex apostropheReplacementRegex;
        private readonly IDictionary<string, string> accentedVowelsMap;

        private bool disposed;
        private bool executeAllSteps = false;
        private tipiStepPratiche[] steps;

        public ExentricaSpidProvider(IProviderMapper providerMapper, IBusinessMapper businessMapper, string domain, string username, string password)
        {
            this.disposed = false;
            this.domain = domain;
            this.idpCode = "AIDP";
            this.confirmAction = "OK";
            this.confirmCode = "0000";
            this.notFoundCode = "0251";
            this.alreadyRevokedCode = "0315";
            this.apostropheReplacementRegex = new Regex("([aeiouAEIOU])'", RegexOptions.Compiled);
            this.accentedVowelsMap = new Dictionary<string, string>
            {
                { "a", "à" },
                { "e", "è" },
                { "i", "ì" },
                { "o", "ò" },
                { "u", "ù" },
            };

            var serviceManager = new ServiceManager();
            adminClient = serviceManager.GetExentricaAdminService();
            signUpClient = serviceManager.GetExentricaSignUpService();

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

            _businessMapper = businessMapper;
            _providerMapper = providerMapper;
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

        #region public Methods

        public spidResultIdentityUsersList GetSpidServiceByFiscalCode(string cf, tipoIdentitaEnum tipoIdentity, tipoStatoIdentitaEnum[] states)
        {
            var reqObj = new spidRequestListIdentitiesFull()
            {
                codiceFiscale = cf,
                listaTipiStatoIdentita = states,
                pageIndex = 0,
                pageIndexSpecified = true,
                pageSize = 10,
                pageSizeSpecified = true,
                tipoIdentita = tipoIdentity,
                tipoIdentitaSpecified = true

            };
            var result = signUpClient.listIdentitiesFull(signUpAuthSecret, reqObj);
            return result;
        }

        public spidResultIdentityLevelsAndCredentials GetCredentialLevel(string idSpid)
        {
            return signUpClient.getIdentitySpidLevels(signUpAuthSecret, new spidRequestIdentity()
            {
                idSpid = idSpid
            });
        }

        /// <summary>
        /// Ottiene la lista delle credenziali associate ad uno spid
        /// </summary>
        /// <param name="idSpid">AIDP string</param>
        /// <returns></returns>
        public spidResultIdentityLevelsAndCredentials GetIdentityCredentialsRaw(string idSpid)
        {
            return signUpClient.getIdentityCredentials(signUpAuthSecret, new spidRequestIdentitySpidLevel()
            {
                idSpid = idSpid
            });
        }

        /// <summary>
        /// Ottiene la lista delle credenziali associate ad uno spid per il tipo livello richiesto
        /// </summary>
        /// <param name="idSpid">AIDP string</param>
        /// <param name="tipoLivelloSpid">Tipo Livello (L1,L2,L3)</param>
        /// <returns></returns>
        public spidResultIdentityLevelsAndCredentials GetIdentityCredentialsRaw(string idSpid, tipoLivelloSpidEnum tipoLivelloSpid)
        {
            var response = signUpClient.getIdentityCredentials(signUpAuthSecret, new spidRequestIdentitySpidLevel()
            {
                idSpid = idSpid,
                tipoLivelloSpid = tipoLivelloSpid
            });

            if(response == null)
                throw new InvalidOperationException(string.Format("SignUpClient.GetIdentityCredentialsRaw returned null. Aidp: {0}", idSpid));

            if (IsSuccess(response.status) && ConfirmCode(response.code))
                return response;

            // spid not found
            if (response.code.Equals(this.notFoundCode))
                return null;

            throw new InvalidOperationException(
            string.Format("SignUpClient.GetIdentityCredentialsRaw returned an error. Aidp: {0}, Status: {1}, code: {2}, message: {3}",
                idSpid,
                response.status,
                response.code,
                response.message
                )
            );
        }

        public Spid GetEntireSpidService(string aidp, SpidDevisuType identificationType)
        {
            var identityStatus = GetIdentityStatus(aidp);
            if (identityStatus == null)
                return null;

            SpidIdentityDetails identity = GetIdentity(aidp);
            List<SpidCredentialBase> l1Cred = GetSPID1Credentials(aidp);
            List<SpidOTPDetails> l2Cred = GetSPID2Credentials(aidp);
            List<SpidL3Details> l3Cred = GetSPID3Credentials(aidp);
            var renewabilityData = GetIdentityRenewabilityInfo(aidp);

            SpidDvoDetails identification = null;
            // if identificationType Equals DEVISU_ONLINE and is not RIFIUTATA
            if (identificationType.Equals(SpidDevisuType.DEVISU_ONLINE)
                && identity != null
                && identity.Status.Equals(AidpIdentityStates.RICHIESTA))
                identification = GetDevisuDetails(aidp, identificationType);

            return new Spid(_businessMapper.ToExentricaDevisuType(identificationType), identity, l1Cred, l2Cred, l3Cred, identification, renewabilityData);
        }

        public AddIdentityCredentialResponse AddIdentityCredential(AddIdentityCredentialRequest request)
        {
            CheckDisposed();

            var addCredentialRequest = new spidRequestAddIdentityCredential
            {
                tipoCredenziale = _providerMapper.ToExentricaCredentialType(request.TipoCredenziale),
                durataCredenziale = request.DurataCredenziale, /* Exentrica expects months */
                idSpid = request.SpidId,
                tipoToken = _providerMapper.ToExentricaTokenType(request.TipoToken),
                tipoTokenSpecified = _providerMapper.ToExentricaTokenType(request.TipoToken) != tipoTokenEnum.UNDEFINED,
                scadenzaSupporto = request.ScadenzaSupporto.GetValueOrDefault(),
                scadenzaSupportoSpecified = request.ScadenzaSupporto.HasValue
            };

            if (request.ExpirationDate.HasValue)
            {
                addCredentialRequest.dataScadenzaCredenziale = request.ExpirationDate.Value;
                addCredentialRequest.dataScadenzaCredenzialeSpecified = true;
            }

            var addCredentialResponse = signUpClient.addIdentityCredential(signUpSysUser, addCredentialRequest);

            return new AddIdentityCredentialResponse(
                IsSuccess(addCredentialResponse.status),
                addCredentialResponse.code,
                addCredentialResponse.message,
                addCredentialResponse.idCredenziale
            );
        }

        public AllocateAidpDeVisuResponse AllocateAidpDeVisu(AllocateAidpDeVisuRequest request)
        {
            CheckDisposed();

            var aidpDeVisuType = _providerMapper.ToExentricaRecognitionType(request.DeVisuType);
            var devisuRequest = new spidRequestIdentityDevisuType
            {
                idSpid = request.IdentityId,
                tipoDevisu = aidpDeVisuType
            };

            if (aidpDeVisuType == ServiceReferences.ExentricaSignUpService.tipoDevisuEnum.DI_PERSONA)
            {
                devisuRequest.tipoDelegatoDevisu = ServiceReferences.ExentricaSignUpService.tipoDelegatoDevisuEnum.CGN;
                devisuRequest.tipoDelegatoDevisuSpecified = true;
            }
            else if (aidpDeVisuType == ServiceReferences.ExentricaSignUpService.tipoDevisuEnum.ON_LINE)
            {
                devisuRequest.tipoDelegatoDevisu = ServiceReferences.ExentricaSignUpService.tipoDelegatoDevisuEnum.TOC;
                devisuRequest.tipoDelegatoDevisuSpecified = true;
            }

            var addDeVisuResponse = signUpClient.addIdentityDevisuType(signUpSysUser, devisuRequest);
            var success = IsSuccess(addDeVisuResponse.status) || addDeVisuResponse.code == "0387"; //0387 = already active

            return new AllocateAidpDeVisuResponse(
                success,
                success ? null : addDeVisuResponse.code,
                success ? null : addDeVisuResponse.message,
                request.IdentityId
            );
        }

        public DeleteSpidServiceResponse DeleteIdentity(string IdSpid)
        {
            CheckDisposed();

            var deleteIdentityFullResponse = signUpClient.deleteIdentityFull(signUpSysUser,
                new spidRequestIdentityDelete() { idSpid = IdSpid });

            var success = IsSuccess(deleteIdentityFullResponse.status)
                            || deleteIdentityFullResponse.code == this.notFoundCode; //0251 = id not found

            return new DeleteSpidServiceResponse(
                success,
                success ? null : deleteIdentityFullResponse.code,
                success ? null : deleteIdentityFullResponse.message
            );
        }

        /// <summary>
        /// Used to request modify status of credentialId in SPID BE
        /// SWMP-7105 - DON'T use to revoke
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public SetIdentityCredentialStatusResponse SetIdentityCredentialStatus(SetIdentityCredentialStatusRequest request)
        {
            CheckDisposed();

            var setIdentityCredentialStatusResponse = signUpClient.setIdentityCredentialStatus(signUpSysUser,
                new spidRequestIdentityCredentialStatus()
                {
                    idSpid = request.AIDP,
                    idCredenziale = request.CredenzialeID,
                    tipoStatoCredenziale = _providerMapper.ToExcentricaCredentialState(request.StatoCredenziale),
                    tipoCausaStatoCredenziale = _providerMapper.ToExcentricaCauseCredentialState(request.CausaStatoCredenziale)
                });

            var success = IsSuccess(setIdentityCredentialStatusResponse.status)
                            || setIdentityCredentialStatusResponse.code == this.notFoundCode; //0251 = id not found

            return new SetIdentityCredentialStatusResponse
            (
                success,
                success ? null : setIdentityCredentialStatusResponse.code,
                success ? null : setIdentityCredentialStatusResponse.message
            );
        }

        public AllocateAidpIdentityResponse AllocateAidpIdentity(AllocateAidpIdentityRequest request)
        {
            CheckDisposed();

            string streetNumber;
            string streetName;
            var customer = request.Customer;
            if (customer.Type.Equals(AidpCustomerType.Unknown))
                throw new InvalidOperationException("Customer {0} has no Customer Type.".FormatEx(customer.Id));

            var IsIndividualProduct = customer.Type.Equals(AidpCustomerType.Individual);
            var IsProfessionalProduct = customer.Type.Equals(AidpCustomerType.Professional);
            var IsUnderageProduct = customer.Type.Equals(AidpCustomerType.Underage);

            var identityTypeEx = _providerMapper.ToExentricaIdentityType(customer.Type);
            var devisuTypeEx = _providerMapper.ToExentricaRecognitionType(request.DeVisuType);

            if (devisuTypeEx.Equals(ServiceReferences.ExentricaSignUpService.tipoDevisuEnum.CON_IDENTITA_SPID))
            {
                switch (request.LevelRecognitionSpid)
                {
                    case 1:
                        devisuTypeEx = ServiceReferences.ExentricaSignUpService.tipoDevisuEnum.CON_IDENTITA_LIVELLO_SPID1;
                        break;
                    case 2:
                        devisuTypeEx = ServiceReferences.ExentricaSignUpService.tipoDevisuEnum.CON_IDENTITA_LIVELLO_SPID2;
                        break;
                    case 3:
                        devisuTypeEx = ServiceReferences.ExentricaSignUpService.tipoDevisuEnum.CON_IDENTITA_LIVELLO_SPID3;
                        break;
                    default:
                        throw new InvalidOperationException("LevelRecognitionSpid unknow");
                }
            }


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

            if (devisuTypeEx == ServiceReferences.ExentricaSignUpService.tipoDevisuEnum.DI_PERSONA)
            {
                allocReq.tipoDelegatoDevisu = ServiceReferences.ExentricaSignUpService.tipoDelegatoDevisuEnum.CGN;
                allocReq.tipoDelegatoDevisuSpecified = true;
            }
            else if (devisuTypeEx == ServiceReferences.ExentricaSignUpService.tipoDevisuEnum.ON_LINE)
            {
                allocReq.tipoDelegatoDevisu = ServiceReferences.ExentricaSignUpService.tipoDelegatoDevisuEnum.TOC;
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

            // dati subaccount
            if (IsUnderageProduct)
            {
                // controllo dati
                // controllo dati
                if (request.SubAccountData == null || string.IsNullOrEmpty(request.SubAccountData.Name) || string.IsNullOrEmpty(request.SubAccountData.ParentAidp))
                {
                    errMsg = $"Missing subaccount data (name and parentSpidId) for spid underage.";
                    throw new InvalidOperationException(errMsg);
                }

                allocReq.idSpidParent = request.SubAccountData.ParentAidp;
            }

            //SWVS-398
            if (!String.IsNullOrEmpty(getStepsSpidIdentityId))
            {
                allocIdentityResponse = new spidResultIdentity
                {
                    code = this.confirmCode,
                    message = string.Empty,
                    status = this.confirmAction,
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
                    StatusToRecognize(allocIdentityResponse.status),
                    GetMessage(allocIdentityResponse.message)
                    );

                if (!success)
                {
                    if (allocIdentityResponse.code == "1052" || allocIdentityResponse.code == "0384")
                    {
                        success = TryRecoverIdentityId(allocReq.dominio, request.ExternalId, out spidId);

                        if (!success)
                        {
                            return new AllocateAidpIdentityResponse(
                                success: false,
                                errorMessage: errMsg,
                                errorCode: CodeToRecognize(allocIdentityResponse.code),
                                identityId: null,
                                encryptedIdentityId: null,
                                stateIdentity: null);
                        }
                    }
                    else
                    {
                        return new AllocateAidpIdentityResponse(
                            success: false,
                            errorMessage: errMsg,
                            errorCode: CodeToRecognize(allocIdentityResponse.code),
                            identityId: null,
                            encryptedIdentityId: null,
                            stateIdentity: null);
                    }

                }
                spidResultCipher cryptResponse = EncriptIdentityId(spidId);
                encryptedSpidId = cryptResponse.output;
            }

            // set and lock customer data:

            if (IsStepToDo(tipoStepPraticaEnum.DATI_ANAGRAFICI_ALLOCATI))
            {

                //NOTA per minori non serve, non abbiamo i dati
                if (IsIndividualProduct || IsProfessionalProduct)
                {
                    if (!Utils.FiscalValidator.IsFormalFiscalCodeValid(customer.FiscalCode, customer.Country, true))
                    {
                        errMsg = $"FiscaleCode empty or not valid.";
                        throw new InvalidOperationException(errMsg);
                    }

                    var updateIdAnagraphicalDataResponse = signUpClient.updateIdentityAnagraphicalData(
                    signUpSysUser,
                    new spidRequestUpdateIdentityAnagraphicalData
                    {
                        idSpid = spidId,
                        codiceFiscale = customer.FiscalCode,
                        dataNascitaSpecified = false,
                        sessoSpecified = false,
                        locked = true
                    });

                    // Non sollevare eccezione per i codici 0593 e 0592 (err code per registrazione già avvenuta in precedenza->continuare).
                    if (!IsSuccess(updateIdAnagraphicalDataResponse.status)
                            && updateIdAnagraphicalDataResponse.code != "0233"
                            && updateIdAnagraphicalDataResponse.code != "0592"
                            && updateIdAnagraphicalDataResponse.code != "0593")
                    {
                        errMsg = $"Unable to update FiscaleCode for SPID :{spidId} - {ToSpidResultString(updateIdAnagraphicalDataResponse)}.";
                        throw new InvalidOperationException(errMsg);
                    }
                }
                if (IsUnderageProduct) // solo spid minori
                {
                    var updateIdAnagraphicalDataResponse = signUpClient.updateIdentityAnagraphicalData(
                          signUpSysUser,
                          new spidRequestUpdateIdentityAnagraphicalData
                          {
                              idSpid = spidId,
                              nome = request.SubAccountData.Name,
                              dataNascitaSpecified = false,
                              sessoSpecified = false,
                              locked = false

                          });
                }

            }

            // Nota per underage non mando i dati di residenza e domicilio
            if ((IsIndividualProduct || IsProfessionalProduct) && IsStepToDo(tipoStepPraticaEnum.DATI_RESIDENZA_E_DOMICILIO_ALLOCATI))
            {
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

                // non sono campi locked quindi non diamo errore in nel caso in sui non siano validi
                if (!IsSuccess(updateIdentityResidentialDataResp.status))
                    errMsg = $"Unable to update SPID Identity Residential Data. {ToSpidResultString(updateIdentityResidentialDataResp)}";

            }
            else if (!(IsIndividualProduct || IsProfessionalProduct || IsUnderageProduct) && IsStepToDo(tipoStepPraticaEnum.DATI_AZIENDA_ALLOCATI))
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

                if (!IsSuccess(updateIdentityCompanyLockedDataResp.status))
                {
                    errMsg = $"Unable to update SPID Identity Company Data (locked fields). {ToSpidResultString(updateIdentityCompanyLockedDataResp)}";
                    throw new InvalidOperationException(updateIdentityCompanyLockedDataResp.message, new Exception(errMsg));

                }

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
            }

            // per spid minore non vanno eseguite
            //https://arubasw.atlassian.net/browse/VS-192
            if (!IsUnderageProduct && !string.IsNullOrWhiteSpace(request.Customer.PhoneNumber) && IsStepToDo(tipoStepPraticaEnum.TELEFONO_ALLOCATO))
            {
                try
                {
                    var updateMobilePhoneResult = signUpClient.modifyIdentityPhoneRequest(signUpSysUser,
                        new spidRequestIdentityPhone()
                        {
                            idSpid = spidId,
                            telefono = request.Customer.PhoneNumber
                        });
                }
                catch //(Exception ex)
                {
                }
            }
            if (!IsUnderageProduct && !string.IsNullOrWhiteSpace(request.Customer.Email) && IsStepToDo(tipoStepPraticaEnum.EMAIL_ALLOCATA))
            {
                try
                {
                    var updateEmailResult = signUpClient.modifyIdentityEmailRequest(signUpSysUser,
                        new spidRequestIdentityEmail()
                        {
                            idSpid = spidId,
                            email = request.Customer.Email
                        });

                }
                catch //(Exception ex)
                {
                }

            }

            return new AllocateAidpIdentityResponse(
              success: success,
              errorMessage: errMsg,
              errorCode: CodeToRecognize(allocIdentityResponse.code),
              identityId: spidId,
              encryptedIdentityId: encryptedSpidId,
              stateIdentity: null
            );
        }

        public AddOtpDeviceResponse AddOtpDevice(AddOtpDeviceRequest request)
        {
            CheckDisposed();

            bool success;

            var levelResponse = signUpClient.addIdentitySpidLevel(signUpSysUser,
                new spidRequestIdentitySpidLevel
                {
                    idSpid = request.IdentityId,
                    tipoLivelloSpid = tipoLivelloSpidEnum.SPID2
                });
            //errorcode 0260: spid is already level 2
            success = IsSuccess(levelResponse.status) ||
                        levelResponse.code == "0260";
            if (!success)
            {
                var errorMsg = "unable to add {0} to identity {1}: {2} - {3}".FormatEx(
                                    request.DeviceType,
                                    request.IdentityId,
                                    StatusToRecognize(levelResponse.status),
                                    GetMessage(levelResponse.message)
                                    );

                return new AddOtpDeviceResponse(
                    success: false,
                    errorCode: levelResponse.code,
                    errorMessage: errorMsg,
                    deviceId: null
                    );

            }

            var tokenType = GetTypeTokenFromDeviceType(request.DeviceType);

            var addIdentitRequestModel = BuildSpidRequestAddIdentityCredentialModel(request, tokenType);

            var response = signUpClient.addIdentityCredential(
                    signUpSysUser,
                    addIdentitRequestModel);

            success = !string.IsNullOrWhiteSpace(response.idSpid);
            var errMsg = "unable to add {0} to identity {1}: {2} - {3}".FormatEx(
                request.DeviceType,
                request.IdentityId,
                StatusToRecognize(response.status),
                GetMessage(response.message)
                );

            return new AddOtpDeviceResponse(
                success: success,
                errorMessage: errMsg,
                errorCode: CodeToRecognize(response.code),
                deviceId: success ? (int?)response.idCredenziale : null
            );
        }

        private spidRequestAddIdentityCredential BuildSpidRequestAddIdentityCredentialModel(AddOtpDeviceRequest request, tipoTokenEnum tokenType)
        {
            var addIdentitRequestModel = new spidRequestAddIdentityCredential
            {
                durataCredenziale = request.DurationInYears /* Exentrica expects months */,
                idSpid = request.IdentityId,
                tipoCredenziale = _providerMapper.ToExentricaCredentialType(request.DeviceType),
                tipoToken = tokenType,
                tipoTokenSpecified = (tokenType != tipoTokenEnum.UNDEFINED)
            };

            if (request.ExpirationDate.HasValue)
            {
                addIdentitRequestModel.dataScadenzaCredenziale = request.ExpirationDate.Value;
                addIdentitRequestModel.dataScadenzaCredenzialeSpecified = true;
            }

            return addIdentitRequestModel;
        }

        public RenewIdentityCredentialResponse UpdateIdentityCredential(RenewIdentityCredentialRequest toUpdate)
        {
            CheckDisposed();

            try
            {
                spidResultRenewIdentityCredential res = signUpClient.renewIdentityCredential(signUpSysUser, BuildSpidRequestRenewIdentityCredential(toUpdate));

                return new RenewIdentityCredentialResponse(res.code.ToInt(), res.status, res.message);
            }
            catch (Exception ex)
            {
                return new RenewIdentityCredentialResponse(-1, "KO", ex.Message);
            }

        }

        private spidRequestRenewIdentityCredential BuildSpidRequestRenewIdentityCredential(RenewIdentityCredentialRequest request)
        {
            var result = new spidRequestRenewIdentityCredential
            {
                idCredenziale = request.IdCredenziale,
                idSpid = request.IdSpid,
                durataCredenziale = request.DurataCredenziale
            };

            if (request.DataScadenzaCredenziale.HasValue)
            {
                result.durataCredenziale = 0;
                result.dataScadenzaCredenziale = request.DataScadenzaCredenziale.Value;
                result.dataScadenzaCredenzialeSpecified = true;
            }

            if (!string.IsNullOrEmpty(request.Mode))
            {
                result.modeSpecified = true;
                result.mode = "RENEW".Equals(request.Mode, StringComparison.InvariantCultureIgnoreCase) ? renewIdentityCredentialModeEnum.RENEW : renewIdentityCredentialModeEnum.EXTEND;
            }

            return result;
        }

        public bool CheckUniquenessIdentity(string idspid)
        {
            CheckDisposed();

            var res = GetIdentityInvestigations(idspid);

            bool esito = false;

            if (res.listaVerifiche != null && res.listaVerifiche.Any())
            {
                // show https://jira.aruba.it/browse/DEC-20481
                esito = res.listaVerifiche
                        .Any(v =>
                        v.tipoVerifiche != null &&
                        v.tipoVerifiche.codiceEnum.Equals(ServiceReferences.ExentricaSignUpService.tipoVerificaEnum.VERIFICA_UNIVOCITA_ID) &&
                        v.tipoEsitoVerifiche != null &&
                        v.tipoEsitoVerifiche.codiceEnum.Equals(tipoEsitoVerificaEnum.SUCCESS)
                        );
            }

            return esito;

        }

        /// <summary>
        /// Get identification's informations from Exentrica
        /// </summary>
        /// <param name="spidID">Service ID of SPID service on Delivery</param>
        /// <returns>SpidDvoIdentity</returns>
        public SpidDvoDetails GetDevisuDetails(string spidID, SpidDevisuType type)
        {
            CheckDisposed();

            if (!type.Equals(SpidDevisuType.DEVISU_ONLINE))
                return null;

            // check services
            if (signUpClient == null)
                throw new Exception("signUpClient not initialized");

            // check input
            if (string.IsNullOrEmpty(spidID))
                throw new ArgumentNullException("spidID");

            string formatMessage = "[GetDevisuDetails] Error with SpidId : {0} Message : {1} StackTrace : {2}";
            try
            {

                // call service 'loadIdentityDevisu'
                var response = signUpClient.loadIdentityDevisu(signUpAuthSecret,
                    new spidRequestIdentity()
                    {
                        idSpid = spidID
                    });

                // if not OK - nel caso logghiamo che è andata KO
                if (response == null || string.IsNullOrWhiteSpace(response.status))
                    throw new Exception("Error calling 'loadIdentityDevisu' ");

                if (!IsSuccess(response.status))
                    throw new Exception(response.status + " - " + response.message);

                if (response.listaDevisu != null
                    && !response.listaDevisu.Any(s => s.tipoEsitoDevisu != null
                                                   && s.tipoEsitoDevisu.codiceEnum.Equals(tipoEsitoDevisuEnum.SUCCESS)))
                {
                    // Get identification
                    var devisu = response.listaDevisu
                        .Where(o => o.tipoDevisu != null
                                 && o.tipoDevisu.codiceEnum.Equals(ServiceReferences.ExentricaSignUpService.tipoDevisuEnum.ON_LINE))
                        .OrderByDescending(i => i.idDevisu)
                        .FirstOrDefault();

                    if (devisu != null
                        && devisu.tipoDevisu != null
                        && !string.IsNullOrWhiteSpace(devisu.attributo)
                        )
                    {

                        // call 'getIdentityDevisuOnLineLink'
                        var dvoResponse = signUpClient.getIdentityDevisuOnLineLink(signUpSysUser,
                            new spidRequestIdentityDvoCode()
                            {
                                idSpid = spidID,
                                codiceDVO = devisu.attributo
                            });

                        // check if is OK
                        if (dvoResponse == null || string.IsNullOrWhiteSpace(dvoResponse.status))
                            throw new Exception("Dvo session not founded");

                        if (!IsSuccess(dvoResponse.status))
                            throw new Exception(dvoResponse.status + " - " + dvoResponse.message);

                        if (dvoResponse.devisuInfo != null)
                            return new SpidDvoDetails(dvoResponse.devisuInfo.idDevisu, devisu.attributo, dvoResponse.devisuInfo.link);
                    }

                }
            }
            // catch error's type
            catch (ArgumentNullException argEx)
            {
                throw new Exception(string.Format(formatMessage, spidID, "Missing input " + argEx.ParamName, argEx.StackTrace));
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format(formatMessage, spidID, ex.Message, ex.StackTrace));
            }

            return null;
        }

        /// <summary>
        /// the level 1 is not identity, but it's the level 1 "password" credential.
        /// For our purpose, the "password" credential exists together identity,
        /// so we update data from identity into password credential
        /// </summary>
        /// <param name="aidp">string</param>
        /// <returns>utentiCredenziali</returns>
        public SpidIdentityDetails GetIdentity(string aidp)
        {
            // get full identity spid data service
            var resIdentity = LoadIdentityFull(aidp);
            if (resIdentity == null
                || resIdentity.utente == null
                || resIdentity.utente.tsScadenzaContrattuale == null
                || resIdentity.utente.tipiStatiIdentita == null
                || resIdentity.utente.tsScadenzaPassword == null
                )
                throw new NullReferenceException("LoadIdentityFull");

            return new SpidIdentityDetails(
                     resIdentity.idSpid,
                     resIdentity.utente.durataContrattuale,
                     _businessMapper.ToSpidIdentityType(resIdentity.utente.tipoIdentita),
                     _businessMapper.ToSpidIdentityStates(resIdentity.utente.tipiStatiIdentita.codiceEnum),
                     resIdentity.utente.tsScadenzaContrattuale
                    );
        }

        public SpidIdentityRenewabilityData GetIdentityRenewabilityInfo(string aidp)
        {
            if (string.IsNullOrEmpty(aidp))
                throw new ArgumentNullException("aidp");

            try
            {
                var extraInfo = LoadIdentityExtraInfo(aidp);
                if (extraInfo == null)
                {
                    //throw new NullReferenceException("GetIdentityRenewabilityInfo");
                    return null;
                }

                int idTipoRinnovoIdentita = 0;
                string codiceTipoRinnovoIdentita = string.Empty;
                string descrizioneTipoRinnovoIdentita = string.Empty;
                if (extraInfo.extraInfo.tipoRinnovoIdentita != null)
                {
                    idTipoRinnovoIdentita = extraInfo.extraInfo.tipoRinnovoIdentita.id;
                    codiceTipoRinnovoIdentita = extraInfo.extraInfo.tipoRinnovoIdentita.codice;
                    descrizioneTipoRinnovoIdentita = extraInfo.extraInfo.tipoRinnovoIdentita.descrizione;
                }

                return new SpidIdentityRenewabilityData(
                    extraInfo.rinnovabile,
                    idTipoRinnovoIdentita,
                    codiceTipoRinnovoIdentita,
                    descrizioneTipoRinnovoIdentita);
            }
            catch (Exception)
            {
                // log error
                return null;
            }
        }

        private List<utentiCredenziali> GetSPIDCredentials(string aidp, tipoLivelloSpidEnum level)
        {
            CheckDisposed();
            string errorPattern = string.Concat("GetSPIDCredentials : {0} is null for LevelType : ", level.ToString());
            var temp = GetIdentityCredentials(aidp, level);
            if (temp != null && temp.Any())
            {
                foreach (var item in temp)
                {
                    if (item.tipoCredenziale == null)
                        throw new Exception(string.Format(errorPattern, "tipoCredenziale"));
                    if (item.tipoStatoCredenziale == null)
                        throw new Exception(string.Format(errorPattern, "tipoStatoCredenziale"));
                    if (item.tsScadenzaCredenziale == null)
                        throw new Exception(string.Format(errorPattern, "tsScadenzaCredenziale"));
                }
            }
            return temp;
        }

        public List<SpidCredentialBase> GetSPID1Credentials(string aidp)
        {
            CheckDisposed();

            List<SpidCredentialBase> response = new List<SpidCredentialBase>();
            var temp = GetSPIDCredentials(aidp, tipoLivelloSpidEnum.SPID1);
            if (temp != null && temp.Any())
            {
                foreach (var item in temp)
                {
                    response.Add(new SpidCredentialBase(
                        item.idCredenziale,
                        item.tipoCredenziale.descrizione,
                        _businessMapper.ToSpidCredentialStates(item.tipoStatoCredenziale.codiceEnum),
                        _businessMapper.ToSpidCredentialType(item.tipoCredenziale.codiceEnum),
                        item.tsScadenzaCredenziale
                        ));
                }
            }
            return response;
        }

        public List<SpidOTPDetails> GetSPID2Credentials(string aidp)
        {
            CheckDisposed();

            List<SpidOTPDetails> response = new List<SpidOTPDetails>();
            var temp = GetSPIDCredentials(aidp, tipoLivelloSpidEnum.SPID2);

            if (temp != null && temp.Any())
            {
                foreach (var item in temp)
                {
                    string serial =
                        item.dettaglioCredenzialeSpid2 != null && !string.IsNullOrWhiteSpace(item.dettaglioCredenzialeSpid2.seriale)
                        ? item.dettaglioCredenzialeSpid2.seriale
                        : string.Empty;

                    response.Add(new SpidOTPDetails(
                        item.idCredenziale,
                        item.tipoCredenziale.descrizione,
                        _businessMapper.ToSpidCredentialStates(item.tipoStatoCredenziale.codiceEnum),
                        _businessMapper.ToSpidCredentialType(item.tipoCredenziale.codiceEnum),
                        item.tsScadenzaCredenziale,
                        serial
                        ));
                }
            }
            return response;
        }

        public List<SpidL3Details> GetSPID3Credentials(string aidp)
        {
            CheckDisposed();

            List<SpidL3Details> response = new List<SpidL3Details>();
            var temp = GetSPIDCredentials(aidp, tipoLivelloSpidEnum.SPID3);
            if (temp != null && temp.Any())
            {
                foreach (var item in temp)
                {
                    string serialeSmartcard = string.Empty;
                    AidpCertifiedType? certifiedType = null;
                    DateTime? expireCert = null;

                    if (item.dettaglioCredenzialeSpid3 != null)
                    {
                        if (!string.IsNullOrWhiteSpace(item.dettaglioCredenzialeSpid3.serialeSmartcard))
                            serialeSmartcard = item.dettaglioCredenzialeSpid3.serialeSmartcard;

                        if (item.dettaglioCredenzialeSpid3.tipoCertificato != null)
                            certifiedType = _businessMapper.ToSpidCertifiedType(item.dettaglioCredenzialeSpid3.tipoCertificato.codiceEnum);

                        if (item.dettaglioCredenzialeSpid3.tsScadenzaCertificato != null)
                            expireCert = item.dettaglioCredenzialeSpid3.tsScadenzaCertificato;
                    }

                    response.Add(new SpidL3Details(
                       item.idCredenziale,
                       item.tipoCredenziale.descrizione,
                       _businessMapper.ToSpidCredentialStates(item.tipoStatoCredenziale.codiceEnum),
                       _businessMapper.ToSpidCredentialType(item.tipoCredenziale.codiceEnum),
                       item.tsScadenzaCredenziale,
                       serialeSmartcard,
                       certifiedType,
                       expireCert
                        )
                       );
                }
            }
            return response;
        }

        public SpidIdentityStatus GetIdentityStatus(string aidp)
        {
            var response = signUpClient.getIdentityStatus(signUpAuthSecret,
                new spidRequestIdentity
                {
                    idSpid = aidp
                });

            // nel caso di itentità non trovata, si ritorna null
            if (response.code.Equals(this.notFoundCode))
                return null;

            if (IsSuccess(response.status)
                && ConfirmCode(response.code)
                && response.tipoStatoIdentita.codiceEnumSpecified
                && response.tipoCausaStatoIdentita.codiceEnumSpecified
            )
            {
                return new SpidIdentityStatus(
                    _businessMapper.ToSpidIdentityStates(response.tipoStatoIdentita.codiceEnum),
                    _businessMapper.ToSpidIdentityCauseStates(response.tipoCausaStatoIdentita.codiceEnum)
                    );
            }
            else
            {
                throw new InvalidOperationException(
                string.Format("SignUpClient.GetIdentityStatus returned an error. Aidp: {0}, Status: {1}, code: {2}, message: {3}",
                    aidp,
                    response.status,
                    response.code,
                    response.message
                    )
                );
            }

        }

        public bool RemoveIdentityDevisuType(string aidp, int idDevisu)
        {
            var response = signUpClient.removeIdentityDevisuType(
                signUpSysUser,
                new spidRequestRemoveIdentityDevisuType()
                {
                    idDevisu = idDevisu,
                    idSpid = aidp
                }
            );

            return IsSuccess(response.status) && ConfirmCode(response.code);

        }

        /// <summary>
        /// Revoca le L'dentita o le credenziali SPID
        /// </summary>
        /// <param name="spidId">Il codice AIDP di spid</param>
        /// <param name="credentialId">L'id spid su SpidBE</param>
        /// <returns></returns>
        public RevokeIdentityCredentialResponse RevokeIdentityCredential(string spidId, int credentialId)
        {
            CheckDisposed();

            var response = signUpClient.revokeIdentityCredential(signUpSysUser, new spidRequestIdentityCredential()
            {
                idSpid = spidId,
                idCredenziale = credentialId
            });


            var success = IsSuccess(response.status) || response.code == this.notFoundCode; //0251 = id not found

            return new RevokeIdentityCredentialResponse(
                success,
                success ? null : response.code,
                success ? null : response.message
            );
        }

        public RevokeIdentityConfirmResponse RevokeIdentityConfirm(RevokeIdentityConfirmRequest request)
        {
            CheckDisposed();

            var response = signUpClient.revokeIdentityConfirm(signUpSysUser, new spidRequestIdentityRevokeFileUpload()
            {
                idSpid = request.IdSpid,
                tipoCausaStatoIdentita = request.TipoCausaStatoIdentita,
                tipoCausaStatoIdentitaSpecified = true,
                fileNameModuloRevoca = request.FileNameModuloRevoca,                
                fileModuloRevoca = request.FileModuloRevoca 
            });

            
            var success = IsSuccess(response.status) || response.code == alreadyRevokedCode;

            return new RevokeIdentityConfirmResponse(
                success, 
                success ? null : response.code, 
                success ? null : response.message
                );
        }

        public List<AllocateAidpIdentityResponse> GetListOfAidps(string cf, AidpCustomerType identityType, IEnumerable<AidpIdentityStates> states)
        {
            CheckDisposed();

            var tipoStatoIdentita = new List<tipoStatoIdentitaEnum>();

            if (states != null)
                foreach (var item in states)
                    tipoStatoIdentita.Add(_providerMapper.ToExcentricaIdentityState(item));

            var request = new spidRequestListIdentitiesFull()
            {
                tipoIdentita = _providerMapper.ToExentricaIdentityType(identityType),
                tipoIdentitaSpecified = true,
                listaTipiStatoIdentita = tipoStatoIdentita.ToArray(),
                pageIndex = 0,
                pageIndexSpecified = true,
                pageSize = 10,
                pageSizeSpecified = true
            };
            if (identityType == AidpCustomerType.LegalEntity)
            {
                request.codiceFiscaleAzienda = cf;
            }
            else
            {
                request.codiceFiscale = cf;
            }

            var response = signUpClient.listIdentitiesFull(signUpAuthSecret, request);

            if (!IsSuccess(response.status) || !ConfirmCode(response.code))
                throw new InvalidOperationException($"GetListOfAidps : Unable to retrieve list of Identities for FiscalCode {cf} and AidpCustomerType {identityType}. {ToSpidResultString(response)}");

            var result = new List<AllocateAidpIdentityResponse>();
            AidpIdentityStates? st;
            foreach (var user in response.listaUtenti)
            {
                st = null;
                if (user.tipiStatiIdentita != null)
                    st = _businessMapper.ToSpidIdentityStates(user.tipiStatiIdentita.codiceEnum);

                result.Add(new AllocateAidpIdentityResponse(
                    success: true,
                    errorMessage: null,
                    errorCode: null,
                    identityId: user.idSpid,
                    encryptedIdentityId: null,
                    stateIdentity: st
                    ));
            }
            return result;
        }

        #endregion public Methods

        #region private Methods

        private void CheckDisposed()
        {
            if (this.disposed)
                throw new ObjectDisposedException("ExentricaSpidProvider");
        }

        private bool IsStepToDo(tipoStepPraticaEnum step)
        {
            if (executeAllSteps)
                return true;

            return steps.Any(x => x.codiceEnum.Equals(step));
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

        private spidResultIdentityDossiersStepsTypes GetIdentityPendingAllocateSteps(string domain, string externalId, out string spidId)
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

        private string ToSpidResultString(ServiceReferences.ExentricaSignUpService.spidResult result)
        {
            if (result != null)
                return string.Format("Status: {0}; Code: {1}; Msg: {2}", result.status, result.code, result.message);
            return null;
        }

        private string ToSpidResultString(ServiceReferences.ExentricaAdminService.spidResult result)
        {
            if (result != null)
                return string.Format("Status: {0}; Code: {1}; Msg: {2}", result.status, result.code, result.message);
            return null;
        }

        private tipoTokenEnum GetTypeTokenFromDeviceType(AidpDeviceType credType)
        {
            switch (credType)
            {
                case AidpDeviceType.OtpDisplay:
                    return tipoTokenEnum.C200;

                case AidpDeviceType.OtpUsb:
                    return tipoTokenEnum.YUBICO8;

                case AidpDeviceType.OtpDisplayCard:
                    return tipoTokenEnum.C400;

                default:
                    return tipoTokenEnum.UNDEFINED;
            }
        }

        #region Call Provider

        private void CopyResidentialDataToDomicileFields(spidRequestUpdateIdentityResidentialData updateIdResidentialDataReq)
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

        private bool GetStreetNumber(string fullAddress, out string streetNumber, out string streetName)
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
            catch { }

            streetName = fullAddress;
            return false;
        }

        private int? GetExentricaCountryId(string country)
        {
            var response = signUpClient.listElencoNazioni(signUpAuthSecret,
                new spidRequestListaNazioni
                {
                    denominazioneNazione = country,
                });

            if (!ConfirmCode(response.code))
            {
                throw new InvalidOperationException(string.Format("Unable to obtain a Country Id from string \"{0}\". {1}",
                    country,
                    ToSpidResultString(response)));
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

            return GetExentricaMunicipalityIdFromNameCore(TurnVowelAndApostropheToAccentedVowel(municipality));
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

        private spidResultCipher EncriptIdentityId(string spidId)
        {
            var cryptResponse = adminClient.crypt(
                adminAuthSecret,
                new spidRequestCipher { input = spidId });

            if (!IsSuccess(cryptResponse.status))
                throw new InvalidOperationException($"Unable to encrypt SPID Identity ID. {ToSpidResultString(cryptResponse)}");

            return cryptResponse;
        }

        private spidResultIdentityUser LoadIdentityFull(string idSpid)
        {
            spidResultIdentityUser response = signUpClient.loadIdentityFullExt(signUpAuthSecret, new spidRequestLoadIdentityFullExt()
            {
                idSpid = idSpid,
                includiFileRevocaSpecified = true, // indica di leggere il campo corrispettivo
                includiFileCodiceFiscaleSpecified = true, // indica di leggere il campo corrispettivo
                includiFileModuloSpecified = true, // indica di leggere il campo corrispettivo
                includiFileDocumentoSpecified = true, // indica di leggere il campo corrispettivo
                includiFileProcuraSpecified = true, // indica di leggere il campo corrispettivo
                includiFileDocumento = ServiceReferences.ExentricaSignUpService.trueFalseEnum.FALSE,
                includiFileCodiceFiscale = ServiceReferences.ExentricaSignUpService.trueFalseEnum.FALSE,
                includiFileModulo = ServiceReferences.ExentricaSignUpService.trueFalseEnum.FALSE,
                includiFileProcura = ServiceReferences.ExentricaSignUpService.trueFalseEnum.FALSE,
                includiFileRevoca = ServiceReferences.ExentricaSignUpService.trueFalseEnum.FALSE,
            });

            if (response == null || !IsSuccess(response.status))
                throw new InvalidOperationException(string.Format("loadIdentityFullExt : unable to retrieve data for SPID Services {0} - Error : {1}", idSpid, response == null ? string.Empty : ToSpidResultString(response)));

            return response;

        }

        private spidResultLoadIdentityExtraInfo LoadIdentityExtraInfo(string aidp)
        {
            var response = signUpClient.loadIdentityExtraInfo(signUpSysUser, new spidRequestLoadIdentityExtraInfo()
            {
                idSpid = aidp
            });

            if (response == null)
            {
                throw new InvalidOperationException(
                    string.Format("loadIdentityFullExt : unable to retrieve data for SPID Services {0} - Error : {1}",
                    aidp,
                    response == null
                        ? string.Empty
                        : string.Format("Status: {0}; Code: {1}; Msg: {2}", response.status, response.code, response.message)));
            }

            return response;
        }

        /// <summary>
        /// Return a List Credentials based on IdentityId and Spid Level. If not find any, return empty list.
        /// </summary>
        /// <param name="idSpid">IdentityId</param>
        /// <param name="tipoLivello">tipoLivello</param>
        private List<utentiCredenziali> GetIdentityCredentials(string idSpid, tipoLivelloSpidEnum tipoLivello)
        {
            List<utentiCredenziali> result = new List<utentiCredenziali>();

            var response = signUpClient.getIdentityCredentials(signUpAuthSecret,
                new spidRequestIdentitySpidLevel
                {
                    idSpid = idSpid,
                    tipoLivelloSpid = tipoLivello
                });

            if (IsSuccess(response.status))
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
                throw new InvalidOperationException($"Unable to retrieve credential for SPID services {idSpid}. {ToSpidResultString(response)}");
            }

            return result;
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
            return IsSuccess(response.status);
        }

        private spidResultIdentityInvestigationsList GetIdentityInvestigations(string spidId)
        {
            var response = signUpClient.getIdentityInvestigations(signUpAuthSecret,
                new spidRequestIdentity
                {
                    idSpid = spidId
                });

            if (response == null || !IsSuccess(response.status))
                throw new InvalidOperationException(string.Format("GetIdentityInvestigations : unable to retrieve data for SPID Services {0} - Error : {1}", spidId, response == null ? string.Empty : ToSpidResultString(response)));

            return response;
        }

        #endregion Call Provider 

        #endregion private Methods

        #region Tools

        public string TurnVowelAndApostropheToAccentedVowel(string municipality)
        {
            Func<string, bool> isUpperCase = input =>
            {
                for (int i = 0; i < input.Length; i++)
                {
                    if (char.IsLetter(input[i]) && !char.IsUpper(input[i]))
                        return false;
                }
                return true;
            };

            if (string.IsNullOrEmpty(municipality)) return "";
            municipality = municipality.Trim();
            var fixedMunicipality = apostropheReplacementRegex.Replace(municipality,
                delegate (Match match)
                {
                    var foundToReplace = (match.Value ?? "").Replace("'", "");
                    var isUpper = isUpperCase(municipality);

                    var key = foundToReplace.ToLowerInvariant();
                    string vowel;
                    if (!accentedVowelsMap.TryGetValue(key, out vowel))
                    {
                        return vowel;
                    }

                    return isUpper ? vowel.ToUpper() : vowel;
                });

            return fixedMunicipality;
        }

        protected string StatusToRecognize(string status)
        {
            return IsSuccess(status) ? status : "unknown status";
        }

        protected string CodeToRecognize(string code)
        {
            return ConfirmCode(code) ? code : "unknown error code";
        }

        protected bool IsSuccess(string status)
        {
            return !string.IsNullOrWhiteSpace(status) && this.confirmAction.Equals(status.ToUpperInvariant(), StringComparison.InvariantCultureIgnoreCase);
        }

        protected bool ConfirmCode(string code)
        {
            return !string.IsNullOrWhiteSpace(code) && this.confirmCode.Equals(code.ToUpperInvariant(), StringComparison.InvariantCultureIgnoreCase);
        }

        protected string GetMessage(string message)
        {
            return string.IsNullOrWhiteSpace(message) ? "no message" : message;
        }

        #endregion Tools

    }
}