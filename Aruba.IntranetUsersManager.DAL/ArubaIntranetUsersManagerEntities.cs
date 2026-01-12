namespace Aruba.IntranetUsersManager.DAL
{
    public partial class ArubaIntranetUsersManagerEntities
    {
        public const string Metadata = "res://*/ArubaIntranetUsersManagerModel.csdl|res://*/ArubaIntranetUsersManagerModel.ssdl|res://*/ArubaIntranetUsersManagerModel.msl";

        public ArubaIntranetUsersManagerEntities(string connectionString)
            : base(connectionString)
        {

        }
    }
}
