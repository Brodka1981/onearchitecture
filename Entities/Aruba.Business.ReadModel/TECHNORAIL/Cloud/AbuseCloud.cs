using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class AbuseCloudModel
    {
        public int IDSegnalazione { get; set; }        
        public string Login { get; set; }
        public int IDLogin { get; set; }
        public string Username { get; set; }
        public int? UserID { get; set; }
        public bool Emergency { get; set; }
        public int IDStatoCloud { get; set; }
        public int IDStatoSegnalazione { get; set; }
        public int IDTipoAttacco { get; set; }
        public DateTime? DataUltimaSegnalazione { get; set; }
        public int TotSegnalazioniLogin { get; set; }
        public DateTime? DataInvioMailAbuso { get; set; }
        public DateTime? DataRispostaAbuso { get; set; }
        //public DateTime? DataInvioMailDettagliAbuso { get; set; }
        //public DateTime? DataRispostaDettagliAbuso { get; set; }
        public DateTime DataCreazione { get; set; }
        public DateTime? DataModifica { get; set; }
        public DateTime? DataCancellazione { get; set; }
        public string Operatore { get; set; }
        public AbuseCloudRegistryDetails DettagliAnagrafica { get; set; }
        public List<AbuseIPAddressModel> Ips { get; set; }
        public List<AbuseNotaModel> Note { get; set; }
        public string Dettaglio { get; set; }
        public int? AskmeTicketID { get; set; }
        public int? OrderId { get; set; }
        public int IDTipoSegnalazione { get; set; }
        public bool SuperamentoLimitePeriodoRisposta { get; set; }
        public Enums.CloudUserStatus? CloudUserStatus { get; set; }
        public AbuseCloudModel()
        {
            this.DettagliAnagrafica = new AbuseCloudRegistryDetails();
            this.Ips = new List<AbuseIPAddressModel>();
            this.Note = new List<AbuseNotaModel>();
        }
    }
}
