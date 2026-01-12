namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_PaymentOrders
    {
        [Key]
        public int PaymentOrderID { get; set; }

        public int OrderID { get; set; }

        public int PaymentID { get; set; }

        public decimal Amount { get; set; }

        public decimal ActiveRebate { get; set; }

        public decimal PassiveRebate { get; set; }

        public virtual COMM_Orders COMM_Orders { get; set; }

        public virtual COMM_Payments COMM_Payments { get; set; }
    }
}
