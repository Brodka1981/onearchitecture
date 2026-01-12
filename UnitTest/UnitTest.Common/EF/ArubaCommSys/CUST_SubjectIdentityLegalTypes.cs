namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CUST_SubjectIdentityLegalTypes
    {
        public CUST_SubjectIdentityLegalTypes()
        {
            CUST_SubjectIdentities = new HashSet<CUST_SubjectIdentities>();
        }

        [Key]
        public int SubjectIdentityLegalTypeID { get; set; }

        [Required]
        [StringLength(64)]
        public string Description { get; set; }

        public virtual ICollection<CUST_SubjectIdentities> CUST_SubjectIdentities { get; set; }
    }
}
