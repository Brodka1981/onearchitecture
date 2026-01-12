using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DismissSmsProfilesOfNaturalPersonResult
    {
        public int Enqueued { get; set; }
        public bool IsSuccess { get; set; }
        public List<int> ProceededIds { get; set; } = new List<int>();
    }
}
