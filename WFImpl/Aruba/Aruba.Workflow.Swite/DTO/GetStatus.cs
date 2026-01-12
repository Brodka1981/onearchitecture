using Aruba.Workflow.Swite.Enums;

namespace Aruba.Workflow.Swite
{
    public class GetStatusRequest
    {
    }

    public class GetStatusResponse
    {
        public bool configured { get; set; }
        public string ip { get; set; }

        public SwiteStatus? status { get; set; }
    }
}
