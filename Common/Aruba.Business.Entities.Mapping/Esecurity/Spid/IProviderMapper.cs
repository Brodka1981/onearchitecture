using Aruba.Business.DTO.Enums;
using Aruba.ServiceReferences.ExentricaSignUpService;

namespace Aruba.Business.Entities.Mapping.Esecurity.Spid.Interface
{
    public interface IProviderMapper
    {
        tipoCausaStatoCredenzialeEnum ToExcentricaCauseCredentialState(SpidCauseCredentialState type);
        tipoStatoCredenzialeEnum ToExcentricaCredentialState(AidpCredentialStates type);
        tipoStatoCredenzialeEnum ToExcentricaCredentialState(string tagState);
        tipoStatoIdentitaEnum ToExcentricaIdentityState(string tagState);
        tipoLivelloSpidEnum ToExcentricaLevelType(string tagLevelType);
        tipoCredenzialeEnum ToExentricaCredentialType(AidpDeviceType credType);
        tipoCredenzialeEnum ToExentricaCredentialType(string credType);
        tipoDevisuEnum ToExentricaRecognitionType(AidpRecognitionType deVisuType);
        tipoIdentitaEnum ToExentricaIdentityType(AidpCustomerType type);
        tipoCredenzialeEnum ToExentricaCredentialType(AidpCredentialType credType);
        tipoTokenEnum ToExentricaTokenType(AidpTokenType tokenType);

        tipoStatoIdentitaEnum ToExcentricaIdentityState(AidpIdentityStates type);
    }
}