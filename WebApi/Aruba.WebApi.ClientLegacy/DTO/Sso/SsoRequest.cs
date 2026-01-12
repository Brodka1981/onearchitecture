using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class SsoRequest
    {
        public string CompanyCode { get; set; }
        public string BrandCode { get; set; }
        public string UserName { get; set; }
        public string SsoType { get; set; }
        public List<SsoRequestParameter> AdditionalParameters { get; set; }

        public List<string> RequiredBrandCodes { get; set; }
        public List<int> RequiredSubjectTypes { get; set; }
        public List<string> RequiredRoles { get; set; }
    }

}