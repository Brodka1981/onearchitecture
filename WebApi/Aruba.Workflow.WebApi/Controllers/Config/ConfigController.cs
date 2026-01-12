using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aruba.Config.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.WebApi.Controllers.Config
{
    public class ConfigController : ApiControllerBase
    {
        public ApiResponse<List<ValidationRule>> GetValidationRules(bool reloadCache = false)
        {
            return new ApiResponse<List<ValidationRule>>()
            {
                Success = true,
                Body = ApiControllerValidatorBase.ValidationRulesManager.Rules.Rules.ToList()
            };
        }

        public ApiResponse<List<CacheManager>> GetCacheManagerInfo()
        {
            var readModelInterface = new CONF_ReadModelInterface(UserContext);
            return new ApiResponse<List<CacheManager>>()
            {
                Success = true,
                Body = readModelInterface.GetCacheManager(null, UserContext.CompanyCode, UserContext.ParentCompanyBrandCode)
            };
            
        }

    }
}