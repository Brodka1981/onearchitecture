namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class COMM_BaseConfigurationsProducts
    {
        [Key]
        public int BaseConfigurationProductID { get; set; }

        public int BaseConfigurationID { get; set; }

        public int ProductID { get; set; }

        public int Quantity { get; set; }

        public virtual COMM_BaseConfigurations COMM_BaseConfigurations { get; set; }

        public virtual COMM_Products COMM_Products { get; set; }
    }
}
