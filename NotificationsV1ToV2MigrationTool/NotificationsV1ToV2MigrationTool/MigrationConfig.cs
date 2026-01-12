using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using static NotificationsV1ToV2MigrationTool.ConsoleLogging;

namespace NotificationsV1ToV2MigrationTool
{
    static class MigrationConfig
    {
        public sealed class ServiceNotificationTypeCodeTuple
        {
            public string ServiceTypeCode { get; set; }
            public string NotificationTypeCode { get; set; }
        }

        #region Config nodes
        sealed class RootNote
        {
            public bool DeleteNotificationV1Data { get; set; }
            public MappingNode[] Mappings { get; set; }
        }
        sealed class MappingNode
        {
            public NotificationV1Node NotificationV1 { get; set; }
            public NotificationV2Node NotificationV2 { get; set; }
        }
        public sealed class NotificationV1Node
        {
            public int? ServiceTypeId { get; set; }
            public int NotificationTypeId { get; set; }
        }
        sealed class NotificationV2Node
        {
            public string ServiceTypeCode { get; set; }
            public string NotificationTypeCode { get; set; }
        }
        #endregion

        static string ConfigFileName = "migration_config.json";

        static readonly RootNote Config;

        public static bool DeleteNotificationV1Data { get { return Config.DeleteNotificationV1Data; } }

        static MigrationConfig()
        {
            try
            {
                using (var fs = File.OpenRead(ConfigFileName))
                using (var sr = new StreamReader(fs))
                {
                    var json = sr.ReadToEnd();
                    Config = JsonConvert.DeserializeObject<RootNote>(json);
                }
            }
            catch (Exception ex)
            {
                Error("Problema durante il caricamento del file di configurazione della migrazione!");
                Error(ex.ToString());
                throw;
            }
        }

        public static ServiceNotificationTypeCodeTuple GetServiceAndNotificationTypeCode(int? serviceTypeId,
            int notificationTypeId)
        {
            var mapping =
                Config.Mappings.Single(mn => (mn.NotificationV1.ServiceTypeId == null || mn.NotificationV1.ServiceTypeId == serviceTypeId) && 
                                                mn.NotificationV1.NotificationTypeId == notificationTypeId);

            return new ServiceNotificationTypeCodeTuple()
            {
                NotificationTypeCode = mapping.NotificationV2.NotificationTypeCode,
                ServiceTypeCode = mapping.NotificationV2.ServiceTypeCode
            };
        }

        public static IEnumerable<NotificationV1Node> GetAllServiceTypeNotificationTypeIdsTuple()
        {
            return Config.Mappings.Select(mn => mn.NotificationV1).ToList();
        }
    }
}
