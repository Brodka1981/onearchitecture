using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Common.XMLUtils;

namespace Aruba.Interfaces.Cloud.XMLParameters
{
    /// <summary>
    /// Serialized like:
    ///     <IntCollection>
    ///         <Items>
    ///             <int>1</int>
    ///             ...
    ///             ...
    ///             ...
    ///         </Items>
    ///     </IntCollection>
    /// </summary>
    public class IntCollection : XMLParametersCollectionBase<int>
    {
    }
}
