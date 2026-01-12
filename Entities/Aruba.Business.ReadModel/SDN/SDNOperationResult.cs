
namespace Aruba.Business.ReadModel.SDN
{
    public class SDNOperationResult
    {
        public string OperationId { get; set; }
    }

    public class SDNResponse
    {
        //ok 200 dont return opId, 0 is ok
        public SDNOperationResult OperationId { get; set; }
        public SDNError Error { get; set; }

        public SDNResponse() { }

        public SDNResponse(SDNResponse response) {
            OperationId = response.OperationId;
            Error = response.Error;
        }

        //public SDNResponse(SDNOperationResult operationResult, SDNError error) 
        //{
        //    OperationId = operationResult;
        //    Error = error;
        //}
    }

    public class PostSwaasVirtualNetworkResponse : SDNResponse
    {
        public PostSwaasVirtualNetworkResponse() : base() { }
        public PostSwaasVirtualNetworkResponse(SDNResponse response) : base(response) { }
    }

    public class PutSwaasVirtualNetworkFriendlyNameResponse : SDNResponse
    {
        public PutSwaasVirtualNetworkFriendlyNameResponse() : base() { }
        public PutSwaasVirtualNetworkFriendlyNameResponse(SDNResponse response) : base(response) { }

    }

    public class PostSwaasVirtualNetworkResourceResponse : SDNResponse
    {
        public PostSwaasVirtualNetworkResourceResponse() : base() { }
        public PostSwaasVirtualNetworkResourceResponse(SDNResponse response) : base(response) { }

    }

    public class DeleteSwaasVirtualNetworkResponse : SDNResponse
    {
        public DeleteSwaasVirtualNetworkResponse() : base() { }
        public DeleteSwaasVirtualNetworkResponse(SDNResponse response) : base(response) { }
        //public DeleteSwaasVirtualNetworkResponse(SDNOperationResult operationResult, SDNError error) : base(operationResult, error) { }

    }

    public class DeleteSwaasVirtualNetworkResourceResponse : SDNResponse
    {
        public DeleteSwaasVirtualNetworkResourceResponse() : base() { }
        public DeleteSwaasVirtualNetworkResourceResponse(SDNResponse response) : base(response) { }

    }

    public class SetStatusSwaasVirtualNetworkResponse : SDNResponse
    {
        public SetStatusSwaasVirtualNetworkResponse() : base() { }
        public SetStatusSwaasVirtualNetworkResponse(SDNResponse response) : base(response) { }
    }

    public class RetrySwaasVirtualNetworkResponse : SDNResponse
    {
        public RetrySwaasVirtualNetworkResponse() : base() { }
        public RetrySwaasVirtualNetworkResponse(SDNResponse response) : base(response) { }
    }

    public class RetrySwaasVirtualNetworkResourceResponse : SDNResponse
    {
        public RetrySwaasVirtualNetworkResourceResponse() : base() { }
        public RetrySwaasVirtualNetworkResourceResponse(SDNResponse response) : base(response) { }
    }


}
