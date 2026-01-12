using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Notifications.Model.XMLParameters
{
    /// <summary>
    /// Serialized like:
    ///     <ParametersCollection>
    ///         <Items>
    ///             <Parameter>
    ///                 <ParameterName>Username</ParameterName>
    ///                 <ParameterTypeID>2</ParameterTypeID>
    ///                 <IsMandatory>true</IsMandatory>
    ///                 <ToObfuscate>false</ToObfuscate>
    ///             </Parameter>
    ///             <Parameter>
    ///             ...
    ///             ...
    ///             ...
    ///         </Items>
    ///     </ParametersCollection>
    /// </summary>
    public class ParametersCollection : XMLParametersCollectionBase<Parameter>
    {
    }

    public class Parameter
    {
        public string ParameterName { get; set; }
        public int ParameterTypeID { get; set; }
        public bool IsMandatory { get; set; }
        public bool ToObfuscate { get; set; }
        public string Note { get; set; }
    }
}
