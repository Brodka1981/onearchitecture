using Aruba.Business.DTO.TECHNORAIL.ESecurity.Conventions;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.ESecurity.Conventions;
using Aruba.Workflow.ESecurity.Conventions.Config;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System.Configuration;
using System.Web.Http;

namespace Aruba.WebApi.ESecurity.Controllers.Common
{
    public class CommonController : ApiControllerBase
    {
        [HttpPost]
        public ApiResponse<UserEnabledConventionCheckResponse> CheckUserEnabledToConvention(UserEnabledConventionCheckRequest request)
        {
            var response = new ApiResponse<UserEnabledConventionCheckResponse>() { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            #region SOLUZIONE INTERNA A ONE ARCH
            var sectionName = PrysmianConventionConfigurationSection.Name;
            var configSection = ConfigurationManager.GetSection(sectionName);
            var checkerConfig = (PrysmianConventionConfigurationSection)configSection;

            //Istanzia il ConventionManager ed effettua la validazione
            var conventionCheckerFactory = new ConventionCheckerFactory();
            conventionCheckerFactory.AddConventionChecker(
                new ConventionCheckerPrysmian(checkerConfig));

            var checkerResult = new ConventionManager(conventionCheckerFactory, new COMM_ReadModelInterface(UserContext))
                .CheckUserEnabledToConvention(request.ServiceTypeId, request.ConventionCode, request.OwnerData);

            //Mappa la risposta del ConventionManager sul dto dell'azione
            response.Success = true;
            response.Body = new UserEnabledConventionCheckResponse
            {
                Success = checkerResult.Success,
                Message = checkerResult.Message
            };
            #endregion SOLUZIONE INTERNA A ONE ARCH

            #region SOLUZIONE FRAMEWORK COMMON.ASMX
            //var commonService = new ServiceManager().GetCommonService();
            //var frameworkRequest = new ConventionCheckUserRequest()
            //{
            //    ConventionCode = request.ConventionCode,
            //    ServiceTypeId = request.ServiceTypeId,
            //    UserData = new ConventionUserData() { 
            //        Email = request.OwnerData.Email,
            //        FiscalCode = request.OwnerData.FiscalCode
            //    }
            //};
            //var frameworkResponse = commonService.CheckUserEnabledToConvention(frameworkRequest);

            ////Mappa la risposta del ConventionManager sul dto dell'azione
            //response.Success = true;
            //response.Body = new UserEnabledConventionCheckResponse
            //{
            //    Success = frameworkResponse.Success ? frameworkResponse.Value.Success : false,
            //    Message = frameworkResponse.Success ? frameworkResponse.Value.ResultMessage : frameworkResponse.ResultMessage
            //};
            #endregion SOLUZIONE FRAMEWORK COMMON.ASMX

            return response;
        }
    }
}
