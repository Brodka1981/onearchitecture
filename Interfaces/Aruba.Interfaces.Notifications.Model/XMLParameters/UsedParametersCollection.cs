using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Notifications.Model.XMLParameters
{
    /// <summary>
    /// Serialized like:
    ///     <UsedParametersCollection>
    ///         <Items>
    ///             <UsedParameter>
    ///                 <ParameterName>Username</ParameterName>
    ///                 <ParameterTypeID>2</ParameterTypeID>
    ///             </UsedParameter>
    ///             <UsedParameter>
    ///             ...
    ///             ...
    ///             ...
    ///         </Items>
    ///     </UsedParametersCollection>
    /// </summary>
    public class UsedParametersCollection : XMLParametersCollectionBase<UsedParameter>
    {
    }

    public class UsedParameter
    {
        public string ParameterName { get; set; }
        public int ParameterTypeID { get; set; }
    }
}
