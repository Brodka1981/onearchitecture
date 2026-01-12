using System;
using Aruba.Business.DTO.Enums;
using Aruba.ServiceReferences.ExentricaSignUpService;
using Aruba.Business.Entities.Mapping.Esecurity.Spid.Interface;

namespace Aruba.Business.Entities.Mapping.Esecurity.Spid
{
    public class BusinessMapper : BaseMapper, IBusinessMapper
    {
        protected override string GetUnknownedMessage(string method, string value)
        {
            return string.Format("Method : {0} - Value : '{1}' unknowned", method, value);
        }


        public ArubaPaymentTypes GetPaymentType(string paymentCode)
        {

            switch (paymentCode)
            {
                case "CCONT": 
                    return ArubaPaymentTypes.BollettinoPostale;
                case "CCRED":
                    return ArubaPaymentTypes.CartaDiCredito;
                case "PAYP":
                    return ArubaPaymentTypes.PayPal;
                case "CCRBCC":
                    return ArubaPaymentTypes.BonificoBancario;
                default: throw new Exception(GetUnknownedMessage("GetPaymentID", paymentCode));
            }
        }

        public SpidStatesForPAT GetIdentityPATState(AidpIdentityStates state)
        {
            switch (state)
            {
                case AidpIdentityStates.ATTIVA: return SpidStatesForPAT.ATTIVA;
                case AidpIdentityStates.REVOCATA: return SpidStatesForPAT.REVOCATA;
                case AidpIdentityStates.RICHIESTA: return SpidStatesForPAT.RICHIESTA;
                case AidpIdentityStates.RIFIUTATA: return SpidStatesForPAT.RIFIUTATA;
                case AidpIdentityStates.SOSPESA: return SpidStatesForPAT.SOSPESA;
                case AidpIdentityStates.ALLOCATA: return SpidStatesForPAT.ALLOCATA;
                default: return SpidStatesForPAT.UNDEFINED;
            }
        }

        public SpidStatesForPAT GetCredentialPATState(AidpCredentialStates state)
        {
            switch (state)
            {
                case AidpCredentialStates.ATTIVA: return SpidStatesForPAT.ATTIVA;
                case AidpCredentialStates.DA_ATTIVARE: return SpidStatesForPAT.DA_ATTIVARE;
                case AidpCredentialStates.REVOCATA: return SpidStatesForPAT.REVOCATA;
                case AidpCredentialStates.SOSPESA: return SpidStatesForPAT.SOSPESA;
                case AidpCredentialStates.SCADUTA: return SpidStatesForPAT.SCADUTA;
                case AidpCredentialStates.DA_CONFERMARE: return SpidStatesForPAT.DA_CONFERMARE;
                case AidpCredentialStates.CANCELLATA: return SpidStatesForPAT.CANCELLATA;
                case AidpCredentialStates.DA_TESTARE_OTP: return SpidStatesForPAT.DA_TESTARE_OTP;
                case AidpCredentialStates.UNDEFINED:
                default:
                    return SpidStatesForPAT.UNDEFINED;
            }
        }

        public SpidOtpType ToSpidOtpType(int id)
        {
            switch (id)
            {
                case 1: return SpidOtpType.SPID_OTP_MOBILE;
                case 2: return SpidOtpType.SPID_OTP_DISPLAY;
                case 3: return SpidOtpType.SPID_OTP_USB;
                case 4: return SpidOtpType.SPID_OTP_DISPLAY_CARD;
                default: throw new Exception(GetUnknownedMessage("ToSpidOtpType", Convert.ToString(id)));
            }

        }

        public SpidL3Type ToSpidL3Type(int id)
        {
            switch (id)
            {
                case 1: return SpidL3Type.SPID_L3_ASSOCIATION;
                default: throw new Exception(GetUnknownedMessage("ToSpidL3Type", Convert.ToString(id)));
            }

        }

        public string GetGdprServiceCode(ReadModel.Enums.SubjectLegalType type)
        {
            switch (type)
            {
                case ReadModel.Enums.SubjectLegalType.Company_Business: return "SPIDLEG";
                default: return "SPIDFIS";
            }
        }

