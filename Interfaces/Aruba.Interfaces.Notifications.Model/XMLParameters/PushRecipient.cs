using Aruba.Business.Notifications.Model.Common;
using System;
using System.Xml.Serialization;

namespace Aruba.Interfaces.Notifications.Model.XMLParameters
{
    [XmlRoot(ElementName = "Recipient")]
    public sealed class PushRecipient
    {
        private string _type;

        public string Type
        {
            get { return _type; }
            set
            {
                if (value == null ||
                    !(value.Equals(RecipientTypes.TYPE_TOKEN, StringComparison.InvariantCultureIgnoreCase) || 
                        value.Equals(RecipientTypes.TYPE_TOPIC, StringComparison.InvariantCultureIgnoreCase)))
                    throw new ArgumentOutOfRangeException(nameof(Type));

                _type = value;
            }
        }

        public string Value { get; set; }
        public string Provider { get; set; }

        PushRecipient() //XML Deserializer ctor
        { }

        public PushRecipient(string type, string value)
        {
            Type = type;
            Value = value;
        }

        public bool IsTopic()
        {
            return Type.Equals(RecipientTypes.TYPE_TOPIC,
                StringComparison.InvariantCultureIgnoreCase);
        }
    }
}
