using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class AuthResult
    {
        public string SubjectCode { get; set; }
        public int? SubjectTypeID { get; set; }
        public string SsoToken { get; set; }

        public string Login { get; set; }
        public string Provider { get; set; }
        public string ProviderLogin { get; set; }

        public List<OperationAuthorization> OperationAuthorizations { get; set; }
        public List<CacheManager> CacheManagerInfo { get; set; }

        public bool? IsPasswordChangeSuggested { get; set; }
    }
}
