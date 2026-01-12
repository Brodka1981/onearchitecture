using System;

namespace Aruba.Business.ReadModel
{
    public class AbuseNotaModel
    {
        public int IDNota { get; set; }
        public int IDSegnalazione { get; set; }
        public string Nota { get; set; }
        public string Operatore { get; set; }
        public DateTime DataCreazione { get; set; }
        public DateTime? DataCancellazione { get; set; }
    }
}
