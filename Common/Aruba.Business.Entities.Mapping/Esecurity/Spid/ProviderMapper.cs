using System;
using Aruba.Business.DTO.Enums;
using Aruba.ServiceReferences.ExentricaSignUpService;
using Aruba.Business.Entities.Mapping.Esecurity.Spid.Interface;
using AidpRecognitionType = Aruba.Business.DTO.Enums.AidpRecognitionType;

namespace Aruba.Business.Entities.Mapping.Esecurity.Spid
{
    public class ProviderMapper : BaseMapper, IProviderMapper
    {
        protected override string GetUnknownedMessage(string method, string value)
        {
            return string.Format("Method : {0} - Value : '{1}' unknowned", method, value);
        }


        public tipoDevisuEnum ToExentricaRecognitionType(AidpRecognitionType deVisuType)
        {
            switch (deVisuType)
            {
                case AidpRecognitionType.Online:
                    return tipoDevisuEnum.ON_LINE;

                case AidpRecognitionType.InPerson:
                    return tipoDevisuEnum.DI_PERSONA;

                case AidpRecognitionType.Signature:
                    return tipoDevisuEnum.CON_FIRMA_STANDALONE;

                case AidpRecognitionType.RemoteSignature:
                    return tipoDevisuEnum.CON_FIRMA_REMOTA;

                case AidpRecognitionType.TsCns:
                    return tipoDevisuEnum.CON_X_509_TS_CNS;

                case AidpRecognitionType.Cie:
                    return tipoDevisuEnum.CON_IDENTITA_LIVELLO_CIE3;
                    //return tipoDevisuEnum.CON_X_509_CIE;
                case AidpRecognitionType.CieLegacy:
                    return tipoDevisuEnum.CON_X_509_CIE;
                case AidpRecognitionType.SpidPersonal:        
                    return tipoDevisuEnum.CON_IDENTITA_SPID;

                default:
                case AidpRecognitionType.None:
                    return tipoDevisuEnum.UNDEFINED;
            }
        }

        public tipoIdentitaEnum ToExentricaIdentityType(AidpCustomerType type)
        {
            switch (type)
            {
                case AidpCustomerType.LegalEntity:
                    return tipoIdentitaEnum.PERSONA_GIURIDICA;
                case AidpCustomerType.Individual:
                    return tipoIdentitaEnum.PERSONA_FISICA;
                case AidpCustomerType.Professional:
                    return tipoIdentitaEnum.PERSONA_FISICA_PROFESSIONALE;
                case AidpCustomerType.Underage:
                    return tipoIdentitaEnum.PERSONA_FISICA_MINORENNE;
                default:
                    return tipoIdentitaEnum.NULL;
            }
        }

        public tipoCredenzialeEnum ToExentricaCredentialType(AidpDeviceType credType)
        {
            switch (credType)
            {
                case AidpDeviceType.OtpNewMobile:
                    return tipoCredenzialeEnum.OTP_MOBILE_NEW;

                case AidpDeviceType.OtpDisplay:
                    return tipoCredenzialeEnum.OTP_DISPLAY;

                case AidpDeviceType.OtpUsb:
                    return tipoCredenzialeEnum.OTP_DISPLAY;

                case AidpDeviceType.OtpDisplayCard:
                    return tipoCredenzialeEnum.OTP_DISPLAY;

                default:
                    return tipoCredenzialeEnum.UNDEFINED;
            }
        }

        public tipoCredenzialeEnum ToExentricaCredentialType(string credType)
        {
            tipoCredenzialeEnum temp;
            if (Enum.TryParse(credType, out temp))
                return temp;
            else
                return tipoCredenzialeEnum.UNDEFINED;
        }

