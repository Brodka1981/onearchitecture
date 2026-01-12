namespace Aruba.Business.ReadModel
{
    public class OperationAuthorization
    {
        public string ServiceName { get; set; }
        public string OperationName { get; set; }
        public bool IsAuthorized { get; set; }
    }
}
