namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class LEGL_ContractContents
    {
        public LEGL_ContractContents()
        {
            LEGL_ContractSignatures = new HashSet<LEGL_ContractSignatures>();
        }

        [Key]
        public int ContractContentID { get; set; }

        public int ContractID { get; set; }

        public int Version { get; set; }

        [Required]
        [StringLength(2)]
        public string Language { get; set; }

        [Required]
        public string Text { get; set; }

        [StringLength(128)]
        public string DownloadUrl { get; set; }

        public virtual LEGL_Contracts LEGL_Contracts { get; set; }

        public virtual ICollection<LEGL_ContractSignatures> LEGL_ContractSignatures { get; set; }
    }
}
