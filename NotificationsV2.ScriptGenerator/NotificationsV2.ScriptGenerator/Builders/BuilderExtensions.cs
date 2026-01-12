using NotificationsV2.ScriptGenerator.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationsV2.ScriptGenerator.Builders
{
    public static class BuilderExtensions
    {
        public static void InsertOrUpdate(this DAL.ServiceType entity, StringBuilder builder)
        {
            Logger.Info("#02_ServiceType# '{0}'", entity.ServiceTypeCode);

            builder.AppendTemplate("02_ServiceType.sql",
                entity.ServiceTypeCode,
                entity.Description);
        }


        public static void InsertOrUpdate(this DAL.NotificationType entity, StringBuilder builder)
        {
            Logger.Info("#03_NotificationType# '{0}'", entity.NotificationTypeCode);

            builder.AppendTemplate("03_NotificationType.sql",
                entity.NotificationTypeCode,
                entity.Description);
        }

        public static void InsertOrUpdate(this DAL.Notification entity, StringBuilder builder)
        {
            Logger.Info("#04_Notification# ST: '{0}' - NT: '{1}'",
                entity.ServiceType.ServiceTypeCode,
                entity.NotificationType.NotificationTypeCode);

            builder.AppendTemplate("04_Notification.sql",
                entity.ServiceType.ServiceTypeCode,
                entity.NotificationType.NotificationTypeCode,
                entity.Description,
                entity.Priority,
                entity.MaxRetries,
                entity.CertificationTypeID);
        }

        public static void InsertOrUpdate(this DAL.NotificationSender entity, StringBuilder builder)
        {
            Logger.Info("#05_NotificationSender# ST: '{0}' - NT: '{1}' - ProviderType: {2}",
                entity.Notification.ServiceType.ServiceTypeCode,
                entity.Notification.NotificationType.NotificationTypeCode,
                entity.ProviderTypeID);

            builder.AppendTemplate("05_NotificationSender.sql",
                entity.Notification.ServiceType.ServiceTypeCode,
                entity.Notification.NotificationType.NotificationTypeCode,
                entity.ProviderTypeID,
                entity.Sender);
        }

        public static void InsertOrUpdate(this DAL.Parameter entity, StringBuilder builder)
        {
            Logger.Info("#06_Parameter# ST: '{0}' - NT: '{1}' - Parameter: '{2}'",
                entity.Notification.ServiceType.ServiceTypeCode,
                entity.Notification.NotificationType.NotificationTypeCode,
                entity.ParameterName);

            builder.AppendTemplate("06_Parameter.sql",
                entity.Notification.ServiceType.ServiceTypeCode,
                entity.Notification.NotificationType.NotificationTypeCode,
                entity.ParameterName,
                entity.ParameterTypeID,
                entity.IsMandatory,
                entity.ToObfuscate,
                entity.Note);
        }

        public static void InsertOrUpdate(this DAL.NotificationTemplate entity, StringBuilder builder)
        {
            Logger.Info("#07_NotificationTemplate# ST: '{0}' - NT: '{1}' - Language: {2} - Channel: {3}",
                entity.Notification.ServiceType.ServiceTypeCode,
                entity.Notification.NotificationType.NotificationTypeCode,
                entity.LanguageID,
                entity.ChannelID);

            //Template
            builder.AppendTemplate("07_NotificationTemplate.sql",
                entity.Notification.ServiceType.ServiceTypeCode,
                entity.Notification.NotificationType.NotificationTypeCode,
                entity.LanguageID,
                entity.ChannelID,
                entity.FormatID,
                entity.TemplateTitle,
                entity.TemplateContent,
                entity.Note);



            //Attachment: delete Attachments variable
            Logger.Info("07b_DeleteAttachmentsVariable");
            builder.AppendTemplate("07b_DeleteAttachmentsVariable.sql",
                entity.Notification.ServiceType.ServiceTypeCode,
                entity.Notification.NotificationType.NotificationTypeCode,
                entity.LanguageID,
                entity.ChannelID);



            //Add Attachment to variable
            foreach (var attach in entity.NotificationTemplateAttachments)
            {
                Logger.Info("07c_AddAttachmentsToVariable: '{0}'", attach.AttachmentPath);
                builder.AppendTemplate("07c_AddAttachmentsToVariable.sql", attach.AttachmentPath);
            }


            
            //Apply Attachments from variable
            Logger.Info("07d_ApplyAttachments");
            builder.AppendTemplate("07d_ApplyAttachments.sql",
                entity.LanguageID,
                entity.ChannelID);




            //UsedParameters: delete
            Logger.Info("07e_DeleteUsedParameters");
            builder.AppendTemplate("07e_DeleteUsedParameters.sql",
                entity.Notification.ServiceType.ServiceTypeCode,
                entity.Notification.NotificationType.NotificationTypeCode,
                entity.LanguageID,
                entity.ChannelID);




            Logger.Info("07f_InsertUsedParameter");

            //UsedParameters: insert
            foreach (var usedPar in entity.UsedParameters)
            {
                if (!entity.Notification.Parameters.Any(p => p.ParameterName == usedPar.ParameterName))
                {
                    throw new ApplicationException(string.Format("Cannot find the Parameter '{0}'. NotificationID: {1} LanguageID: {2} ChannelID: {3}",
                        usedPar.ParameterName, entity.NotificationID, entity.LanguageID, entity.ChannelID));
                }

                Logger.Info("07f_InsertUsedParameter: '{0}'", usedPar.ParameterName);
                builder.AppendTemplate("07f_InsertUsedParameter.sql", entity.LanguageID, entity.ChannelID, usedPar.ParameterName, usedPar.ParameterTypeID);
            }


            //UsedResources: delete
            Logger.Info("07g_DeleteUsedResources");
            builder.AppendTemplate("07g_DeleteUsedResources.sql",
                entity.Notification.ServiceType.ServiceTypeCode,
                entity.Notification.NotificationType.NotificationTypeCode,
                entity.LanguageID,
                entity.ChannelID);

            //UsedResources: insert
            foreach (var usedRes in entity.UsedResources)
            {
                Logger.Info("07h_InsertUsedResource: '{0}'", usedRes.ResourceName);
                builder.AppendTemplate("07h_InsertUsedResource.sql", entity.LanguageID, entity.ChannelID, usedRes.ResourceName);
            }


            //Insert Template in History
            Logger.Info("07i_HistoryInsert");
            builder.AppendTemplate("07i_HistoryInsert.sql", entity.LanguageID, entity.ChannelID);
        }

        public static void InsertOrUpdate(this DAL.Resource entity, StringBuilder builder)
        {
            Logger.Info("#08_Resource# '{0}'", entity.ResourceName);

            builder.AppendTemplate("08_Resource.sql",
                entity.ResourceName,
                entity.ResourceUrl);
        }

        public static void InsertOrUpdate(this DAL.Release entity, StringBuilder builder)
        {
            Logger.Info("#09_Release# '{0}'", entity.ReleaseName);

            builder.AppendTemplate("09_Release.sql",
                entity.ReleaseName,
                entity.ReleaseNumber,
                entity.Description,
                entity.TestQueue,
                entity.ExternalUrl);

            foreach (var releaseNotification in entity.ReleaseNotifications)
            {
                Logger.Info("09b_AddReleaseNotificationToVar - ST: '{0}' - NT: '{1}'", releaseNotification.ServiceTypeCode, releaseNotification.NotificationTypeCode);
                builder.AppendTemplate("09b_AddReleaseNotificationToVar.sql", releaseNotification.ServiceTypeCode, releaseNotification.NotificationTypeCode);
            }

            Logger.Info("09c_ApplyReleaseNotifications");
            builder.AppendTemplate("09c_ApplyReleaseNotifications.sql");
        }


        public static void AppendTemplateContent(this StringBuilder builder, string templateContent, params object[] parameters)
        {
            var parsed = parameters.Select(p => p.ToSql()).ToArray();
            builder.AppendFormat(templateContent, parsed);
        }

        public static void AppendTemplate(this StringBuilder builder, string templateName, params object[] parameters)
        {
            var sql = ResourceHelper.GetTemplate(templateName);
            builder.AppendTemplateContent(sql, parameters);
        }

        public static object ToSql(this object value)
        {
            if (value == null) return "NULL";

            var type = value.GetType();
            if (type == typeof(string))
                return "'" + ((string)value).Replace("'", "''") + "'";
            else if (type == typeof(bool))
                return (bool)value ? "1" : "0";

            return value;
        }
    }
}
