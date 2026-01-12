namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CUST_Cities
    {
        public CUST_Cities()
        {
            CUST_SubjectIdentities = new HashSet<CUST_SubjectIdentities>();
            CUST_SubjectIdentities1 = new HashSet<CUST_SubjectIdentities>();
        }

        [Key]
        public int CityID { get; set; }

        public int? ProvinceID { get; set; }

        public int? CountryID { get; set; }

        [Required]
        [StringLength(64)]
        public string Code { get; set; }

        [Required]
        [StringLength(512)]
        public string NameEnglish { get; set; }

        [StringLength(4)]
        public string AlternateCode { get; set; }

        public virtual CUST_Countries CUST_Countries { get; set; }

        public virtual CUST_Provinces CUST_Provinces { get; set; }

        public virtual ICollection<CUST_SubjectIdentities> CUST_SubjectIdentities { get; set; }

        public virtual ICollection<CUST_SubjectIdentities> CUST_SubjectIdentities1 { get; set; }
    }
}