        public DTO.PhoneNumber GetPhoneNumber(string number)
        {
            DTO.PhoneNumber result = new DTO.PhoneNumber();
            if (!string.IsNullOrWhiteSpace(number))
            {
                if (number.StartsWith("+") && (number.Length > 3))
                {
                    result.Prefix = number.Substring(0, 3);
                    result.Number = number.Substring(4);
                }
                else
                {
                    result.Number = number;
                }
            }

            return result;
        }

        public SpidDevisuType GetSpidDevisuType(int id)
        {
            switch (id)
            {
                case 1: return SpidDevisuType.PERSON;
                case 2: return SpidDevisuType.TS_CNS;
                case 3: return SpidDevisuType.SIGNATURE;
                case 4: return SpidDevisuType.DEVISU_ONLINE;
                case 5: return SpidDevisuType.CIE;
                case 6: return SpidDevisuType.RemoteSignature;
                case 7: return SpidDevisuType.SpidPersonal;
                default:
                    throw new Exception(GetUnknownedMessage("GetSpidDevisuType", Convert.ToString(id)));
            }

        }


        public AidpRecognitionType GetIdentificationType(int id)
        {
            switch (id)
            {
                case 0: return AidpRecognitionType.None;
                case 1: return AidpRecognitionType.InPerson;
                case 2: return AidpRecognitionType.Online;
                case 3: return AidpRecognitionType.Signature;
                case 4: return AidpRecognitionType.TsCns;
                case 5: return AidpRecognitionType.Cie;
                case 6: return AidpRecognitionType.RemoteSignature;
                case 7: return AidpRecognitionType.SpidPersonal;
                default:
                    throw new Exception(GetUnknownedMessage("GetIdentificationTye", Convert.ToString(id)));
            }
        }

        public string GetIdentificationLabel(AidpRecognitionType identification)
        {
            switch (identification)
            {
                case AidpRecognitionType.InPerson:
                    return "SPID_IDENTIFICATION_PERSON";
                case AidpRecognitionType.Cie:
                    return "SPID_IDENTIFICATION_CIE";
                case AidpRecognitionType.TsCns:
                    return "SPID_IDENTIFICATION_TS_CNS";
                case AidpRecognitionType.Signature:
                    return "SPID_IDENTIFICATION_SIGNATURE";
                case AidpRecognitionType.Online:
                    return "SPID_IDENTIFICATION_DEVISU_ONLINE";
                case AidpRecognitionType.RemoteSignature:
                    return "SPID_IDENTIFICATION_REMOTE_SIGNATURE";
                case AidpRecognitionType.SpidPersonal:
                    return "SPID_IDENTIFICATION_SPID_PERSONAL";
                default:
                case AidpRecognitionType.None:
                    throw new Exception(GetUnknownedMessage("GetIdentificationLabel", identification.ToString()));
            }
        }

        public AidpRecognitionType GetIdentificationType(string identification)
        {
            switch (identification)
            {
                case "SPID_IDENTIFICATION_PERSON":
                    return AidpRecognitionType.InPerson;
                case "SPID_IDENTIFICATION_CIE":
                    return AidpRecognitionType.Cie;
                case "SPID_IDENTIFICATION_TS_CNS":
                    return AidpRecognitionType.TsCns;
                case "SPID_IDENTIFICATION_SIGNATURE":
                    return AidpRecognitionType.Signature;
                case "SPID_IDENTIFICATION_DEVISU_ONLINE":
                    return AidpRecognitionType.Online;
                case "SPID_IDENTIFICATION_REMOTE_SIGNATURE":
                    return AidpRecognitionType.RemoteSignature;
                case "SPID_IDENTIFICATION_SPID_PERSONAL":
                    return AidpRecognitionType.SpidPersonal;
                default:
                    return AidpRecognitionType.None;
            }
        }

