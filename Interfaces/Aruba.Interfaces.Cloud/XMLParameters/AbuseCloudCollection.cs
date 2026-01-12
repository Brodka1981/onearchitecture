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
    ///     <AbuseCloudCollection>
    ///         <Items>
    ///             <AbuseCloud>
    ///                 <IDSegnalazione>1</IDSegnalazione>
    ///                 <Login>123456@aruba.it</Login>
    ///                 <IDLogin>2</IDLogin>
    ///                 <Username>ARU-1001</Username>
    ///                 <UserID>3</UserID>
    ///                 <Emergency>0</Emergency>
    ///                 <IDStatoCloud>2</IDStatoCloud>
    ///                 <IDStatoSegnalazione>1</IDStatoSegnalazione>
    ///                 <IDTipoAttacco>1</IDTipoAttacco>
    ///                 <DataInvioMailAbuso>2018-03-05T11:04:00.000</DataInvioMailAbuso>
    ///                 <DataRispostaAbuso>2018-03-05T11:04:00.000</DataRispostaAbuso>
    ///                 <DataInvioMailDettagliAbuso>2018-03-05T11:04:00.000</DataInvioMailDettagliAbuso>
    ///                 <DataRispostaDettagliAbuso>2018-03-05T11:04:00.000</DataRispostaDettagliAbuso>
    ///                 <Operatore>Danilo</Operatore>
    ///                 <Ips>
    ///                     <AbuseIPAddress>
    ///                         <IDIp>1</IDIp>
    ///                         <IDSegnalazione>1</IDSegnalazione>
    ///                         <IPAddress>127.0.0.1</IPAddress>
    ///                         <VMUniqueName>ASD</VMUniqueName>
    ///                         <DataCenter>1</DataCenter>
    ///                         <DataDisconnessione>2018-03-05T11:04:00.000</DataDisconnessione>
    ///                         <DataModifica>2018-03-05T11:04:00.000</DataModifica>
    ///                         <DataCreazione>2018-03-05T11:04:00.000</DataCreazione>
    ///                     </AbuseIPAddress>
    ///                     ...
    ///                 </Ips>
    ///                 <Note>
    ///                     <AbuseNota>
    ///                         <IDNota>1</IDNota>
    ///                         <IDSegnalazione>1</IDSegnalazione>
    ///                         <Nota>Asd asd asd...</Nota>
    ///                         <Operatore>Danilo</Operatore>
    ///                         <DataCancellazione>2018-03-05T11:04:00.000</DataCancellazione>
    ///                     </AbuseNota>
    ///                     ...
    ///                 </Note>
    ///                 <Dettaglio>Asd Asd Asd Asd...</Dettaglio>
    ///             </AbuseCloud>
    ///             ...
    ///             ...
    ///             ...
    ///         </Items>
    ///     </AbuseCloudCollection>
    /// </summary>
    public class AbuseCloudCollection : XMLParametersCollectionBase<DTO.AbuseCloud> 
    {

    }
}