        public tipoStatoCredenzialeEnum ToExcentricaCredentialState(AidpCredentialStates type)
        {
            switch (type)
            {
                case AidpCredentialStates.DA_ATTIVARE:
                    return tipoStatoCredenzialeEnum.DA_ATTIVARE;
                case AidpCredentialStates.DA_CONFERMARE:
                    return tipoStatoCredenzialeEnum.DA_CONFERMARE;
                case AidpCredentialStates.DA_TESTARE_OTP:
                    return tipoStatoCredenzialeEnum.DA_TESTARE_OTP;
                case AidpCredentialStates.ATTIVA:
                    return tipoStatoCredenzialeEnum.ATTIVA;
                case AidpCredentialStates.SCADUTA:
                    return tipoStatoCredenzialeEnum.SCADUTA;
                case AidpCredentialStates.SOSPESA:
                    return tipoStatoCredenzialeEnum.SOSPESA;
                case AidpCredentialStates.REVOCATA:
                    return tipoStatoCredenzialeEnum.REVOCATA;
                case AidpCredentialStates.CANCELLATA:
                    return tipoStatoCredenzialeEnum.CANCELLATA;
                default:
                case AidpCredentialStates.UNDEFINED:
                    throw new Exception(GetUnknownedMessage(nameof(ToExcentricaCredentialState), type.ToString()));
            }
        }

        public tipoStatoIdentitaEnum ToExcentricaIdentityState(AidpIdentityStates type)
        {
            switch (type)
            {
                case AidpIdentityStates.RIFIUTATA:
                    return tipoStatoIdentitaEnum.RIFIUTATA;
                case AidpIdentityStates.ATTIVA:
                    return tipoStatoIdentitaEnum.ATTIVA;
                case AidpIdentityStates.ALLOCATA:
                    return tipoStatoIdentitaEnum.ALLOCATA;
                case AidpIdentityStates.SOSPESA:
                    return tipoStatoIdentitaEnum.SOSPESA;
                case AidpIdentityStates.REVOCATA:
                    return tipoStatoIdentitaEnum.REVOCATA;
                case AidpIdentityStates.RICHIESTA:
                    return tipoStatoIdentitaEnum.RICHIESTA;
                default:
                    throw new Exception(GetUnknownedMessage(nameof(ToExcentricaIdentityState), type.ToString()));
            }
        }

        public tipoStatoIdentitaEnum ToExcentricaIdentityState(string tagState)
        {
            tipoStatoIdentitaEnum temp;
            if (Enum.TryParse(tagState, out temp))
                return temp;
            else if (tagState.Equals("CANCELLATA"))
                return tipoStatoIdentitaEnum.REVOCATA;
            else
                return tipoStatoIdentitaEnum.UNDEFINED;
        }

        public tipoLivelloSpidEnum ToExcentricaLevelType(string tagLevelType)
        {
            tipoLivelloSpidEnum temp;
            if (Enum.TryParse(tagLevelType, out temp))
                return temp;
            else
                return tipoLivelloSpidEnum.UNDEFINED;
        }

        public tipoStatoCredenzialeEnum ToExcentricaCredentialState(string tagState)
        {
            tipoStatoCredenzialeEnum temp;
            if (Enum.TryParse(tagState, out temp))
                return temp;
            else
                return tipoStatoCredenzialeEnum.UNDEFINED;
        }

