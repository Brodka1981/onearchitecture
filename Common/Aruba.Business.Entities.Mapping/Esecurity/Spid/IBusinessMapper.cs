using Aruba.Business.DTO.Enums;
using Aruba.ServiceReferences.ExentricaSignUpService;

namespace Aruba.Business.Entities.Mapping.Esecurity.Spid.Interface
{
    public interface IBusinessMapper
    {
        ArubaPaymentTypes GetPaymentType(string paymentCode);
        string GetGdprServiceCode(ReadModel.Enums.SubjectLegalType type);
        DTO.PhoneNumber GetPhoneNumber(string number);
        SpidDevisuType GetSpidDevisuType(int id);
        ServiceStatus ToServiceState(int state);
        SpidCauseCredentialState ToSpidCauseCredentialState(tipoCausaStatoCredenzialeEnum type);
        AidpCertifiedType ToSpidCertifiedType(tipoCertificatoEnum type);
        AidpCredentialStates ToSpidCredentialStates(tipoStatoCredenzialeEnum type);
        SpidCredentialType ToSpidCredentialType(tipoCredenzialeEnum type);
        AidpIdentityStates ToSpidIdentityStates(tipoStatoIdentitaEnum type);

        SpidIdentityCausesState ToSpidIdentityCauseStates(tipoCausaStatoIdentitaEnum type);
        AidpPersonType ToSpidIdentityType(tipoIdentitaEnum type);
        AidpLevelType ToSpidLevelType(tipoLivelloSpidEnum type);

        AidpRecognitionType ToExentricaDevisuType(SpidDevisuType start);

        AidpRecognitionType GetIdentificationType(int id);

        string GetIdentificationLabel(AidpRecognitionType identification);

        AidpRecognitionType GetIdentificationType(string identification);

        ServiceStatus ToArubaDeliveryIdentityStateID(AidpIdentityStates state);

        ClassOfService GetClassOfServiceFromId(int id);

        AidpIdentityStates ToProviderIdentityState(ServiceStatus state);

        AidpCredentialStates ToProviderCredentialState(ServiceStatus state);

        SpidStatesForPAT GetIdentityPATState(AidpIdentityStates state);
        SpidStatesForPAT GetCredentialPATState(AidpCredentialStates state);

        SpidOtpType ToSpidOtpType(int id);

        SpidL3Type ToSpidL3Type(int id);

        SpidIdentityType ToIdentityType(string input);
        SpidIdentityType ToIdentityType(int input);

        string GetSpidIdentificationTypeMessage(string identificationType);

        AidpCustomerType ToAidpCustomerType(string customerType);
    }
}