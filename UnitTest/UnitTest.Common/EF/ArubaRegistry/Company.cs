namespace UnitTest.Common.EF.ArubaRegistry
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Company
    {
        public Company()
        {
            Users = new HashSet<User>();
        }

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CompanyId { get; set; }

        public int StatusId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public virtual CompanyStatu CompanyStatu { get; set; }

        public virtual ICollection<User> Users { get; set; }
    }
}
