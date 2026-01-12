namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_CatalogRuleTypes
    {
        public COMM_CatalogRuleTypes()
        {
            COMM_CatalogRules = new HashSet<COMM_CatalogRules>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CatalogRuleTypeID { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(250)]
        public string Description { get; set; }

        public virtual ICollection<COMM_CatalogRules> COMM_CatalogRules { get; set; }
    }
}
