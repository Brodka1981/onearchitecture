using System.Linq;
using DAL = Aruba.Notifications.DAL.Contexts;

namespace Aruba.Interfaces.Notifications.ScriptGenerator.Entities
{
    public static class Mappings
    {
        public static ServiceTypeViewModel ToViewModel(this DAL.ServiceType entity)
        {
            return new ServiceTypeViewModel
            {
                Code = entity.ServiceTypeCode,
                Description = entity.Description
            };
        }

        public static NotificationTypeViewModel ToViewModel(this DAL.NotificationType entity)
        {
            return new NotificationTypeViewModel
            {
                Code = entity.NotificationTypeCode,
                Description = entity.Description
            };
        }

        public static NotificationViewModel ToViewModel(this DAL.Notification notification,
            DAL.ServiceType serviceType, DAL.NotificationType notificationType)
        {
            return new NotificationViewModel
            {
                CertificationTypeID = notification.CertificationTypeID,
                Description = notification.Description,
                MaxRetries = notification.MaxRetries,
                QueueID = notification.QueueID,
                Priority = notification.Priority,
                Senders = notification.NotificationSenders?.Select(s => s.ToViewModel()).ToList(),
                NotificationType = notificationType.ToViewModel(),
                ServiceType = serviceType.ToViewModel(),
                Parameters = notification.Parameters?.Select(p => p.ToViewModel()).ToList()
            };
        }

        public static NotificationSenderViewModel ToViewModel(this DAL.NotificationSender entity)
        {
            return new NotificationSenderViewModel
            {
                ProviderTypeID = entity.ProviderTypeID,
                Sender = entity.Sender,
                LanguageID = entity.LanguageID
            };
        }

        public static ParameterViewModel ToViewModel(this DAL.Parameter entitiy)
        {
            return new ParameterViewModel
            {
                IsMandatory = entitiy.IsMandatory,
                Name = entitiy.ParameterName,
                Note = entitiy.Note,
                ToObfuscate = entitiy.ToObfuscate,
                TypeID = entitiy.ParameterTypeID
            };
        }

        public static MasterTemplateViewModel ToViewModel(this DAL.MasterTemplate entity)
        {
            return new MasterTemplateViewModel
            {
                Content = entity.TemplateContent,
                Description = entity.Description,
                Name = entity.MasterTemplateName,
                Note = entity.Note,
                Resources = entity.MasterTemplateUsedResources?.Select(r => r.ToViewModel()).ToList(),
                Snippets = entity.MasterTemplateUsedSnippets?.Select(s => s.ToViewModel()).ToList()
            };
        }

        public static NotificationTemplateViewModel ToViewModel(this DAL.NotificationTemplate entity)
        {
            return new NotificationTemplateViewModel
            {
                MasterTemplate = entity.MasterTemplate?.ToViewModel(),
                ChannelID = entity.ChannelID,
                Content = entity.TemplateContent,
                FormatID = entity.FormatID,
                LanguageID = entity.LanguageID,
                Note = entity.Note,
                Title = entity.TemplateTitle,
                Attachments = entity.NotificationTemplateAttachments?.Select(a => a.ToViewModel()).ToList(),
                UsedParameters = entity.UsedParameters?.Select(up => up.ToViewModel()).ToList(),
                UsedResources = entity.UsedResources?.Select(ur => ur.ToViewModel()).ToList(),
                UsedSnippets = entity.UsedSnippets?.Select(us => us.ToViewModel()).ToList()
            };
        }

        public static AttachmentViewModel ToViewModel(this DAL.NotificationTemplateAttachment entity)
        {
            return new AttachmentViewModel
            {
                Path = entity.AttachmentPath
            };
        }

        public static ResourceViewModel ToViewModel(this DAL.Resource entity)
        {
            return new ResourceViewModel
            {
                Name = entity.ResourceName,
                Url = entity.ResourceUrl
            };
        }

        public static ResourceViewModel ToViewModel(this DAL.UsedResource entity)
        {
            return new ResourceViewModel
            {
                Name = entity.ResourceName
            };
        }

        public static ResourceViewModel ToViewModel(this DAL.MasterTemplateUsedResource entity)
        {
            return new ResourceViewModel
            {
                Name = entity.ResourceName
            };
        }

        public static SnippetViewModel ToViewModel(this DAL.Snippet entity)
        {
            return new SnippetViewModel
            {
                Content = entity.SnippetContent,
                Description = entity.Description,
                Name = entity.SnippetName,
                Note = entity.Note,
                Parameters = entity.Parameters
            };
        }

        public static SnippetViewModel ToViewModel(this DAL.UsedSnippet entity)
        {
            return new SnippetViewModel
            {
                Name = entity.SnippetName,
                Parameters = entity.Parameters
            };
        }

        public static SnippetViewModel ToViewModel(this DAL.MasterTemplateUsedSnippet entity)
        {
            return new SnippetViewModel
            {
                Name = entity.SnippetName,
                Parameters = entity.Parameters
            };
        }

        public static ParameterViewModel ToViewModel(this DAL.UsedParameter entity)
        {
            return new ParameterViewModel
            {
                Name = entity.ParameterName,
                TypeID = entity.ParameterTypeID
            };
        }

        public static ReleaseViewModel ToViewModel(this DAL.Release entity)
        {
            return new ReleaseViewModel
            {
                Code = entity.ReleaseCode,
                Description = entity.Description,
                ExternalUrl = entity.ExternalUrl,
                Name = entity.ReleaseName,
                ScriptVersion = entity.ScriptVersion + 1,
                ReleaseCreatorUserName = entity.CreatedBy
            };
        }
    }
}
