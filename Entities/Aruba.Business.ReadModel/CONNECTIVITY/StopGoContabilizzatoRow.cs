using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class StopGoContabilizzatoRow
    {
        public int Id { get; set; }
        public int ServiceID { get; set; }
        public decimal? Discount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime StopDate { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime? BilledDate { get; set; }
        public int? IDOrder { get; set; }
    }
}
