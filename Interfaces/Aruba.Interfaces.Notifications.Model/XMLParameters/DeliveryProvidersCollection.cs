using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Notifications.Model.XMLParameters
{
    /// <summary>
    /// Serialized like:
    ///     <DeliveryProvidersCollection>
    ///         <Items>
    ///             <ServiceTypeProvider>
    ///                 <ProviderID>0</ProviderID>
    ///                 <Sender>test@example.com</Sender>
    ///             </ServiceTypeProvider>
    ///             <ServiceTypeProvider>
    ///             ...
    ///             ...
    ///             ...
    ///         </Items>
    ///     </DeliveryProvidersCollection>
    /// </summary>
    public class DeliveryProvidersCollection : XMLParametersCollectionBase<ServiceTypeProvider>
    {
    }

    public class ServiceTypeProvider
    {
        public int ProviderID { get; set; }
        public string Sender { get; set; }
        public List<ServiceTypeProviderSender> ServiceTypeProviderSenders { get; set; }
    }

    public class ServiceTypeProviderSender
    {
        public int ServiceTypeProviderID { get; set; }
        public int LanguageID { get; set; }
        public string Sender { get; set; }
    }
}