        public tipoCausaStatoCredenzialeEnum ToExcentricaCauseCredentialState(SpidCauseCredentialState type)
        {
            switch (type)
            {
                case SpidCauseCredentialState.UNDEFINED:
                    return tipoCausaStatoCredenzialeEnum.UNDEFINED;
                case SpidCauseCredentialState.NULL:
                    return tipoCausaStatoCredenzialeEnum.NULL;
                case SpidCauseCredentialState.REVOCATA_ALTRI_MOTIVI:
                    return tipoCausaStatoCredenzialeEnum.REVOCATA_ALTRI_MOTIVI;
                case SpidCauseCredentialState.REVOCATA_FURTO_SMARRIMENTO:
                    return tipoCausaStatoCredenzialeEnum.REVOCATA_FURTO_SMARRIMENTO;
                case SpidCauseCredentialState.REVOCATA_SOSTITUZIONE:
                    return tipoCausaStatoCredenzialeEnum.REVOCATA_SOSTITUZIONE;
                case SpidCauseCredentialState.SOSPESA_FURTO_SMARRIMENTO:
                    return tipoCausaStatoCredenzialeEnum.SOSPESA_FURTO_SMARRIMENTO;
                case SpidCauseCredentialState.SOSPESA_BLOCCO_STRONGAUTH:
                    return tipoCausaStatoCredenzialeEnum.SOSPESA_BLOCCO_STRONGAUTH;
                case SpidCauseCredentialState.SOSPESA_TEMPO_INDETERMINATO:
                    return tipoCausaStatoCredenzialeEnum.SOSPESA_TEMPO_INDETERMINATO;
                case SpidCauseCredentialState.SCADUTA_RECOVERY:
                    return tipoCausaStatoCredenzialeEnum.SCADUTA_RECOVERY;
                case SpidCauseCredentialState.IDENTITA_SOSPESA:
                    return tipoCausaStatoCredenzialeEnum.IDENTITA_SOSPESA;
                case SpidCauseCredentialState.IDENTITA_REVOCATA:
                    return tipoCausaStatoCredenzialeEnum.IDENTITA_REVOCATA;
                case SpidCauseCredentialState.IDENTITA_DA_ATTIVARE:
                    return tipoCausaStatoCredenzialeEnum.IDENTITA_DA_ATTIVARE;
                default:
                    throw new Exception(GetUnknownedMessage(nameof(ToExcentricaCauseCredentialState), type.ToString()));
            }
        }

        public tipoTokenEnum ToExentricaTokenType(AidpTokenType tokenType)
        {
            switch (tokenType)
            {
                case AidpTokenType.UNDEFINED: return tipoTokenEnum.UNDEFINED;
                case AidpTokenType.C100: return tipoTokenEnum.C100;
                case AidpTokenType.C200: return tipoTokenEnum.C200;
                case AidpTokenType.C200_60: return tipoTokenEnum.C200_60;
                case AidpTokenType.C300: return tipoTokenEnum.C300;
                case AidpTokenType.DIGIPASSGO6: return tipoTokenEnum.DIGIPASSGO6;
                case AidpTokenType.MOBILE1: return tipoTokenEnum.MOBILE1;
                case AidpTokenType.MOBILE2: return tipoTokenEnum.MOBILE2;
                case AidpTokenType.MOBILE3: return tipoTokenEnum.MOBILE3;
                case AidpTokenType.MOBILE4: return tipoTokenEnum.MOBILE4;
                case AidpTokenType.MOBILE5: return tipoTokenEnum.MOBILE5;
                case AidpTokenType.MOBILE6: return tipoTokenEnum.MOBILE6;
                case AidpTokenType.MOBILE7: return tipoTokenEnum.MOBILE7;
                case AidpTokenType.YUBICO8: return tipoTokenEnum.YUBICO8;
                case AidpTokenType.C400: return tipoTokenEnum.C400;
                default: throw new Exception(GetUnknownedMessage(nameof(ToExentricaTokenType), tokenType.ToString()));
            }
        }

        public tipoCredenzialeEnum ToExentricaCredentialType(AidpCredentialType credType)
        {
            switch (credType)
            {
                case AidpCredentialType.PASSWORD: return tipoCredenzialeEnum.PASSWORD;
                case AidpCredentialType.OTP_MOBILE: return tipoCredenzialeEnum.OTP_MOBILE;
                case AidpCredentialType.OTP_DISPLAY: return tipoCredenzialeEnum.OTP_DISPLAY;
                case AidpCredentialType.SMART_CARD: return tipoCredenzialeEnum.SMART_CARD;
                case AidpCredentialType.OTP_MOBILE_NEW: return tipoCredenzialeEnum.OTP_MOBILE_NEW;
                case AidpCredentialType.SPID3_GENERIC: return tipoCredenzialeEnum.SPID3_GENERIC;
                default: throw new Exception(GetUnknownedMessage(nameof(ToExentricaCredentialType), credType.ToString()));
            }
        }
    }
}
