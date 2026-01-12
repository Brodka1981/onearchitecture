
namespace Aruba.Business.ReadModel.Enums
{
    public enum SslCertificateInstallServiceHostingType
    {
        Unknown = 0,
        Windows = 1,
        Linux = 2,
        LinuxNew = 3,
        BaseKit = 4,
        Swite = 5,
        Epages = 6,
        ArubaDrive = 7,
        Redirect = 8,
        SuperSite = 9, // SuperSite is a hosting type for SSL certificate installation (provider) Flazio 
        HostingCDN = 10
    }
}
