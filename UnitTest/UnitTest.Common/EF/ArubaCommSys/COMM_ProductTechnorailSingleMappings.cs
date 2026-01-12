namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_ProductTechnorailSingleMappings
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MappingTypeID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ProductID { get; set; }

        public int TechnorailID { get; set; }

        public virtual COMM_Products COMM_Products { get; set; }

        public virtual COMM_ProductTechnorailSingleMappingTypes COMM_ProductTechnorailSingleMappingTypes { get; set; }
    }
}
