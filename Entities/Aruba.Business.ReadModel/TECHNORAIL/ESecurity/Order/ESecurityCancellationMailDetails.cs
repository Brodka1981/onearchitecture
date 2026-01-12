using System;

namespace Aruba.Business.ReadModel
{
    public class ESecurityCancellationMailDetails
    {
        public int OrderId { get; set; }
        public string MultiorderId { get; set; }
        public DateTime? OrderDate { get; set; }
        public int? ServiceId { get; set; }
        public string Email { get; set; }
        public string ProductCategory { get; set; }
        public string CognomeRs { get; set; }
        public string Nome { get; set; }
        public decimal Costo { get; set; }
    }
}
