namespace UnitTest.Common.EF.ArubaRegistry
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class UserRole
    {
        public int UserRoleID { get; set; }

        [Required]
        [StringLength(64)]
        public string Username { get; set; }

        public int RoleID { get; set; }

        public int? UserId { get; set; }

        public virtual Role Role { get; set; }

        public virtual User User { get; set; }
    }
}
