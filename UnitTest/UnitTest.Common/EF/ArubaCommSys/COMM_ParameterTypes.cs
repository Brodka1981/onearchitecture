namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_ParameterTypes
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ParameterTypeID { get; set; }

        [Required]
        [StringLength(50)]
        public string Description { get; set; }
    }
}
