using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class FiberServiceActivationProblemRequest
    {
        public int ServiceId { get; set; }
        public List<int> FiberServiceActivationProblemTypeIds { get; set; }
    }
}
