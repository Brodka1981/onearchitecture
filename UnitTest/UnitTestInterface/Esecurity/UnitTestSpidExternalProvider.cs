using Aruba;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ExternalServices.Exentrica;
using Aruba.Business.DTO.ExternalServices.Request.Exentrica;
using Aruba.Business.DTO.ExternalServices.Response.Excentrica;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Business.Entities.Mapping.Esecurity.Spid.Interface;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.ExentricaAdminService;
using Aruba.ServiceReferences.ExentricaSignUpService;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace UnitTestInterface.Esecurity
{
    /// <summary>
    /// Summary description for UnitTestInterfacesESecurity
    /// </summary>
    [TestClass]
    public class UnitTestSpidExternalProvider
    {

        [TestMethod]
        public void test_GetExentricaCountryId()
        {
            //new FakeSpidProvider().GetExentricaCountryId("a");
        }

        [TestMethod]
        public void test_GetIdentityStatus()
        {
            bool actionDelete = false;
            if (bool.TryParse(System.Configuration.ConfigurationManager.AppSettings["ActiveActionDeleteSpid"], out actionDelete))
                actionDelete = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["ActiveActionDeleteSpid"]);

            var _spidProvider = new FakeSpidProvider();
            var identityStatus = _spidProvider.GetIdentityStatus("AIDP0110027447");
            var f = identityStatus == null && actionDelete; ;

            Assert.IsTrue(f);
        }

        [TestMethod]
        public void test_AllocateAidpIdentity()
        {
            new FakeSpidProvider().AllocateAidpIdentity(
                new AllocateAidpIdentityRequest(
                    41,
                    12,
                    12,
                    "ciccio",
                    "ciccio",
                    "ciccio",
                    0,
                    AidpRecognitionType.Cie,
                    new AidpCustomerData(
                        Aruba.Business.DTO.Enums.AidpCustomerType.Individual,
                        "aaa",
                        null,// businessName,
                        "IT",
                        "email",
                        "firstName",
                        "LSSFGZ82T22Z152B",
                        1,
                        "lastName",
                        "municipality",
                        "municipalityCode",
                        "province",
                        null, //vatNo,
                        "zipCode",
                        Aruba.Business.ReadModel.Enums.SubjectLegalType.Individual,
                        null
                        )
                ));
        }


        [TestMethod]
        public void test_()
        {
            var t = new FakeSpidProvider();
            t.Dispose();
            t.GetIdentity("s");
        }

        [TestMethod]
        public void test_1()
        {
            using (var t = new FakeSpidProvider())
            {
                t.GetIdentity("s");
            }
            Assert.IsTrue(true);
        }


    }


    public class FakeSpidProvider : ISpidProvisioningProvider
    {
        private bool disposed;
        private IProviderMapper _providerMapper;
        private IBusinessMapper _businessMapper;
        private string domain;
        // private string idpCode;
        private AIdPAdminService adminClient;
        private AIdPSignUpService signUpClient;
        private Aruba.ServiceReferences.ExentricaAdminService.spidAuthSysSecret adminAuthSecret;
        private Aruba.ServiceReferences.ExentricaSignUpService.spidAuthSysSecret signUpAuthSecret;
        private Aruba.ServiceReferences.ExentricaSignUpService.spidAuthSysUser signUpSysUser;

        //private tipiStepPratiche[] steps;
        //private bool executeAllSteps = false;

        private static readonly Regex apostropheReplacementRegex = new Regex("([aeiouAEIOU])'", RegexOptions.Compiled);
        private static readonly IDictionary<string, string> accentedVowelsMap = new Dictionary<string, string>
            {
                { "a", "à" },
                { "e", "è" },
                { "i", "ì" },
                { "o", "ò" },
                { "u", "ù" },
            };

        //~FakeSpidProvider()
        //{
        //    adminClient = null;
        //    signUpClient = null;
        //}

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

                    //signUpClient = null;

                }
                catch { }
            }
            disposed = true;
        }

        public FakeSpidProvider()
        {

            //DEV
            //string domain = "SPA", username = "provisioning_spa_2", password = "prv-password293@dev";

            //TEST
            string domain = "SPA", username = "provisioning_spa_2", password = "prv-password293@tst";

            //this.disposed = false;
            this.domain = domain;
            //this.idpCode = "AIDP";

            var serviceManager = new ServiceManager();
            adminClient = null;// serviceManager.GetExentricaAdminService();
            signUpClient = serviceManager.GetExentricaSignUpService();

            // usata solo per crypt
            adminAuthSecret = new Aruba.ServiceReferences.ExentricaAdminService.spidAuthSysSecret
            {
                sysDomain = domain,
                sysUsername = username,
                sysPassword = password
            };

            signUpSysUser = new Aruba.ServiceReferences.ExentricaSignUpService.spidAuthSysUser
            {
                sysDomain = domain,
                sysUsername = username,
                sysPassword = password
            };

            signUpAuthSecret = new Aruba.ServiceReferences.ExentricaSignUpService.spidAuthSysSecret
            {
                sysDomain = domain,
                sysUsername = username,
                sysPassword = password
            };

            _businessMapper = new BusinessMapper();
            _providerMapper = new ProviderMapper();
        }

        public AddIdentityCredentialResponse AddIdentityCredential(AddIdentityCredentialRequest request)
        {
            throw new System.NotImplementedException();
        }

        public AddOtpDeviceResponse AddOtpDevice(AddOtpDeviceRequest request)
        {
            throw new System.NotImplementedException();
        }

        public AllocateAidpDeVisuResponse AllocateAidpDeVisu(AllocateAidpDeVisuRequest request)
        {
            throw new System.NotImplementedException();
        }

        public AllocateAidpIdentityResponse AllocateAidpIdentity(AllocateAidpIdentityRequest request)
        {
            string streetNumber;
            string streetName;
            var customer = request.Customer;
            if (customer.Type.Equals(AidpCustomerType.Unknown))
            {
                throw new InvalidOperationException("Customer {0} has no Customer Type.".FormatEx(customer.Id));
            }

            var IsIndividualProduct = customer.Type.Equals(AidpCustomerType.Individual);
            var identityTypeEx = _providerMapper.ToExentricaIdentityType(customer.Type);
            var devisuTypeEx = _providerMapper.ToExentricaRecognitionType(request.DeVisuType);

            var allocReq = new spidRequestAllocateIdentity
            {
                //codiceIdp = request.IdpCode ?? this.idpCode,
                dominio = request.Domain ?? this.domain,
                externalId = request.ExternalId,
                tipoDevisu = devisuTypeEx,
                tipoDevisuSpecified = true,
                tipoIdentita = identityTypeEx,
                tipoIdentitaSpecified = true,
                durataContrattuale = request.DurataContrattuale
            };

            if (devisuTypeEx == Aruba.ServiceReferences.ExentricaSignUpService.tipoDevisuEnum.DI_PERSONA)
            {
                allocReq.tipoDelegatoDevisu = Aruba.ServiceReferences.ExentricaSignUpService.tipoDelegatoDevisuEnum.CGN;
                allocReq.tipoDelegatoDevisuSpecified = true;
            }
            else if (devisuTypeEx == Aruba.ServiceReferences.ExentricaSignUpService.tipoDevisuEnum.ON_LINE)
            {
                allocReq.tipoDelegatoDevisu = Aruba.ServiceReferences.ExentricaSignUpService.tipoDelegatoDevisuEnum.TOC;
                allocReq.tipoDelegatoDevisuSpecified = true;
            }

            int? countryId = 0;//GetExentricaCountryId(customer.Country);
            int? municipalityId = 0;// GetExentricaMunicipalityIdFromCode(customer.MunicipalityCode) ?? GetExentricaMunicipalityIdFromName(customer.Municipality);
            int? zipCodeId = 0;// GetExentricaZipCodeId(municipalityId, customer.ZipCode);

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
                spidId = "AIDPCICCIO";
                success = !string.IsNullOrWhiteSpace(spidId);

                //spidResultCipher cryptResponse = EncriptIdentityId(spidId);
                encryptedSpidId = "aaaaa";//cryptResponse.output;
            }

            // aggiorno i dati

            if (IsStepToDo(tipoStepPraticaEnum.DATI_ANAGRAFICI_ALLOCATI))
            {
                if (IsIndividualProduct && Aruba.Utils.FiscalValidator.IsFiscalCodeValid(customer.FiscalCode, customer.FirstName, customer.LastName, "IT"))
                {
                    // updateIdentityAnagraphicalData
                }
                else
                {
                    errMsg = $"FiscaleCode empty or not valid.";
                    //Trace.WriteLine(errMsg);
                    throw new InvalidOperationException(errMsg);
                }

                var fullName = (customer.FirstName ?? "" + customer.LastName ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(fullName))
                {
                    // updateIdentityAnagraphicalData
                }
            }

            if (IsIndividualProduct && IsStepToDo(tipoStepPraticaEnum.DATI_RESIDENZA_E_DOMICILIO_ALLOCATI))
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

                // updateIdentityAnagraphicalData

            }
            else if (!IsIndividualProduct && IsStepToDo(tipoStepPraticaEnum.DATI_AZIENDA_ALLOCATI))
            {

                var updateIdCompanyLockedDataReq = new spidRequestUpdateIdentityCompanyData
                {
                    idSpid = spidId,
                    partitaIva = customer.VatNo,
                    locked = true,
                };

                // update locked fields first
                // updateIdentityCompanyData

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
                // updateIdentityCompanyData
            }

            //https://arubasw.atlassian.net/browse/VS-192
            if (!string.IsNullOrWhiteSpace(request.Customer.PhoneNumber) && IsStepToDo(tipoStepPraticaEnum.TELEFONO_ALLOCATO))
            {
                try
                {
                    // modifyIdentityPhoneRequest
                }
                catch //(Exception ex)
                {
                    //Trace.WriteLine("Unable to update cell number: {0}".FormatEx(ex));
                }
            }
            if (!string.IsNullOrWhiteSpace(request.Customer.Email) && IsStepToDo(tipoStepPraticaEnum.EMAIL_ALLOCATA))
            {
                try
                {
                    // modifyIdentityEmailRequest
                }
                catch //(Exception ex)
                {
                    //Trace.WriteLine("Unable to update email address: {0}".FormatEx(ex));
                }

            }

            return new AllocateAidpIdentityResponse(
              success: success,
              errorMessage: errMsg,
              //errorCode: allocIdentityResponse.code ?? "unknown error code",
              errorCode: "",
              identityId: spidId,
              encryptedIdentityId: encryptedSpidId, 
              stateIdentity : null
            );
        }

        private spidResultCipher EncriptIdentityId(string spidId)
        {
            var cryptResponse = adminClient.crypt(
                adminAuthSecret,
                new spidRequestCipher { input = spidId });

            if (cryptResponse.status != "OK")
            {
                throw new InvalidOperationException($"Unable to encrypt SPID Identity ID. {ToSpidResultString(cryptResponse)}");
            }

            return cryptResponse;
        }

        private string GetSteps(AllocateAidpIdentityRequest request)
        {
            return string.Empty;
        }

        private bool IsStepToDo(tipoStepPraticaEnum step)
        {
            return true;
        }

        private string ToSpidResultString(Aruba.ServiceReferences.ExentricaSignUpService.spidResult result)
        {
            if (result != null)
                return string.Format("Status: {0}; Code: {1}; Msg: {2}", result.status, result.code, result.message);
            return null;
        }

        private string ToSpidResultString(Aruba.ServiceReferences.ExentricaAdminService.spidResult result)
        {
            if (result != null)
                return string.Format("Status: {0}; Code: {1}; Msg: {2}", result.status, result.code, result.message);
            return null;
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

            if (response.code != "0000")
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
                includiSoppressi = Aruba.ServiceReferences.ExentricaSignUpService.trueFalseEnum.FALSE,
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
            var fixedMunicipality = TurnVowelAndApostropheToAccentedVowel(municipality);
            //Trace.WriteLine("Customer Municipality \"{0}\" changed to \"{1}\".".FormatEx(municipality, fixedMunicipality));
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
                    includiSoppressi = Aruba.ServiceReferences.ExentricaSignUpService.trueFalseEnum.FALSE,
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

        public DeleteSpidServiceResponse DeleteIdentity(string IdSpid)
        {
            throw new System.NotImplementedException();
        }

        public SpidDvoDetails GetDevisuDetails(string spidID, SpidDevisuType type)
        {
            throw new System.NotImplementedException();
        }

        public Spid GetEntireSpidService(string aidp, SpidDevisuType type)
        {
            throw new System.NotImplementedException();
        }

        public SpidIdentityDetails GetIdentity(string aidp)
        {
            var t = signUpClient.loadIdentityFullExt(signUpAuthSecret, new spidRequestLoadIdentityFullExt()
            {
                idSpid = aidp
            });

            return null;
        }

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

        public SpidIdentityStatus GetIdentityStatus(string aidp)
        {
            throw new System.NotImplementedException();
        }

        public List<SpidCredentialBase> GetSPID1Credentials(string aidp)
        {
            throw new System.NotImplementedException();
        }

        public List<SpidOTPDetails> GetSPID2Credentials(string aidp)
        {
            throw new System.NotImplementedException();
        }

        public List<SpidL3Details> GetSPID3Credentials(string aidp)
        {
            throw new System.NotImplementedException();
        }

        public bool RemoveIdentityDevisuType(string aidp, int idDevisu)
        {
            throw new System.NotImplementedException();
        }

        public SetIdentityCredentialStatusResponse SetIdentityCredentialStatus(SetIdentityCredentialStatusRequest request)
        {
            throw new System.NotImplementedException();
        }

        public string TurnVowelAndApostropheToAccentedVowel(string municipality)
        {
            throw new System.NotImplementedException();
        }

        public RenewIdentityCredentialResponse UpdateIdentityCredential(RenewIdentityCredentialRequest toUpdate)
        {
            throw new System.NotImplementedException();
        }

        public spidResultIdentityLevelsAndCredentials GetIdentityCredentialsRaw(string idSpid, tipoLivelloSpidEnum tipoLivelloSpid)
        {
            throw new NotImplementedException();
        }

        public spidResultIdentityLevelsAndCredentials GetIdentityCredentialsRaw(string idSpid)
        {
            throw new NotImplementedException();
        }

        public bool CheckUniquenessIdentity(string idspid)
        {
            throw new NotImplementedException();
        }

        public List<AllocateAidpIdentityResponse> GetListOfAidps(string cf, AidpCustomerType identityType, IEnumerable<AidpIdentityStates> states)
        {
            throw new NotImplementedException();
        }

        public RevokeIdentityCredentialResponse RevokeIdentityCredential(string spidId, int credentialId)
        {
            throw new NotImplementedException();
        }

        public RevokeIdentityConfirmResponse RevokeIdentityConfirm(RevokeIdentityConfirmRequest request)
        {
            throw new NotImplementedException();
        }
    }

}
