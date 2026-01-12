using System;

namespace Aruba.Interfaces.Office365.Exceptions
{
    [Serializable]
    public class CultureNotFoundException : Exception
    {
        public CultureNotFoundException()
            : base()
        { }

        public CultureNotFoundException(string message)
            : base(message)
        { }

        public CultureNotFoundException(string message, Exception innerException)
            : base(message, innerException)
        { }
    }
}