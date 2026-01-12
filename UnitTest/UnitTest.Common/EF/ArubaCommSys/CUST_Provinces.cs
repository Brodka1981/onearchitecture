namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CUST_Provinces
    {
        public CUST_Provinces()
        {
            CUST_Cities = new HashSet<CUST_Cities>();
        }

        [Key]
        public int ProvinceID { get; set; }

        public int CountryID { get; set; }

        [Required]
        [StringLength(64)]
        public string Code { get; set; }

        [Required]
        [StringLength(512)]
        public string NameEnglish { get; set; }

        public virtual ICollection<CUST_Cities> CUST_Cities { get; set; }

        public virtual CUST_Countries CUST_Countries { get; set; }
    }
}
