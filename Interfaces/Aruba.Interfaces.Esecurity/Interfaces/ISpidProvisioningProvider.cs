using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ExternalServices.Exentrica;
using Aruba.Business.DTO.ExternalServices.Request.Exentrica;
using Aruba.Business.DTO.ExternalServices.Response.Excentrica;
using Aruba.ServiceReferences.ExentricaSignUpService;
using System;
using System.Collections.Generic;

namespace Aruba.Interfaces.Esecurity.Interfaces
{
    public interface ISpidProvisioningProvider : IDisposable
    {
        AddIdentityCredentialResponse AddIdentityCredential(AddIdentityCredentialRequest request);
        AddOtpDeviceResponse AddOtpDevice(AddOtpDeviceRequest request);
        AllocateAidpDeVisuResponse AllocateAidpDeVisu(AllocateAidpDeVisuRequest request);
        AllocateAidpIdentityResponse AllocateAidpIdentity(AllocateAidpIdentityRequest request);
        DeleteSpidServiceResponse DeleteIdentity(string IdSpid);
        Spid GetEntireSpidService(string aidp, SpidDevisuType type);
        SpidDvoDetails GetDevisuDetails(string spidID, SpidDevisuType type);
        SpidIdentityDetails GetIdentity(string aidp);
        List<SpidCredentialBase> GetSPID1Credentials(string aidp);
        List<SpidOTPDetails> GetSPID2Credentials(string aidp);
        List<SpidL3Details> GetSPID3Credentials(string aidp);
        SetIdentityCredentialStatusResponse SetIdentityCredentialStatus(SetIdentityCredentialStatusRequest request);
        RenewIdentityCredentialResponse UpdateIdentityCredential(RenewIdentityCredentialRequest toUpdate);
        string TurnVowelAndApostropheToAccentedVowel(string municipality);
        SpidIdentityStatus GetIdentityStatus(string aidp);
        bool RemoveIdentityDevisuType(string aidp, int idDevisu);
        spidResultIdentityLevelsAndCredentials GetIdentityCredentialsRaw(string idSpid, tipoLivelloSpidEnum tipoLivelloSpid);
        spidResultIdentityLevelsAndCredentials GetIdentityCredentialsRaw(string idSpid);
        bool CheckUniquenessIdentity(string idspid);
        List<AllocateAidpIdentityResponse> GetListOfAidps(string cf, AidpCustomerType identityType, IEnumerable<AidpIdentityStates> states);
        RevokeIdentityCredentialResponse RevokeIdentityCredential(string spidId, int credentialId);
        RevokeIdentityConfirmResponse RevokeIdentityConfirm(RevokeIdentityConfirmRequest request);
    }
}