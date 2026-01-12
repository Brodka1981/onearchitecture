namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CUST_SubjectIdentityExtensions
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SubjectIdentityID { get; set; }

        public int? OwnerTypeID { get; set; }

        [StringLength(255)]
        public string EmailTransferProc { get; set; }

        [StringLength(2)]
        public string PreferenceLanguage { get; set; }

        public virtual CUST_OwnerTypes CUST_OwnerTypes { get; set; }

        public virtual CUST_SubjectIdentities CUST_SubjectIdentities { get; set; }
    }
}
