using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Common.XMLUtils;
using DTO = Aruba.Business.DTO;

namespace Aruba.Interfaces.Cloud.XMLParameters
{
    /// <summary>
    /// Serialized like:
    ///     <AbuseNotaCollection>
    ///         <Items>   
    ///             <AbuseNota>
    ///                 <IDNota>1</IDNota>
    ///                 <IDSegnalazione>1</IDSegnalazione>
    ///                 <Nota>Asd asd asd...</Nota>
    ///                 <Operatore>Danilo</Operatore>
    ///                 <DataCancellazione>2018-03-05T11:04:00.000</DataCancellazione>
    ///             </AbuseNota>
    ///             ...
    ///             ...
    ///             ...
    ///         </Items>
    ///     </AbuseNotaCollection>
    /// </summary>
    public class AbuseNotaCollection : XMLParametersCollectionBase<DTO.AbuseNota>
    {

    }
}