        public ServiceStatus ToServiceState(int state)
        {
            switch (state)
            {
                case 1: return ServiceStatus.Activating;
                case 2: return ServiceStatus.Active;
                case 3: return ServiceStatus.Suspending;
                case 4: return ServiceStatus.Suspended;
                case 5: return ServiceStatus.Deactivating;
                case 6: return ServiceStatus.Deactivated;
                case 7: return ServiceStatus.Created;
                case 8: return ServiceStatus.ToBeActivated;
                case 9: return ServiceStatus.ToBeUpgraded;
                case 10: return ServiceStatus.Deleted;
                case 11: return ServiceStatus.ActivatingError;
                case 12: return ServiceStatus.DeactivatingError;
                case 13: return ServiceStatus.Renewing;
                case 14: return ServiceStatus.RenewingError;
                case 15: return ServiceStatus.Renewed;
                case 16: return ServiceStatus.Importing;
                case 17: return ServiceStatus.NotActive;
                case 18: return ServiceStatus.ActivationSuspension;
                case 19: return ServiceStatus.ActivationStopping;
                case 20: return ServiceStatus.ActivationCanceled;
                case 21: return ServiceStatus.SuspendingError;
                default:
                    throw new Exception(GetUnknownedMessage("ToServiceState", state.ToString()));
            }
        }

        public AidpCertifiedType ToSpidCertifiedType(tipoCertificatoEnum type)
        {
            switch (type)
            {
                case tipoCertificatoEnum.AUTHENTICATION_CERTIFICATE:
                    return AidpCertifiedType.AUTHENTICATION;
                case tipoCertificatoEnum.SIGNATURE_CERTIFICATE:
                    return AidpCertifiedType.SIGNATURE;
                default:
                case tipoCertificatoEnum.UNDEFINED:
                    throw new Exception(GetUnknownedMessage("ToSpidCertifiedType", type.ToString()));
            }
        }

        public SpidCredentialType ToSpidCredentialType(tipoCredenzialeEnum type)
        {
            switch (type)
            {
                case tipoCredenzialeEnum.PASSWORD:
                    return SpidCredentialType.PASSWORD;
                case tipoCredenzialeEnum.OTP_MOBILE:
                    return SpidCredentialType.OTP_MOBILE;
                case tipoCredenzialeEnum.OTP_DISPLAY:
                    return SpidCredentialType.OTP_DISPLAY;
                case tipoCredenzialeEnum.SMART_CARD:
                    return SpidCredentialType.SMART_CARD;
                case tipoCredenzialeEnum.OTP_MOBILE_NEW:
                    return SpidCredentialType.OTP_MOBILE_NEW;
                case tipoCredenzialeEnum.SPID3_GENERIC:
                case tipoCredenzialeEnum.SERVER_HSM: // Firma Remota
                    return SpidCredentialType.SPID3_GENERIC;
                default:
                case tipoCredenzialeEnum.UNDEFINED:
                    throw new Exception(GetUnknownedMessage("ToSpidCredentialType", type.ToString()));
            }
        }

        public AidpPersonType ToSpidIdentityType(tipoIdentitaEnum type)
        {
            switch (type)
            {
                case tipoIdentitaEnum.PERSONA_FISICA:
                    return AidpPersonType.Individual;
                case tipoIdentitaEnum.PERSONA_GIURIDICA:
                    return AidpPersonType.LegalEntity;
                case tipoIdentitaEnum.PERSONA_FISICA_PROFESSIONALE:
                    return AidpPersonType.Professional;
                case tipoIdentitaEnum.PERSONA_FISICA_MINORENNE:
                    return AidpPersonType.Underage;
                case tipoIdentitaEnum.NULL:
                    return AidpPersonType.None;
                default:
                case tipoIdentitaEnum.UNDEFINED:
                    throw new Exception(GetUnknownedMessage("ToSpidIdentityType", type.ToString()));
            }
        }

