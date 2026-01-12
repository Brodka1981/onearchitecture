namespace Aruba.Business.ReadModel
{
    public class FiberServiceCreateCustomOrderResponse
    {
        public bool IsSuccess { get; set; }
        public bool IsAutoPaySucceeded { get; set; }
        public string AutoPayErrorMessage { get; set; }
        public int OrderId { get; set; }
    }
}
