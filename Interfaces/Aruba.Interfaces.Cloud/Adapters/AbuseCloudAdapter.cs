using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Interfaces.Cloud.Adapters
{
    public static class AbuseCloudAdapter
    {
        public static DTO.AbuseCloud ToDTO(this ReadModel.AbuseCloudModel source)
        {
            return new DTO.AbuseCloud()
            {
                DataInvioMailAbuso = source.DataInvioMailAbuso,
                //DataInvioMailDettagliAbuso = source.DataInvioMailDettagliAbuso,
                DataRispostaAbuso = source.DataRispostaAbuso,
                //DataRispostaDettagliAbuso = source.DataRispostaDettagliAbuso,
                Dettaglio = source.Dettaglio,
                AskmeTicketID = source.AskmeTicketID,
                Emergency = source.Emergency,
                IDLogin = source.IDLogin,
                IDSegnalazione = source.IDSegnalazione,
                IDStatoCloud = source.IDStatoCloud,
                IDTipoAttacco = source.IDTipoAttacco,
                Operatore = source.Operatore,
                UserID = source.UserID,
                Username = source.Username,
                Login = source.Login,
                IDStatoSegnalazione = source.IDStatoSegnalazione,
                IDTipoSegnalazione = source.IDTipoSegnalazione,
                OrderId = source.OrderId
            };
        }
    }
}
