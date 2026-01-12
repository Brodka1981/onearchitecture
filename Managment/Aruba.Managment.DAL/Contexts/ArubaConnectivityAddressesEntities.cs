namespace Aruba.Managment.DAL.Contexts
{
    public partial class ArubaConnectivityAddressesEntities
    {        
        public const string Metadata = "res://*/Contexts.ArubaConnectivityAddresses.csdl|res://*/Contexts.ArubaConnectivityAddresses.ssdl|res://*/Contexts.ArubaConnectivityAddresses.msl";

        public ArubaConnectivityAddressesEntities(string connectionString)
            : base(connectionString)
        { }
    }
}
