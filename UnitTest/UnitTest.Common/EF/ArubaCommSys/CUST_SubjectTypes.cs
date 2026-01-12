namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CUST_SubjectTypes
    {
        public CUST_SubjectTypes()
        {
            CUST_Subjects = new HashSet<CUST_Subjects>();
        }

        [Key]
        public int SubjectTypeID { get; set; }

        [Required]
        [StringLength(64)]
        public string Description { get; set; }

        public virtual ICollection<CUST_Subjects> CUST_Subjects { get; set; }
    }
}