        public AidpIdentityStates ToSpidIdentityStates(tipoStatoIdentitaEnum type)
        {
            switch (type)
            {
                case tipoStatoIdentitaEnum.ATTIVA:
                    return AidpIdentityStates.ATTIVA;
                case tipoStatoIdentitaEnum.REVOCATA:
                    return AidpIdentityStates.REVOCATA;
                case tipoStatoIdentitaEnum.RICHIESTA:
                    return AidpIdentityStates.RICHIESTA;
                case tipoStatoIdentitaEnum.RIFIUTATA:
                    return AidpIdentityStates.RIFIUTATA;
                case tipoStatoIdentitaEnum.SOSPESA:
                    return AidpIdentityStates.SOSPESA;
                case tipoStatoIdentitaEnum.ALLOCATA:
                    return AidpIdentityStates.ALLOCATA;
                default:
                case tipoStatoIdentitaEnum.UNDEFINED:
                    throw new Exception(GetUnknownedMessage("ToSpidIdentityStates", type.ToString()));
            }
        }


        public ServiceStatus ToArubaDeliveryIdentityStateID(AidpIdentityStates state)
        {
            switch (state)
            {
                case AidpIdentityStates.ATTIVA:
                case AidpIdentityStates.ALLOCATA:
                case AidpIdentityStates.RICHIESTA:
                case AidpIdentityStates.RIFIUTATA:
                    return ServiceStatus.Active;
                case AidpIdentityStates.REVOCATA:
                    return ServiceStatus.Deleted;
                case AidpIdentityStates.SOSPESA:
                    return ServiceStatus.Suspended;
                default:
                    throw new Exception(GetUnknownedMessage("ToArubaDeliveryIdentityStateID", state.ToString()));
            }
        }

        public AidpCredentialStates ToSpidCredentialStates(tipoStatoCredenzialeEnum type)
        {
            switch (type)
            {
                case tipoStatoCredenzialeEnum.DA_ATTIVARE:
                    return AidpCredentialStates.DA_ATTIVARE;
                case tipoStatoCredenzialeEnum.DA_CONFERMARE:
                    return AidpCredentialStates.DA_CONFERMARE;
                case tipoStatoCredenzialeEnum.DA_TESTARE_OTP:
                    return AidpCredentialStates.DA_TESTARE_OTP;
                case tipoStatoCredenzialeEnum.ATTIVA:
                    return AidpCredentialStates.ATTIVA;
                case tipoStatoCredenzialeEnum.SCADUTA:
                    return AidpCredentialStates.SCADUTA;
                case tipoStatoCredenzialeEnum.SOSPESA:
                    return AidpCredentialStates.SOSPESA;
                case tipoStatoCredenzialeEnum.REVOCATA:
                    return AidpCredentialStates.REVOCATA;
                case tipoStatoCredenzialeEnum.CANCELLATA:
                    return AidpCredentialStates.CANCELLATA;
                default:
                case tipoStatoCredenzialeEnum.UNDEFINED:
                    throw new Exception(GetUnknownedMessage("ToSpidCredentialStates", type.ToString()));
            }
        }

        public AidpLevelType ToSpidLevelType(tipoLivelloSpidEnum type)
        {
            switch (type)
            {
                case tipoLivelloSpidEnum.SPID1: return AidpLevelType.SPID1;
                case tipoLivelloSpidEnum.SPID2: return AidpLevelType.SPID2;
                case tipoLivelloSpidEnum.SPID3: return AidpLevelType.SPID3;
                default:
                case tipoLivelloSpidEnum.UNDEFINED:
                    throw new Exception(GetUnknownedMessage("ToSpidLevelType", type.ToString()));
            }
        }

