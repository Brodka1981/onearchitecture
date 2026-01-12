using System;

namespace Aruba.Business.ReadModel
{
    public class AbuseCloudHistoryModel
    {

        public int HistoryId { get; set; }
        public DateTime DateHistory { get; set; }
        public int IdSegnalazione { get; set; }
        public bool Emergency { get; set; }
        public int IdStatoSegnalazione { get; set; }
        public int IdTipoAttacco { get; set; }
        public int? OrderId { get; set; }
        public DateTime? DataInvioMailAbuso { get; set; }
        public DateTime? DataRispostaAbuso { get; set; }
        //public DateTime? DataInvioMailDettagliAbuso { get; set; }
        //public DateTime? DataRispostaDettagliAbuso { get; set; }
        public DateTime DataCreazione { get; set; }
        public DateTime? DataModifica { get; set; }
        public string Operatore { get; set; }
        public int IdTipoSegnalazione { get; set; }
    }
}