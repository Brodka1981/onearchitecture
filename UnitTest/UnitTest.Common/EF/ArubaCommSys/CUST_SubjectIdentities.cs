namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CUST_SubjectIdentities
    {
        public CUST_SubjectIdentities()
        {
            COMM_OrderCustomerIdentities = new HashSet<COMM_OrderCustomerIdentities>();
        }

        [Key]
        public int SubjectIdentityID { get; set; }

        public int IdentityInstanceNumber { get; set; }

        public int SubjectId { get; set; }

        public int SubjectIdentityTypeId { get; set; }

        public int SubjectIdentityLegalTypeId { get; set; }

        [StringLength(50)]
        public string FirstName { get; set; }

        [StringLength(50)]
        public string LastName { get; set; }

        [StringLength(100)]
        public string BusinessName { get; set; }

        public DateTime? BirthDate { get; set; }

        [StringLength(1)]
        public string Gender { get; set; }

        [StringLength(50)]
        public string FiscalCode { get; set; }

        [StringLength(50)]
        public string VatNumber1 { get; set; }

        [StringLength(50)]
        public string VatNumber2 { get; set; }

        public int? Nationality { get; set; }

        public int? CountryID { get; set; }

        public int? CityID { get; set; }

        [StringLength(50)]
        public string City { get; set; }

        [StringLength(10)]
        public string Province { get; set; }

        [StringLength(100)]
        public string StreetAddress { get; set; }

        public int? StreetNumber { get; set; }

        [StringLength(20)]
        public string ZipCode { get; set; }

        public int? BirthCountryID { get; set; }

        public int? BirthCityID { get; set; }

        [StringLength(50)]
        public string BirthCity { get; set; }

        [StringLength(10)]
        public string BirthProvince { get; set; }

        public DateTime? DocValidityFromDate { get; set; }

        public DateTime? DocValidityToDate { get; set; }

        [StringLength(70)]
        public string DocCertAuthority { get; set; }

        public int? DocTypeId { get; set; }

        [StringLength(50)]
        public string DocNumberCode { get; set; }

        [StringLength(20)]
        public string PhoneNumber { get; set; }

        [StringLength(20)]
        public string MobilePhoneNumber { get; set; }

        [StringLength(20)]
        public string FaxNumber { get; set; }

        [StringLength(255)]
        public string Email { get; set; }

        [StringLength(255)]
        public string SecondaryEmail { get; set; }

        [StringLength(255)]
        public string CertifiedEmail { get; set; }

        [StringLength(255)]
        public string Skype { get; set; }

        [StringLength(255)]
        public string Facebook { get; set; }

        [StringLength(255)]
        public string Twitter { get; set; }

        public DateTime CreatedOnUtc { get; set; }

        [Required]
        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime ModifyOnUtc { get; set; }

        [Required]
        [StringLength(64)]
        public string ModifiedBy { get; set; }

        public virtual ICollection<COMM_OrderCustomerIdentities> COMM_OrderCustomerIdentities { get; set; }

        public virtual CUST_Cities CUST_Cities { get; set; }

        public virtual CUST_Cities CUST_Cities1 { get; set; }

        public virtual CUST_Countries CUST_Countries { get; set; }

        public virtual CUST_Countries CUST_Countries1 { get; set; }

        public virtual CUST_SubjectIdentityExtensions CUST_SubjectIdentityExtensions { get; set; }

        public virtual CUST_Subjects CUST_Subjects { get; set; }

        public virtual CUST_SubjectIdentities CUST_SubjectIdentities1 { get; set; }

        public virtual CUST_SubjectIdentities CUST_SubjectIdentities2 { get; set; }

        public virtual CUST_SubjectIdentityLegalTypes CUST_SubjectIdentityLegalTypes { get; set; }

        public virtual CUST_SubjectIdentityTypes CUST_SubjectIdentityTypes { get; set; }
    }
}
