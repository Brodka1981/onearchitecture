using System;

namespace Aruba.ImportTool
{
    public class ImporterException : ApplicationException
    {
        public ImporterException(string message, Exception sourceException)
            : base(message, sourceException)
        { }
    }
}