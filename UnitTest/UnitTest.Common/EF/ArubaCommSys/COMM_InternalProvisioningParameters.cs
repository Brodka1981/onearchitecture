namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_InternalProvisioningParameters
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ProvisioningTypeID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string ParameterName { get; set; }

        [Required]
        [StringLength(50)]
        public string ParameterValue { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ProductID { get; set; }

        public virtual COMM_Products COMM_Products { get; set; }
    }
}
