namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CUST_SubjectsCompanyOptions
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SubjectCompanyId { get; set; }

        public int CompatibilityLevelId { get; set; }

        public int CerberoCompanyId { get; set; }

        [StringLength(1000)]
        public string BillingProviderType { get; set; }

        public virtual CUST_CompatibilityLevels CUST_CompatibilityLevels { get; set; }

        public virtual CUST_Subjects CUST_Subjects { get; set; }
    }
}
