using System;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Shared
{
    public class InvalidFileException : Exception
    {
        public InvalidFileException(string message) : base(message)
        {
        }

        public InvalidFileException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
