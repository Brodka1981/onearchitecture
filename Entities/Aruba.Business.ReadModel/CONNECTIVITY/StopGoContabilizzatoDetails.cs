using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class StopGoContabilizzatoDetails
    {
        public List<StopGoContabilizzato> StopGoContabilizzato { get; set; }
    }

    public class StopGoContabilizzato
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime StopDate { get; set; }
        public decimal? DiscountValue { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime? BilledDate { get; set; }
        public int? IDOrder { get; set; }
        public DateTime? EvesioneDate { get; set; }
        public DateTime? StartCompetenceDate { get; set; }
        public DateTime? StopCompetenceDate { get; set; }
    }
}
