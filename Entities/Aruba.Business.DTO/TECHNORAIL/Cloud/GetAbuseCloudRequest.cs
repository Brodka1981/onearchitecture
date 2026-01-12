using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class DateRange
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }

    public enum GetAbuseCloudResultSet
    {
        Lite = 0,
        Full = 1        
    }


    public class GetAbuseCloudRequest
    {
        public int? IDSegnalazione { get; set; }
        public List<string> IPAddresses { get; set; }
        public string Username { get; set; }
        public string Login { get; set; }
        public bool? Emergency { get; set; }
        public DateTime? DataInvioMailAbuso { get; set; }
        public bool? RispostaAbuso { get; set; }
        //public DateTime? DataInvioMailDettagliAbuso { get; set; }
        //public bool? RispostaDettagliAbuso { get; set; }
        public DateRange DataCreazione { get; set; }
        public DateTime? DataModifica { get; set; }
        public DateRange DataCancellazione { get; set; }

        public List<int> IDsStatoSegnalazione { get; set; }
        public string Operatore { get; set; } 
        public int PageNum { get; set; }
        public int PageSize { get; set; }
        public GetAbuseCloudResultSet ResultSet { get; set; }
        public int? AskmeTicketID { get; set; }
        public List<int> IDsTipoSegnalazione { get; set; }
        public bool? SuperamentoLimitePeriodoRisposta { get; set; }
        public int? OrderId { get; set; }
        public string Sorting { get; set; }



        public GetAbuseCloudRequest()
        {
            this.DataCreazione = new DateRange();
            this.DataCancellazione = new DateRange();
            this.IDsStatoSegnalazione = new List<int>();
            this.IPAddresses = new List<string>();
        }
    }
}
