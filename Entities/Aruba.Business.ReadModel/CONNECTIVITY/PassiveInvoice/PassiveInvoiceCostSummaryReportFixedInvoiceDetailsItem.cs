namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceCostSummaryReportFixedInvoiceDetailsItem
    {
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public decimal UnitAmount { get; set; }

        public decimal ArubaAmount { get; set; }
        public decimal SeflowAmount { get; set; }
        public decimal EmployeeAmount { get; set; }
        public decimal UnknownAmount { get; set; }

        public int ArubaUnits { get; set; }
        public int SeflowUnits { get; set; }
        public int EmployeeUnits { get; set; }
        public int UnknownUnits { get; set; }
    }
}
