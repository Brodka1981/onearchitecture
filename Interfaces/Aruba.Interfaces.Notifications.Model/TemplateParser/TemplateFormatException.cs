using System;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser
{
    public sealed class TemplateFormatException : Exception
    {
        public TemplateFormatException(string errorMessage = null)
            : base(errorMessage)
        {

        }
    }
}
