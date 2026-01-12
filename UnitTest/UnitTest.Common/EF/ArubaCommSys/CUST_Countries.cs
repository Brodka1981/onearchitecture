namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CUST_Countries
    {
        public CUST_Countries()
        {
            CUST_Cities = new HashSet<CUST_Cities>();
            CUST_Provinces = new HashSet<CUST_Provinces>();
            CUST_SubjectIdentities = new HashSet<CUST_SubjectIdentities>();
            CUST_SubjectIdentities1 = new HashSet<CUST_SubjectIdentities>();
        }

        [Key]
        public int CountryID { get; set; }

        [Required]
        [StringLength(4)]
        public string IsoCode { get; set; }

        [StringLength(8)]
        public string PhonePrefix { get; set; }

        [Required]
        [StringLength(512)]
        public string NameEnglish { get; set; }

        [StringLength(4)]
        public string ITFCCode { get; set; }

        public virtual ICollection<CUST_Cities> CUST_Cities { get; set; }

        public virtual ICollection<CUST_Provinces> CUST_Provinces { get; set; }

        public virtual ICollection<CUST_SubjectIdentities> CUST_SubjectIdentities { get; set; }

        public virtual ICollection<CUST_SubjectIdentities> CUST_SubjectIdentities1 { get; set; }
    }
}
