namespace Aruba.Business.ReadModel
{
    public class ESecurityOrderResult
    {
        public string OrderID { get; set; }
        public bool IsFirstOrder { get; set; }
        public int MainOrderID { get; set; }
        public int MainServiceID { get; set; }
    }
}
