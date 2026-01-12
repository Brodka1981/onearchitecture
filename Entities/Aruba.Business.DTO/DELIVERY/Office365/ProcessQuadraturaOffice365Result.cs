using Aruba.Business.ReadModel;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ProcessQuadraturaOffice365Result
    {
        public bool EmailSent { get; set; }
        public List<QuadraturaOffice365> Quadrature { get; set; }
        public int NumDiscrepanze { get; set; }
        public int NumQuadratureConDiscrepanze { get; set; }
        public ConcurrentBag<Exception> exceptions { get; set; } = new ConcurrentBag<Exception>();
    }
}
