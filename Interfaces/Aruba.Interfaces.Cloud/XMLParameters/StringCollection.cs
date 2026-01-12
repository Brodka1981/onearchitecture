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
    ///     <StringCollection>
    ///         <Items>
    ///             <string>127.0.0.1</string>
    ///             ...
    ///             ...
    ///             ...
    ///         </Items>
    ///     </StringCollection>
    /// </summary>
    public class StringCollection : XMLParametersCollectionBase<string>
    {
    }   
}
