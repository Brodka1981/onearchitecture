using System.Diagnostics;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models
{
    [DebuggerDisplay("{Code} - {Description}")]
    public class ErrorCode
    {
        public int Code { get; }

        public string Description { get; private set; }

        private string originalDescription;

        public ErrorCode(int code, string description)
        {
            Code = code;
            Description = originalDescription = description;
        }

        public ErrorCode AddArgs(params object[] args)
        {
            Description = string.Format(originalDescription, args);
            return this;
        }
    }
}
