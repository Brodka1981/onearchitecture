using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.ReadModel.Operator
{
    public class OperatorsResult
    {
        public List<Operator> Items { get; set; }
        public int PageNum { get; set; }
        public int TotalItems { get; set; }
    }
}