        public SpidCauseCredentialState ToSpidCauseCredentialState(tipoCausaStatoCredenzialeEnum type)
        {
            switch (type)
            {
                case tipoCausaStatoCredenzialeEnum.UNDEFINED:
                    return SpidCauseCredentialState.UNDEFINED;
                case tipoCausaStatoCredenzialeEnum.NULL:
                    return SpidCauseCredentialState.NULL;
                case tipoCausaStatoCredenzialeEnum.REVOCATA_ALTRI_MOTIVI:
                    return SpidCauseCredentialState.REVOCATA_ALTRI_MOTIVI;
                case tipoCausaStatoCredenzialeEnum.REVOCATA_FURTO_SMARRIMENTO:
                    return SpidCauseCredentialState.REVOCATA_FURTO_SMARRIMENTO;
                case tipoCausaStatoCredenzialeEnum.REVOCATA_SOSTITUZIONE:
                    return SpidCauseCredentialState.REVOCATA_SOSTITUZIONE;
                case tipoCausaStatoCredenzialeEnum.SOSPESA_FURTO_SMARRIMENTO:
                    return SpidCauseCredentialState.SOSPESA_FURTO_SMARRIMENTO;
                case tipoCausaStatoCredenzialeEnum.SOSPESA_BLOCCO_STRONGAUTH:
                    return SpidCauseCredentialState.SOSPESA_BLOCCO_STRONGAUTH;
                case tipoCausaStatoCredenzialeEnum.SOSPESA_TEMPO_INDETERMINATO:
                    return SpidCauseCredentialState.SOSPESA_TEMPO_INDETERMINATO;
                case tipoCausaStatoCredenzialeEnum.SCADUTA_RECOVERY:
                    return SpidCauseCredentialState.SCADUTA_RECOVERY;
                case tipoCausaStatoCredenzialeEnum.IDENTITA_SOSPESA:
                    return SpidCauseCredentialState.IDENTITA_SOSPESA;
                case tipoCausaStatoCredenzialeEnum.IDENTITA_REVOCATA:
                    return SpidCauseCredentialState.IDENTITA_REVOCATA;
                case tipoCausaStatoCredenzialeEnum.IDENTITA_DA_ATTIVARE:
                    return SpidCauseCredentialState.IDENTITA_DA_ATTIVARE;
                default:
                    throw new Exception(GetUnknownedMessage("ToSpidCauseCredentialState", type.ToString()));
            }
        }

        public AidpRecognitionType ToExentricaDevisuType(SpidDevisuType start)
        {
            switch (start)
            {
                case SpidDevisuType.DEVISU_ONLINE: return AidpRecognitionType.Online;
                case SpidDevisuType.PERSON: return AidpRecognitionType.InPerson;
                case SpidDevisuType.CIE: return AidpRecognitionType.Cie;
                case SpidDevisuType.TS_CNS: return AidpRecognitionType.TsCns;
                case SpidDevisuType.SIGNATURE: return AidpRecognitionType.Signature;
                case SpidDevisuType.RemoteSignature: return AidpRecognitionType.RemoteSignature;
                case SpidDevisuType.SpidPersonal: return AidpRecognitionType.SpidPersonal;
                default:
                    throw new Exception(GetUnknownedMessage("ToExentricaDevisuType", start.ToString()));
            }
        }

