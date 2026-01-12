using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ValidationVatNumberVIES
    {
        public ValidationVatNumberVIESState State { get; set; }
        public int NRetry { get; set; }
        public DateTime LastCheckDate { get; set; }
        public int VIESValidationsID { get; set; }
        public List<VIESValidationDetails> VIESValidationDetailsList { get; set; }
        public string LastChangeOperator { get; set; }
    }
}