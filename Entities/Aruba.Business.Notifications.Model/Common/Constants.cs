using System.Text.RegularExpressions;

namespace Aruba.Business.Notifications.Model.Common
{
    public static class ServiceTypeCodes
    {
        public static readonly string COMMON = "_COMMON_";
        public static readonly string NotificationsV2 = "NotificationsV2";
    }

    public static class NotificationLanguagesConstants
    {
        public const int DefaultLanguageId = 1;
    }

    public static class Topics
    {
        public const string NotificationsV2 = "NotificationsV2";
    }

    public static class RecipientTypes
    {
        public const string TYPE_TOKEN = "Token";
        public const string TYPE_TOPIC = "Topic";
    }

    public static class NotificationsRegexes
    {
        public static readonly Regex ParametersRegex =
                new Regex(@"@([\w+\.A-Z0-9_]+)(:(NOENCODE|""(?:(?:(?=\\)\\(?:[""\\\/bfnrt]|u[0-9a-fA-F]{4}))|[^""\\\0-\x1F\x7F]+)*""))?@");
    }
}
