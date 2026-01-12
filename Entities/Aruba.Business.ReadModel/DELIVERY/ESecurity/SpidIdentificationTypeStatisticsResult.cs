using System;

namespace Aruba.Business.ReadModel
{
    public class SpidIdentificationTypeStatisticsResult
    {
        public DateTime? CreationDate { get; set; }
        public int? IdentityServiceTypeId { get; set; }
        public int? IdentificationTypeId { get; set; }
        public string Description { get; set; }
        public int? Count { get; set; }
        public int? IDTipoUtenteAnagrafica { get; set; }
    }
}