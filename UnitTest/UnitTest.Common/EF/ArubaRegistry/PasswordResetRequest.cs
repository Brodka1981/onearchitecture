namespace UnitTest.Common.EF.ArubaRegistry
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PasswordResetRequest")]
    public partial class PasswordResetRequest
    {
        public int PasswordResetRequestID { get; set; }

        [Required]
        [StringLength(64)]
        public string RequestToken { get; set; }

        public int UserID { get; set; }

        public bool IsProcessed { get; set; }

        public DateTime CreatedOnUtc { get; set; }

        [Required]
        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime? ModifyOnUtc { get; set; }

        [StringLength(64)]
        public string ModifiedBy { get; set; }
    }
}
