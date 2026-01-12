namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_ProductTechnorailSingleMappingTypes
    {
        public COMM_ProductTechnorailSingleMappingTypes()
        {
            COMM_ProductTechnorailSingleMappings = new HashSet<COMM_ProductTechnorailSingleMappings>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MappingTypeID { get; set; }

        [Required]
        [StringLength(64)]
        public string Description { get; set; }

        public virtual ICollection<COMM_ProductTechnorailSingleMappings> COMM_ProductTechnorailSingleMappings { get; set; }
    }
}
