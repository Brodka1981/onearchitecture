using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Common.XMLUtils;

namespace Aruba.Interfaces.Cloud.XMLParameters
{
    /// <summary>
    /// Serialized like:
    ///     <AbuseIPAddressCollection>
    ///         <Items>
    ///             <AbuseIPAddress>
    ///                 <IDIp>1</IDIp>
    ///                 <IDSegnalazione>1</IDSegnalazione>
    ///                 <IPAddress>127.0.0.1</IPAddress>
    ///                 <VMUniqueName>ASD</VMUniqueName>
    ///                 <DataCenter>1</DataCenter>
    ///                 <DataDisconnessione>2018-03-05T11:04:00.000</DataDisconnessione>
    ///                 <DataModifica>2018-03-05T11:04:00.000</DataModifica>
    ///                 <DataCreazione>2018-03-05T11:04:00.000</DataCreazione>
    ///             </AbuseIPAddress>
    ///             ...
    ///             ...
    ///             ...
    ///         </Items>
    ///     </AbuseIPAddressCollection>
    /// </summary>
    public class AbuseIPAddressCollection : XMLParametersCollectionBase<DTO.AbuseIPAddress>
    {

    }
}
