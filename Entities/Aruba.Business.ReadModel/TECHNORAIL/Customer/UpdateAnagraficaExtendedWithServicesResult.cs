using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class UpdateAnagraficaExtendedWithServicesResult
    {
        public List<StepAnagraficaUpdate> StepAnagraficaUpdate { get; set; }
    }
    public class StepAnagraficaUpdate
    {
        public string Nome { get; set; }
        public string Message { get; set; }
        public bool Success { get; set; }
    }
}
