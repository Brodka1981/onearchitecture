
namespace Aruba.Business.DTO
{
    public class CreateLogin
    {
        public SecureString Password { get; set; }
        public int? IDAnagrafica { get; set; }
        public string ClientIP { get; set; }
        public string CompanyCode { get; set; }
        public string CustomerCode { get; set; }
        public string UserName { get; set; }
        public bool GeneratePassword { get; set; }
        public System.Nullable<bool> UseImportTemplateForNotification { get; set; }
        public System.Nullable<bool> SkipNotification { get; set; }
    }
}
