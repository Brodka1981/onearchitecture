namespace UnitTest.Common.EF.ArubaRegistry
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UsernameRemindRequest")]
    public partial class UsernameRemindRequest
    {
        [Key]
        [Column(Order = 0)]
        public int UsernameRemindRequestID { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid RequestToken { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string SearchType { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(255)]
        public string SearchValue { get; set; }

        [Key]
        [Column(Order = 4)]
        public bool IsProcessed { get; set; }

        [Key]
        [Column(Order = 5)]
        public DateTime CreatedOnUtc { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime? ModifyOnUtc { get; set; }

        [StringLength(64)]
        public string ModifiedBy { get; set; }
    }
}
