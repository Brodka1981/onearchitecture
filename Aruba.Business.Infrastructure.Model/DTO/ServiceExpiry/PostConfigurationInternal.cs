
namespace Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry
{
    public class PostConfigurationInternal
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int ProductType { get; set; }
        public int UserDataSourceType { get; set; }
        public string UserDataSourceIdentifier { get; set; }
        public int ServiceDataSourceType { get; set; }
        public string ServiceDataSourceIdentifier { get; set; }
        public string DefaultLanguageCode { get; set; }

        public PostConfigurationInternal()
        { }

        public PostConfigurationInternal(PostConfiguration entity)
        {
            ProductCode = entity.ProductCode;
            ProductName = entity.ProductName;
            ProductType = entity.ProductType;
            DefaultLanguageCode = entity.DefaultLanguageCode;
            ServiceDataSourceType = entity.ServiceDataSourceType;
            ServiceDataSourceIdentifier = entity.ServiceDataSourceIdentifier;
            UserDataSourceType = entity.UserDataSourceType;
            UserDataSourceIdentifier = entity.UserDataSourceIdentifier;
        }
    }
}
