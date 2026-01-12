using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Notifications.Model.XMLParameters
{
    /// <summary>
    /// Serialized like:
    ///     <NotificationSendersCollection>
    ///         <Items>
    ///             <NotificationSender>
    ///                 <ProviderTypeID>0</ProviderTypeID>
    ///                 <Sender>test@example.com</Sender>
    ///             </NotificationSender>
    ///             <NotificationSender>
    ///             ...
    ///             ...
    ///             ...
    ///         </Items>
    ///     </NotificationSendersCollection>
    /// </summary>
    public class NotificationSendersCollection : XMLParametersCollectionBase<NotificationSender>
    {
    }

    public class NotificationSender
    {
        public int ProviderTypeID { get; set; }
        public string Sender { get; set; }
        public int LanguageID { get; set; }
    }
}
