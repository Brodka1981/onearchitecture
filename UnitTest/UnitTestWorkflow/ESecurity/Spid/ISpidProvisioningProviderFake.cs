using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ExternalServices.Exentrica;
using Aruba.Business.DTO.ExternalServices.Request.Exentrica;
using Aruba.Business.DTO.ExternalServices.Response.Excentrica;
using System.Collections.Generic;

namespace UnitTestWorkflow.ESecurity.Spid
{
    public interface ISpidProvisioningProviderFake
    {
        AddIdentityCredentialResponse AddIdentityCredential(AddIdentityCredentialRequest request);
        AddOtpDeviceResponse AddOtpDevice(AddOtpDeviceRequest request);
        AllocateAidpDeVisuResponse AllocateAidpDeVisu(AllocateAidpDeVisuRequest request);
        AllocateAidpIdentityResponse AllocateAidpIdentity(AllocateAidpIdentityRequest request);
        DeleteSpidServiceResponse DeleteIdentity(string IdSpid);
        Aruba.Business.DTO.ExternalServices.Exentrica.Spid GetEntireSpidService(string aidp, SpidDevisuType type);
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
    }
}
