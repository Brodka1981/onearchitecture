using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Linq;
using System.Reflection;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Common
{
    public class SoapPayloadSerializer
    {
        private static readonly MethodInfo createXmlSerializerOperationFormatterMethod = typeof(XmlSerializerOperationBehavior).GetMethod("CreateFormatter", BindingFlags.Instance | BindingFlags.NonPublic);

        private readonly object xmlSerializerOperationFormatter;

        public static SoapPayloadSerializer ForOperation(Type operationContractType, string operationName)
        {
            if (operationContractType == null) throw new ArgumentNullException(nameof(operationContractType));

            ContractDescription contract = ContractDescription.GetContract(operationContractType);
            OperationDescription operation = contract.Operations
                .FirstOrDefault(op => string.IsNullOrWhiteSpace(operationName) || string.Equals(op.Name, operationName, StringComparison.InvariantCultureIgnoreCase));

            if (operation == null)
            {
                throw new ArgumentException($"Unable to find operation {operationName} on contract {operationContractType.FullName}");
            }

            return new SoapPayloadSerializer(operation);
        }

        public SoapPayloadSerializer(OperationDescription operation)
        {
            if (operation == null) throw new ArgumentNullException(nameof(operation));

            xmlSerializerOperationFormatter = createXmlSerializerOperationFormatterMethod.Invoke(new XmlSerializerOperationBehavior(operation), null);
        }

        public string SerializeRequestToXml(object request)
        {
            if (request == null) return null;

            string result;
            try
            {
                var serializedRequest = ((IClientMessageFormatter)xmlSerializerOperationFormatter).SerializeRequest(MessageVersion.Soap11, new[] { request }).ToString();

                result = XElement.Parse(serializedRequest).ToString(SaveOptions.DisableFormatting);
            }
            catch
            {
                result = null;
            }

            return result;
        }

        public string SerializeResponseToXml(object response)
        {
            if (response == null) return null;

            string result;
            try
            {
                var serializedResponse = ((IDispatchMessageFormatter)xmlSerializerOperationFormatter).SerializeReply(MessageVersion.Soap11, new object[0], response).ToString();

                result = XElement.Parse(serializedResponse).ToString(SaveOptions.DisableFormatting);
            }
            catch
            {
                result = null;
            }

            return result;
        }

        public string SerializePayloadToJson(object payload)
        {
            if (payload == null) return null;

            var settings = new JsonSerializerSettings
            {
                ContractResolver = new SoapPayloadJsonSerializationContractResolver()
            };

            string result;
            try
            {
                result = JsonConvert.SerializeObject(payload, settings);
            }
            catch
            {
                result = null;
            }

            return result;
        }
    }

    class SoapPayloadJsonSerializationContractResolver : DefaultContractResolver
    {
        protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
        {
            JsonProperty property = base.CreateProperty(member, memberSerialization);

            if (member != null)
            {
                if (IsIgnored(member))
                {
                    property.ShouldSerialize = i => false;
                    property.Ignored = true;
                }
                else
                {
                    property.Order = GetOrder(member) ?? -1;
                }
            }

            return property;
        }

        private bool IsIgnored(MemberInfo member)
        {
            bool result;

            try
            {
                result = member.GetCustomAttribute(typeof(XmlIgnoreAttribute), false) != null;
            }
            catch
            {
                result = false;
            }

            return result;
        }

        private int? GetOrder(MemberInfo member)
        {
            int? result = null;

            try
            {
                var xmlElement = member.GetCustomAttribute(typeof(XmlElementAttribute), false) as XmlElementAttribute;
                if (xmlElement != null && xmlElement.Order >= 0)
                {
                    result = xmlElement.Order;
                }
            }
            catch
            {
                result = null;
            }

            return result;
        }
    }
}