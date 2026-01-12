using Aruba.MessageBrokerSystem.Entities;
using System.Text.RegularExpressions;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;

namespace Aruba.WebApi.Notifications.Controllers.Notifications.Validators
{
    public class ResourceValidator
    {
        public static void ValidateResourceName(string resourceName)
        {
            var validNameRegex = @"^[a-zA-Z0-9._-]*$";
            if (string.IsNullOrWhiteSpace(resourceName) || resourceName.Length > 50 || !Regex.IsMatch(resourceName, validNameRegex))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_RESOURCE_NAME);
        }
    }
}