using System;
using System.Text.RegularExpressions;

namespace Aruba.Workflow.Operator.CommercialContract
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
        public static string GetMessage(MessageBrokerSystem.Entities.WorkflowOperationException error)
        {
            string message = "";
            if (error != null && !string.IsNullOrWhiteSpace(error.Message))
            {
                string originalMessage = string.Format("[Message]: {0}, [Source]: {1}, [Stack]: {2}", error.Message, error.Source, error.StackTrace);
                string innerExceptionMessage = string.Format("[InnerException Message]: {0}, [InnerException Source]: {1}, [InnerException Stack]: {2}",
                        error.InnerException != null ? error.InnerException.Message : null,
                        error.InnerException != null ? error.InnerException.Source : null,
                        error.InnerException != null ? error.InnerException.StackTrace : null);

                message = error.InnerException != null ? string.Format("{0}, {1}", originalMessage, innerExceptionMessage) : originalMessage;
            }
            return message;
        }
        public static string ExtractCloudComputingServiceExceptionMessage(string exceptionMessage)
        {
            const string ExceptionText = "Exception: ";
            const string DoubleNewLineText = "\n\n";

            string message = "";

            if (!string.IsNullOrWhiteSpace(exceptionMessage))
            {
                int lastIndexOfExceptionText = exceptionMessage.LastIndexOf(ExceptionText);
                int startIndex = lastIndexOfExceptionText == -1 ? 0 : lastIndexOfExceptionText + ExceptionText.Length;

                int indexOfDoubleNewLineText = exceptionMessage.IndexOf(DoubleNewLineText);
                if (indexOfDoubleNewLineText == -1)
                {
                    message = exceptionMessage.Substring(startIndex).Replace("\n", "");
                }
                else
                {
                    int length = indexOfDoubleNewLineText - (lastIndexOfExceptionText == -1 ? 0 : lastIndexOfExceptionText + ExceptionText.Length);

                    message = exceptionMessage.Substring(startIndex, length).Replace("\n", "");
                }
            }

            return message;
        }
    }
}