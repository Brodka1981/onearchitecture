using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.Notifications.Model.Common;
using Aruba.Business.Notifications.Model.DeliveryProvider;

namespace Aruba.Interfaces.Notifications.Model.XMLParameters
{
    /// <summary>
    /// Serialized like:
    ///     <DeliveryAddressesCollection>
    ///         <Items>
    ///             <DeliveryAddress>
    ///                 <AddressType>Mail</AddressType>
    ///                 <Address>test@example.com</Address>
    ///             </DeliveryAddress>
    ///             <DeliveryAddress>
    ///             ...
    ///             ...
    ///             ...
    ///         </Items>
    ///     </DeliveryAddressesCollection>
    /// </summary>
    public class DeliveryAddressesCollection : XMLParametersCollectionBase<DeliveryAddress>
    {
        public DeliveryAddressesCollection()
        { }
    }

    public class DeliveryAddress
    {
        public const string ADDRESSTYPE_MAIL = "MAIL";
        public const string ADDRESSTYPE_PHONE = "PHONE";
        public const string ADDRESSTYPE_PUSHTO_USER = "PUSHTO-USER";
        public const string ADDRESSTYPE_PUSHTO_TOPIC = "PUSHTO-TOPIC";

        public string AddressType { get; set; }
        public string Address { get; set; }


        public DeliveryAddress() { }

        public DeliveryAddress(string address, string addressType)
        {
            Address = address;
            switch (addressType)
            {
                case RecipientTypes.TYPE_TOKEN:
                    AddressType = ADDRESSTYPE_PUSHTO_USER;
                    break;

                case RecipientTypes.TYPE_TOPIC:
                    AddressType = ADDRESSTYPE_PUSHTO_TOPIC;
                    break;
                    
                default:
                    AddressType = addressType;
                    break;
            }
        }

        public DeliveryChannels GetDeliveryChannel()
        {
            switch (AddressType.ToUpperInvariant())
            {
                case ADDRESSTYPE_MAIL:
                    return DeliveryChannels.Email;

                case ADDRESSTYPE_PHONE:
                    return DeliveryChannels.SMS;

                case ADDRESSTYPE_PUSHTO_USER:
                case ADDRESSTYPE_PUSHTO_TOPIC:
                    return DeliveryChannels.Push;

                default:
                    throw new NotSupportedException("Specified AddressType is not supported");
            }
        }
    }
}
