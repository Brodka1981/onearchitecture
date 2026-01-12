namespace UnitTest.Common.EF.ArubaRegistry
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class User
    {
        public User()
        {
            UserRoles = new HashSet<UserRole>();
        }

        public int UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; }

        public int StatusId { get; set; }

        public DateTime CreatedOnUtc { get; set; }

        [Required]
        [StringLength(64)]
        public string CreatedBy { get; set; }

        public DateTime ModifyOnUtc { get; set; }

        [Required]
        [StringLength(64)]
        public string ModifiedBy { get; set; }

        public int CompanyId { get; set; }

        public virtual Company Company { get; set; }

        public virtual ICollection<UserRole> UserRoles { get; set; }

        public virtual UserStatu UserStatu { get; set; }
    }
}
