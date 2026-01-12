using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice
{
	public class PassiveInvoiceGetCheckCriteriasResponse
	{
		public List<PassiveInvoiceGetCheckCriteriasCheckCriteria> CheckCriterias { get; set; }
	}

	public class PassiveInvoiceGetCheckCriteriasCheckCriteria
	{
		public int CheckCriteriaId { get; set; }
		public string Name { get; set; }
		public string Description { get; set; }
        public bool IsImplicit { get; set; }
		public List<PassiveInvoiceGetCheckCriteriasParameter> Parameters { get; set; }
    }
}
