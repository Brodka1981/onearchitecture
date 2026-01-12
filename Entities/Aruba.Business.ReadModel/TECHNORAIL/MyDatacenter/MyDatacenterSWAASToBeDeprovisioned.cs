using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MyDatacenterSWAASToBeDeprovisioned
    {
        public int IdSwitch { get; set; }
        public bool Staccato { get; set; }
        public DateTime? DataOffline { get; set; }
        public DateTime? DataScadenza { get; set; }
        public string NomeSwitch { get; set; }
        public string Email { get; set; }
        public int? IdOrdine { get; set; }
        public string Username { get; set; }
    }
}
