using System;

namespace Aruba.WebApi.Client.Notifications
{
    public enum AddressTypes
    {
        Mail,
        Phone,
        PushTo_User
    }

    public class Recipient
    {
        public string AddressType { get; private set; }
        public string Address { get; private set; }


        public Recipient(string address, AddressTypes addressType)
        {
            Address = address;

            switch (addressType)
            {
                case AddressTypes.Mail: AddressType = "Mail"; break;
                case AddressTypes.Phone: AddressType = "Phone"; break;
                case AddressTypes.PushTo_User: AddressType = "PushTo-User"; break;
                default: throw new NotSupportedException("Specified AddressType is not supported");
            }
        }
    }
}