        public SpidIdentityCausesState ToSpidIdentityCauseStates(tipoCausaStatoIdentitaEnum type)
        {
            switch (type)
            {
                default:
                case tipoCausaStatoIdentitaEnum.UNDEFINED: return SpidIdentityCausesState.UNDEFINED;
                case tipoCausaStatoIdentitaEnum.NULL: return SpidIdentityCausesState.NULL;
                case tipoCausaStatoIdentitaEnum.REVOCATA_MANCATO_UTILIZZO: return SpidIdentityCausesState.REVOCATA_MANCATO_UTILIZZO;
                case tipoCausaStatoIdentitaEnum.REVOCATA_SCADENZA_CONTRATTUALE: return SpidIdentityCausesState.REVOCATA_SCADENZA_CONTRATTUALE;
                case tipoCausaStatoIdentitaEnum.REVOCATA_DISCONOSCIMENTO: return SpidIdentityCausesState.REVOCATA_DISCONOSCIMENTO;
                case tipoCausaStatoIdentitaEnum.REVOCATA_VERIFICHE_POST_ATTIVAZIONE: return SpidIdentityCausesState.REVOCATA_VERIFICHE_POST_ATTIVAZIONE;
                case tipoCausaStatoIdentitaEnum.SOSPESA_ALTRI_MOTIVI: return SpidIdentityCausesState.SOSPESA_ALTRI_MOTIVI;
                case tipoCausaStatoIdentitaEnum.SOSPESA_SCADENZA_DOCUMENTO: return SpidIdentityCausesState.SOSPESA_SCADENZA_DOCUMENTO;
                case tipoCausaStatoIdentitaEnum.SOSPESA_SCADENZA_PROCURA: return SpidIdentityCausesState.SOSPESA_SCADENZA_PROCURA;
                case tipoCausaStatoIdentitaEnum.SOSPESA_REVOCA_O_DISCONOSCIMENTO: return SpidIdentityCausesState.SOSPESA_REVOCA_O_DISCONOSCIMENTO;
                case tipoCausaStatoIdentitaEnum.SOSPESA_MODIFICA_ATTRIBUTI: return SpidIdentityCausesState.SOSPESA_MODIFICA_ATTRIBUTI;
                case tipoCausaStatoIdentitaEnum.SOSPESA_MANCATA_CONSERVAZIONE_MODULISTICA: return SpidIdentityCausesState.SOSPESA_MANCATA_CONSERVAZIONE_MODULISTICA;
                case tipoCausaStatoIdentitaEnum.SOSPESA_MANCATO_RICONOSCIMENTO: return SpidIdentityCausesState.SOSPESA_MANCATO_RICONOSCIMENTO;
                case tipoCausaStatoIdentitaEnum.SOSPESA_VERIFICHE_POST_ATTIVAZIONE: return SpidIdentityCausesState.SOSPESA_VERIFICHE_POST_ATTIVAZIONE;
                case tipoCausaStatoIdentitaEnum.SOSPESA_VERIFICHE_POST_ATTIVAZIONE_EMAIL_TELEFONO_COMUNE: return SpidIdentityCausesState.SOSPESA_VERIFICHE_POST_ATTIVAZIONE_EMAIL_TELEFONO_COMUNE;
                case tipoCausaStatoIdentitaEnum.SOSPESA_VERIFICHE_POST_ATTIVAZIONE_EMAIL_COMUNE: return SpidIdentityCausesState.SOSPESA_VERIFICHE_POST_ATTIVAZIONE_EMAIL_COMUNE;
                case tipoCausaStatoIdentitaEnum.SOSPESA_VERIFICHE_POST_ATTIVAZIONE_TELEFONO_COMUNE: return SpidIdentityCausesState.SOSPESA_VERIFICHE_POST_ATTIVAZIONE_TELEFONO_COMUNE;
                case tipoCausaStatoIdentitaEnum.SOSPESA_VERIFICHE_POST_ATTIVAZIONE_DOCUMENTO_NON_AMMESSO: return SpidIdentityCausesState.SOSPESA_VERIFICHE_POST_ATTIVAZIONE_DOCUMENTO_NON_AMMESSO;
                case tipoCausaStatoIdentitaEnum.SOSPESA_SCADENZA_CONTRATTUALE: return SpidIdentityCausesState.SOSPESA_SCADENZA_CONTRATTUALE;
                case tipoCausaStatoIdentitaEnum.SOSPESA_PER_MAGGIORE_ETA: return SpidIdentityCausesState.SOSPESA_PER_MAGGIORE_ETA;
            }
        }

        public ClassOfService GetClassOfServiceFromId(int id)
        {
            switch (id)
            {
                case 24: return ClassOfService.SubConservation;
                case 25: return ClassOfService.Spid;
                default: throw new Exception(GetUnknownedMessage("GetClassOfServiceFromId", id.ToString()));
            }
        }


        public AidpIdentityStates ToProviderIdentityState(ServiceStatus state)
        {
            switch (state)
            {
                case ServiceStatus.Active: return AidpIdentityStates.ATTIVA;
                case ServiceStatus.Activating: return AidpIdentityStates.ALLOCATA;
                case ServiceStatus.Deleted: return AidpIdentityStates.REVOCATA;
                case ServiceStatus.Suspended: return AidpIdentityStates.SOSPESA;
                default:
                    throw new Exception(GetUnknownedMessage("ToProviderIdentityState", state.ToString()));
            }
        }

