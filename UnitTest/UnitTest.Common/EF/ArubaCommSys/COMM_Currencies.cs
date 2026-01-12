namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_Currencies
    {
        public COMM_Currencies()
        {
            COMM_Orders = new HashSet<COMM_Orders>();
            COMM_Payments = new HashSet<COMM_Payments>();
            COMM_PriceLists = new HashSet<COMM_PriceLists>();
            COMM_SignalledPayments = new HashSet<COMM_SignalledPayments>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CurrencyID { get; set; }

        [Required]
        [StringLength(50)]
        public string CurrencyCode { get; set; }

        [Required]
        [StringLength(50)]
        public string EnglishName { get; set; }

        public virtual ICollection<COMM_Orders> COMM_Orders { get; set; }

        public virtual ICollection<COMM_Payments> COMM_Payments { get; set; }

        public virtual ICollection<COMM_PriceLists> COMM_PriceLists { get; set; }

        public virtual ICollection<COMM_SignalledPayments> COMM_SignalledPayments { get; set; }
    }
}
