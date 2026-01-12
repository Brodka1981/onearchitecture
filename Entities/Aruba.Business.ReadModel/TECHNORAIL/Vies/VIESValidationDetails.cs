using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class VIESValidationDetails
    {
        public int VIESValidationDetailsID { get; set; }
        public System.DateTime Date { get; set; }
        public string Message { get; set; }
        public ValidationVatNumberVIESState State { get; set; }
        public int VIESValidationsID { get; set; }
        public string Operator { get; set; }
    }
}
