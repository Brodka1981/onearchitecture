namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_AvailablePaymentTypes
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CompanyID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ProductFamilyID { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ProductID { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PaymentTypeID { get; set; }

        [Required]
        [StringLength(64)]
        public string Description { get; set; }

        public bool IsEnabled { get; set; }

        [StringLength(128)]
        public string RedirectUrl { get; set; }

        public DateTime? CreatedOnUtc { get; set; }

        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime? ModifiedOnUtc { get; set; }

        [StringLength(64)]
        public string ModifiedBy { get; set; }

        public int? RelativeIndex { get; set; }
    }
}
