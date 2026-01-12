using System;

namespace Aruba.ImportTool
{
    public class ExporterException : ApplicationException
    {
        public ExporterException(string message, Exception sourceException)
            : base(message, sourceException)
        { }
    }
}