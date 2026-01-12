using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.BoxStorage.Models
{
    public class ServiceConfiguration
    {
        public int id { get; set; }
        public string service { get; set; }

        public bool enable { get; set; }

        public string state { get; set; }

    }
}
