using Aruba.Business.DTO;
using System;

namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly3.Entities
{
    class DocFly3Response<T> where T: class
    {
        public Meta meta { get; set; }

        public Error[] errors { get; set; }

        public T data { get; set; }
    }

    class DocFly3ResponseArray<T> where T : class
    {
        public Meta meta { get; set; }

        public Error[] errors { get; set; }

        public T[] data { get; set; }
    }

    public class Meta
    {
        public long? timestamp { get; set; }
        public string apiversion { get; set; }
    }

    public class Error
    {
        public string code { get; set; }
        public string message { get; set; }
        public string detailedMessage { get; set; }

        public override string ToString()
        {
            return $"Code '{code}', message '{message}', detailed message: '{detailedMessage}'";
        }
    }
}
