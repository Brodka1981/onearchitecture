using System;
using System.Text.RegularExpressions;

namespace Aruba.WebApi.Operator.Controllers.CommercialContract
{
    public class ExceptionHelper
    {
        public static string GetMessage(Exception ex)
        {
            return ex.InnerException == null
                ? ex.Message
                : string.Format("Exception: {0}. InnerException: {1}", ex.Message, ex.InnerException.Message);
        }

        static string GetSource(Exception ex)
        {
            string exceptionSource = null;

            if (ex.StackTrace != null)
            {
                string[] stackParts = ex.StackTrace.Split(new[] { " in ", " at " }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string stackPart in stackParts)
                {
                    if (stackPart.Trim().StartsWith("Aruba."))
                    {
                        exceptionSource = stackPart;
                        break;
                    }
                }

                if (exceptionSource == null && stackParts.Length > 1)
                {
                    exceptionSource = stackParts[1];
                }
            }

            if (!string.IsNullOrWhiteSpace(exceptionSource))
            {
                exceptionSource = Regex.Replace(exceptionSource, @"\(.*\)", "").Trim();
            }
            else
            {
                exceptionSource = "?";
            }

            return exceptionSource;
        }

        public static MessageCode FormatMessageCode(MessageCode messageCode, Exception ex)
        {
            // we don't use messageCode.AddPar() here, because we don't want MessageParameters to leak to the FE in this case

            string originalMessage = messageCode.Message
                .Replace("{", "")
                .Replace("}", "")
                .Trim(' ', '.', ':');

            string message = string.Format("{0}: {1} ({2} in {3})", originalMessage, GetMessage(ex), ex.GetType().ToString(), GetSource(ex));

            return new MessageCode(messageCode.Code, message, messageCode.MessageType);
        }
    }
}