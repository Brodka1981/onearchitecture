namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_VatRate
    {
        public COMM_VatRate()
        {
            COMM_OrderElementPrices = new HashSet<COMM_OrderElementPrices>();
            COMM_Products = new HashSet<COMM_Products>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int VatRateID { get; set; }

        public decimal Rate { get; set; }

        public virtual ICollection<COMM_OrderElementPrices> COMM_OrderElementPrices { get; set; }

        public virtual ICollection<COMM_Products> COMM_Products { get; set; }
    }
}
