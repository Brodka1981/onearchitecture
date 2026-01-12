namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CUST_SubjectIdentityTypes
    {
        public CUST_SubjectIdentityTypes()
        {
            CUST_SubjectIdentities = new HashSet<CUST_SubjectIdentities>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdentityTypeId { get; set; }

        [Required]
        [StringLength(100)]
        public string Description { get; set; }

        public string Notes { get; set; }

        public virtual ICollection<CUST_SubjectIdentities> CUST_SubjectIdentities { get; set; }
    }
}
