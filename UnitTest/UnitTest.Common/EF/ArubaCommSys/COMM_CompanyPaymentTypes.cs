namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_CompanyPaymentTypes
    {
        public COMM_CompanyPaymentTypes()
        {
            COMM_Payments = new HashSet<COMM_Payments>();
            COMM_SignalledPayments = new HashSet<COMM_SignalledPayments>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CompanyPaymentTypeID { get; set; }

        public int CompanyID { get; set; }

        public int PaymentTypeID { get; set; }

        public bool IsEnabled { get; set; }

        public bool IsPublic { get; set; }

        [StringLength(200)]
        public string PaymentCoordinates { get; set; }

        public bool IsTokenized { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentTypeSubCode { get; set; }

        public int? RelativeIndex { get; set; }

        public virtual COMM_PaymentTypes COMM_PaymentTypes { get; set; }

        public virtual CUST_Subjects CUST_Subjects { get; set; }

        public virtual ICollection<COMM_Payments> COMM_Payments { get; set; }

        public virtual ICollection<COMM_SignalledPayments> COMM_SignalledPayments { get; set; }

        public virtual COMM_PaymentTypes COMM_PaymentTypes1 { get; set; }
    }
}
