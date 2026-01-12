namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_CompanyPaymentConditions
    {
        public COMM_CompanyPaymentConditions()
        {
            COMM_Orders = new HashSet<COMM_Orders>();
        }

        [Key]
        public int CompanyPaymentConditionID { get; set; }

        public int CompanyID { get; set; }

        [Required]
        [StringLength(64)]
        public string CompanyPaymentConditionCode { get; set; }

        [Required]
        [StringLength(64)]
        public string Description { get; set; }

        public int? RelativeIndex { get; set; }

        public bool IsDefault { get; set; }

        public bool IsDelayedPayment { get; set; }

        public virtual CUST_Subjects CUST_Subjects { get; set; }

        public virtual ICollection<COMM_Orders> COMM_Orders { get; set; }
    }
}
