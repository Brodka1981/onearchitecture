using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using DTO = Aruba.Business.DTO.ESecurity;
using Newtonsoft.Json;

namespace Aruba.WebApi.ESecurity.Controllers.DocFly
{
    public class DocFlyController : ApiControllerBase
    {

        public ApiResponse<DTO.DocFlyAllineaAnagraficaResponse> AllineaAnagrafica([System.Web.Http.FromBody]string anagrafica)
        {
            DTO.DocFlyAllineaAnagraficaRequest par = JsonConvert.DeserializeObject<DTO.DocFlyAllineaAnagraficaRequest>(anagrafica);

            ApiResponse <DTO.DocFlyAllineaAnagraficaResponse> resp = ExecuteWorkflow<DTO.DocFlyAllineaAnagraficaRequest, DTO.DocFlyAllineaAnagraficaResponse>(par);

            return resp;
        }

        public ApiResponse<Business.DTO.GetInfoAziendaResponse> GetInfoAzienda(string username)
        {
            var par = new Business.DTO.GetInfoAziendaRequest();
            par.username = username;

            ApiResponse<Business.DTO.GetInfoAziendaResponse> resp = ExecuteWorkflow<Business.DTO.GetInfoAziendaRequest, Business.DTO.GetInfoAziendaResponse>(par);

            return resp;
        }

        public ApiResponse<Business.DTO.QuotaResponse> GetQuota(string username)
        {
            var parameters = new Business.DTO.UsernameRequest
            {
                Username = username
            };

            ApiResponse<Business.DTO.QuotaResponse> resp = ExecuteWorkflow<Business.DTO.UsernameRequest, Business.DTO.QuotaResponse>(parameters);

            return resp;
        }

        public ApiResponse<Business.DTO.MigrationStatusResponse> GetMigrationStatus(string username)
        {
            var parameter = new Business.DTO.UsernameRequest
            {
                Username = username
            };

            ApiResponse<Business.DTO.MigrationStatusResponse> resp = ExecuteWorkflow<Business.DTO.UsernameRequest, Business.DTO.MigrationStatusResponse>(parameter);

            return resp;
        }
    }
}
