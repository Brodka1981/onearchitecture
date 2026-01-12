
namespace Aruba.Redirect.DAL
{
    public partial class redirectEntities
    {
        public const string Metadata = "res://*/ArubaRedirectModel.csdl|res://*/ArubaRedirectModel.ssdl|res://*/ArubaRedirectModel.msl";

        public redirectEntities(string connectionString)
            : base(connectionString)
        {

        }
    }
}
