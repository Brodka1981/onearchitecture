using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SubConservationService
    {
        public int ServiceId { get; set; }
        public int NClasses { get; set; }
        public int NGBStorage { get; set; }
        public int NUsers { get; set; }
        public int NArchives { get; set; }
        public string PECAddress { get; set; }
        public string UserName { get; set; }
        public int? Duration { get; set; }
    }
}
