using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class AbuseIPAddress
    {
        public int IDIp { get; set; }
        public int IDSegnalazione { get; set; }
        public string IPAddress { get; set; }
        public string VMUniqueName { get; set; }
        public int DataCenter { get; set; }
        public DateTime? DataDisconnessione { get; set; }
        public DateTime? DataModifica { get; set; }
        public DateTime? DataCancellazione { get; set; }
    }

    public class AbuseNota
    {
        public int IDNota { get; set; }
        public int IDSegnalazione { get; set; }
        public string Nota { get; set; }
        public string Operatore { get; set; }
        public DateTime? DataCancellazione { get; set; }
    }

    public class AbuseCloud
    {
        public int? IDSegnalazione { get; set; }
        public string Login { get; set; }
        public int? IDLogin { get; set; }
        public string Username { get; set; }
        public int? UserID { get; set; }
        public bool Emergency { get; set; }
        public int? IDStatoCloud { get; set; }
        public int? IDStatoSegnalazione { get; set; }
        public int? IDTipoAttacco { get; set; }
        public DateTime? DataInvioMailAbuso { get; set; }
        public DateTime? DataRispostaAbuso { get; set; }
        //public DateTime? DataInvioMailDettagliAbuso { get; set; }
        //public DateTime? DataRispostaDettagliAbuso { get; set; }
        public string Operatore { get; set; }
        public List<AbuseIPAddress> Ips { get; set; }
        public List<AbuseNota> Note { get; set; }
        public string Dettaglio { get; set; }
        public int? AskmeTicketID { get; set; }
        public int IDTipoSegnalazione { get; set; }
        public int? OrderId { get; set; }

        public AbuseCloud()
        {
            this.Ips = new List<AbuseIPAddress>();
            this.Note = new List<AbuseNota>();
        }
    }

    public class OPAbuseCloudPostSupportRequestResult
    {
        public AbuseCloud Abuse { get; private set; }
        public string Report { get; set; }

        public OPAbuseCloudPostSupportRequestResult(AbuseCloud abuse, string report)
        {
            this.Abuse = abuse;
            this.Report = report;
        }
    }

    public class OPAbuseCloseSupportRequestResult
    {
        public bool Result { get; set; }
        public string Report { get; set; }

        public OPAbuseCloseSupportRequestResult(bool result, string report)
        {
            this.Result = result;
            this.Report = report;
        }
    }

    public class SetAbuseBlockVMRequestResult
    {
        public bool Result { get; set; }
        public string Report { get; set; }

        public SetAbuseBlockVMRequestResult(bool result, string report)
        {
            this.Result = result;
            this.Report = report;
        }
    }

    public class AbuseTipiAttacco
    {
        public int IDTipoAttacco { get; set; }
        public string Descrizione { get; set; }
    }

    public class AbuseStatiSegnalazioni
    {
        public int IDStatoSegnalazione { get; set; }
        public string Descrizione { get; set; }
    }

    public class AbuseSettings
    {
        public int IDSetting { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class AbuseAskmeTicketInsertComment
    {
        public AbuseCloud AbuseCloud { get; set; }
        public int AskmeTicketId { get; set; }
        public string AskmeTicketComment { get; set; }
    }

    public class AbuseCloseSupportRequest
    {
        public int AbuseId { get; set; }
        public int AskmeTicketID { get; set; }
        public bool EsitoInvioEmail { get; set; }
        public bool EsitoChiusuraRichiesta { get; set; }
    }
}
