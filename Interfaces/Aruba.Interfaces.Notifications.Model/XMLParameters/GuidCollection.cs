using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Notifications.Model.XMLParameters
{
    /// <summary>
    /// Serialized like:
    ///     <GuidCollection>
    ///         <Items>
    ///             <guid>fcbd7e00-9554-4bd7-832c-f76abaa25b92</guid>
    ///             ...
    ///             ...
    ///             ...
    ///         </Items>
    ///     </GuidCollection>
    /// </summary>
    public class GuidCollection : XMLParametersCollectionBase<Guid>
    {
    }
}
