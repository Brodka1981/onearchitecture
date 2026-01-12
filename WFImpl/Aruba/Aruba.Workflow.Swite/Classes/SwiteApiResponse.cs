using System;

namespace Aruba.Workflow.Swite
{
    public class SwiteApiResponse
    {
        public bool Success { get; set; }
        public Exception Exception { get; set; }
    }

    public class SwiteApiResponse<T> : SwiteApiResponse
    {
        public T Body { get; set; }
    }
}