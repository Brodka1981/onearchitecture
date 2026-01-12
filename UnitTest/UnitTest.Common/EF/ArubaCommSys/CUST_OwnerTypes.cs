namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CUST_OwnerTypes
    {
        public CUST_OwnerTypes()
        {
            CUST_SubjectIdentityExtensions = new HashSet<CUST_SubjectIdentityExtensions>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int OwnerTypeID { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        public virtual ICollection<CUST_SubjectIdentityExtensions> CUST_SubjectIdentityExtensions { get; set; }
    }
}
