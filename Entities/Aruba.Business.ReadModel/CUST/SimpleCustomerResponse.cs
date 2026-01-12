namespace Aruba.Business.ReadModel
{
    public class SimpleCustomerResponse
    {
        public string Login { get; set; }
        public int IdLogin { get; set; }
        public int IdAnagrafica { get; set; }
        public string SsoToken { get; set; }
    }
}
