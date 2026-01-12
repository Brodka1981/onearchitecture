using Aruba.Business.DTO;
using Aruba.Business.DTO.ESecurity;
using Aruba.Workflow.ESecurity.ExternalProviders.DocFly;
using System;

namespace Aruba.Workflow.ESecurity.ExternalProviders
{
    public interface IDocFlySession : IDisposable
    {
        string AuthToken { get; }

        bool IsSignedIn { get; }

        CreateUserResponse CreateUser(CreateUserRequest request);

        CreateUserResponse UpdateData(DocFlyAllineaAnagraficaRequest request);

        GetInfoAziendaResponse GetInfoAzienda(GetInfoAziendaRequest request);

        DocFlyResponseResult<QuotaResponse> GetQuota(UsernameRequest request);

        DocFlyResponseResult<SetQuotaResponse> SetQuota(SetQuotaRequest request);

        DocFlyResponseResult<GenericResponse> SetStatus(StatusRequest request);

        DocFlyResponseResult<GenericResponse> SetExpirationDate(ExpirationDateRequest request);
    }
}
