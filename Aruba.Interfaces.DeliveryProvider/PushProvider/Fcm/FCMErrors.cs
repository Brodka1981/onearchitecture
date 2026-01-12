using Aruba.Interfaces.DeliveryProvider.Entities;
using System.Linq;

namespace Aruba.Interfaces.DeliveryProvider.PushProvider
{
    public sealed class FCMError : DeliveryProviderError
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public string Status { get; set; }

        /* public string PrettyPrint()
         {
             var sb = new StringBuilder();
             switch (Status)
             {
                 case "INVALID_ARGUMENT":
                     sb.AppendLine("INVALID_ARGUMENT - Request parameters were invalid:");
                     break;

                 case "UNREGISTERED":
                     sb.AppendLine("UNREGISTERED - App instance was unregistered from FCM. This usually means that the token used is no longer valid and a new one must be used.");
                     break;

                 case "SENDER_ID_MISMATCH":
                     sb.AppendLine("SENDER_ID_MISMATCH - The authenticated sender ID is different from the sender ID for the registration token.");
                     break;

                 case "QUOTA_EXCEEDED":
                     sb.AppendLine("QUOTA_EXCEEDED - Sending limit exceeded for the message target");
                     break;

                 case "APNS_AUTH_ERROR":
                     sb.AppendLine("APNS_AUTH_ERROR - APNs certificate or auth key was invalid or missing.");
                     break;

                 case "UNAVAILABLE":
                     sb.AppendLine("UNAVAILABLE - The server is overloaded.");
                     break;

                 case "INTERNAL":
                     sb.AppendLine("INTERNAL - An unknown internal error occurred.");
                     break;

                 default:
                     sb.AppendLine($"{Status} - {Message}");
                     break;
             }

             if (Details != null)
             {
                 foreach (var detail in Details)
                 {
                     sb.AppendLine(detail.PrettyPrint());
                 }
             }

             return sb.ToString();
         }*/
    }

    public sealed class FCMError_BadRequest_Fields : DeliveryProviderError
    {
        public string Field { get; set; }
        public string Description { get; set; }
    }

    public sealed class FCMError_Generic : DeliveryProviderError
    {
        public string ErrorCode { get; set; }
    }

    public static class FCMErrorExtensions
    {
        public static bool IsUnregisteredTokenError(this FCMError fcmError)
        {
            if (fcmError == null || fcmError.InnerErrors == null)
                return false;

            var isUnregisteredError = 
                fcmError
                    .InnerErrors
                    .OfType<FCMError_Generic>()
                    .Any(e => e.ErrorCode == "UNREGISTERED");

            var isInvalidToken =
                fcmError.InnerErrors.OfType<FCMError_Generic>().Any(e => e.ErrorCode == "INVALID_ARGUMENT") &&
                fcmError.InnerErrors.OfType<FCMError_BadRequest_Fields>().Any(e => e.Field == "message.token" && 
                    (e.Description == "Invalid registration token" || e.Description == "The registration token is not a valid FCM registration token"));

            return isUnregisteredError || isInvalidToken;
        }
    }
}