        public AidpCredentialStates ToProviderCredentialState(ServiceStatus state)
        {
            switch (state)
            {
                case ServiceStatus.Active: return AidpCredentialStates.ATTIVA;
                case ServiceStatus.Deleted: return AidpCredentialStates.CANCELLATA;
                case ServiceStatus.Activating: return AidpCredentialStates.DA_ATTIVARE;
                case ServiceStatus.Suspended: return AidpCredentialStates.SOSPESA;
                default:
                    throw new Exception(GetUnknownedMessage("ToProviderCredentialState", state.ToString()));
            }
        }

        public SpidIdentityType ToIdentityType(string input)
        {
            switch (input)
            {
                case "SPID_IDENTITY_INDIVIDUAL": return SpidIdentityType.SPID_IDENTITY_INDIVIDUAL;
                case "SPID_IDENTITY_LEGAL": return SpidIdentityType.SPID_IDENTITY_LEGAL;
                case "SPID_IDENTITY_PROFESSIONAL": return SpidIdentityType.SPID_IDENTITY_PROFESSIONAL;
                case "SPID_IDENTITY_UNDERAGE": return SpidIdentityType.SPID_IDENTITY_UNDERAGE;
                default:
                    throw new Exception(GetUnknownedMessage("ToAidpPersonType", input));
            }
        }

        public AidpCustomerType ToAidpCustomerType(string customerType)
        {
            switch (customerType)
            {
                case "SPID_IDENTITY_INDIVIDUAL": return AidpCustomerType.Individual;
                case "SPID_IDENTITY_LEGAL": return AidpCustomerType.LegalEntity;
                case "SPID_IDENTITY_PROFESSIONAL": return AidpCustomerType.Professional;
                case "SPID_IDENTITY_UNDERAGE": return AidpCustomerType.Underage;
                default: throw new Exception(GetUnknownedMessage(nameof(ToAidpCustomerType), customerType));
            }
        }

        public string GetSpidIdentificationTypeMessage(string identificationType)
        {
            switch (identificationType)
            {
                case "SPID_IDENTIFICATION_PERSON":
                    return "Di Persona";
                case "SPID_IDENTIFICATION_TS_CNS":
                    return  "Con Tessera Sanitaria - Carta Nazionale dei Servizi";
                case "SPID_IDENTIFICATION_CIE":
                    return "Carta d'Identità Elettronica";
                case "SPID_IDENTIFICATION_SIGNATURE":
                    return "Con Firma Digitale";
                case "SPID_IDENTIFICATION_REMOTE_SIGNATURE":
                    return "Con Firma Remota";
                case "SPID_IDENTIFICATION_SPID_PERSONAL":
                    return "Con Aruba ID Personale";
                case "SPID_IDENTIFICATION_DEVISU_ONLINE":
                case "SPID_IDENTIFICATION_DEVISU_ONLINE_WITH_DISCOUNT":
                    return "Online";
                default: throw new Exception(GetUnknownedMessage(nameof(GetSpidIdentificationTypeMessage), identificationType));
            }
        }

        public SpidIdentityType ToIdentityType(int input)
        {
            switch (input)
            {
                case (int)SpidIdentityType.SPID_IDENTITY_INDIVIDUAL:
                    return SpidIdentityType.SPID_IDENTITY_INDIVIDUAL;
                case (int)SpidIdentityType.SPID_IDENTITY_LEGAL:
                    return SpidIdentityType.SPID_IDENTITY_LEGAL;
                case (int)SpidIdentityType.SPID_IDENTITY_PROFESSIONAL:
                    return SpidIdentityType.SPID_IDENTITY_PROFESSIONAL;
                case (int)SpidIdentityType.SPID_IDENTITY_UNDERAGE:
                    return SpidIdentityType.SPID_IDENTITY_UNDERAGE;
                default:
                    throw new Exception(GetUnknownedMessage(nameof(ToIdentityType), input.ToString()));
            }
        }
    }
}
