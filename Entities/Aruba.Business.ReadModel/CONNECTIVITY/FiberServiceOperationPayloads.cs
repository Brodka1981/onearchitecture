namespace Aruba.Business.ReadModel
{
    public class FiberServiceOperationPayloads
    {
        public string RequestPayload { get; set; }
        public string RequestContent { get; set; }
        public bool RequestSuccess { get; set; }
        public string ResponsePayload { get; set; }
        public string ResponseContent { get; set; }
        public bool ResponseSuccess { get; set; }
        public string ProcessingDetails { get; set; }
        public bool ProcessingSuccess { get; set; }
    }
}