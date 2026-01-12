using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Interfaces.Notifications.Model.Extensions
{
    public static class XMLParameterMappingExtensions
    {
        public static XMLParameters.Parameter ToXMLParameter(this DTO.Parameter parameter)
        {
            return new XMLParameters.Parameter
            {
                ParameterName = parameter.ParameterName,
                ParameterTypeID = parameter.ParameterTypeID,
                IsMandatory = parameter.IsMandatory,
                ToObfuscate = parameter.ToObfuscate,
                Note = parameter.Note
            };
        }

        public static XMLParameters.ParametersCollection ToXMLParameter(this List<DTO.Parameter> parameters)
        {
            var result = new XMLParameters.ParametersCollection();
            if (parameters != null)
                result.Items = parameters.Select(p => p.ToXMLParameter()).ToList();
            return result;
        }

        public static XMLParameters.UsedParameter ToXMLParameter(this DTO.UsedParameter parameter)
        {
            return new XMLParameters.UsedParameter
            {
                ParameterName = parameter.ParameterName,
                ParameterTypeID = parameter.ParameterTypeID
            };
        }

        public static XMLParameters.UsedParametersCollection ToXMLParameter(this List<DTO.UsedParameter> parameters)
        {
            var result = new XMLParameters.UsedParametersCollection();
            if (parameters != null)
                result.Items = parameters.Select(p => p.ToXMLParameter()).ToList();
            return result;
        }

        public static XMLParameters.EventParameter ToXMLParameter(this DTO.SendNotificationParameter parameter)
        {
            return new XMLParameters.EventParameter
            {
                ParameterName = parameter.ParameterName,
                ParameterValue = parameter.ParameterValue
            };
        }

        public static XMLParameters.EventParametersCollection ToXMLParameter(this List<DTO.SendNotificationParameter> parameters)
        {
            var result = new XMLParameters.EventParametersCollection();
            if (parameters != null)
                result.Items = parameters.Select(p => p.ToXMLParameter()).ToList();
            return result;
        }

        public static XMLParameters.ServiceTypeProvider ToXMLParameter(this DTO.ServiceTypeProvider serviceTypeProvider)
        {
            return new XMLParameters.ServiceTypeProvider
            {
                ProviderID = serviceTypeProvider.ProviderID,
                Sender = serviceTypeProvider.Sender,
                ServiceTypeProviderSenders = serviceTypeProvider.ServiceTypeProviderSenders.Select(a => new XMLParameters.ServiceTypeProviderSender()
                {
                    ServiceTypeProviderID = a.ServiceTypeProviderID,
                    LanguageID = a.LanguageID,
                    Sender = a.Sender
                }).ToList()
            };
        }

        public static XMLParameters.DeliveryProvidersCollection ToXMLParameter(this List<DTO.ServiceTypeProvider> serviceTypeProviders)
        {
            var result = new XMLParameters.DeliveryProvidersCollection();
            if(serviceTypeProviders != null)
                result.Items = serviceTypeProviders.Select(p => p.ToXMLParameter()).ToList();
            return result;
        }

        // TODO: List<string> too generic a type to be an extension method's target
        public static XMLParameters.AttachmentsCollection ToXMLParameter(this List<string> attachments)
        {
            var result = new XMLParameters.AttachmentsCollection();
            if (attachments != null)
                result.Items = attachments.Select(p => new XMLParameters.Attachment { Path = p }).ToList();
            return result;
        }

        public static XMLParameters.NotificationSender ToXMLParameter(this DTO.NotificationSender notificationSender)
        {
            return new XMLParameters.NotificationSender
            {
                ProviderTypeID = notificationSender.ProviderTypeID,
                Sender = notificationSender.Sender,
                LanguageID = notificationSender.LanguageID
            };
        }

        public static XMLParameters.NotificationSendersCollection ToXMLParameter(this List<DTO.NotificationSender> notificationSenders)
        {
            var result = new XMLParameters.NotificationSendersCollection();
            if (notificationSenders != null)
                result.Items = notificationSenders.Select(p => p.ToXMLParameter()).ToList();
            return result;
        }

        public static XMLParameters.GuidCollection ToXMLParameter(this List<Guid> guids)
        {
            var result = new XMLParameters.GuidCollection();
            if (guids != null)
                result.Items = guids.Select(g => g).ToList();
            return result;
        } 
        
        public static List<RM.UpdatedRelease> ToListOfUpdatedReleases(this ObjectParameter o)
        {
            var rels = XMLHelper.ParseXml<XMLParameters.ActiveReleasesCollection>((string)o.Value);
            return rels.Items.Select(r => new RM.UpdatedRelease
            {
                CreatedBy = r.CreatedBy,
                ReleaseName = r.ReleaseName
            }).ToList();
        }
    }
}
