namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_ContractStatus
    {
        public COMM_ContractStatus()
        {
            COMM_Contracts = new HashSet<COMM_Contracts>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int StatusID { get; set; }

        [Required]
        [StringLength(50)]
        public string Description { get; set; }

        public virtual ICollection<COMM_Contracts> COMM_Contracts { get; set; }
    }
}
