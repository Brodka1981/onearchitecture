using System.Collections.Generic;
using System.Linq;
using Aruba.Business.Notifications.Model.DTO;

namespace Aruba.Interfaces.Notifications.Model.XMLParameters
{
    /// <summary>
    /// Serialized like:
    ///     <EventParametersCollection>
    ///         <Items>
    ///             <EventParameter>
    ///                 <ParameterName>USERNAME</ParameterName>
    ///                 <ParameterValue>Utente 1</ParameterValue>
    ///             </EventParameter>
    ///             <EventParameter>
    ///             ...
    ///             ...
    ///             ...
    ///         </Items>
    ///     </EventParametersCollection>
    /// </summary>
    public class EventParametersCollection : XMLParametersCollectionBase<EventParameter>
    {
    }

    public class EventParameter
    {
        public string ParameterName { get; set; }
        public string ParameterValue { get; set; }
    }
}
