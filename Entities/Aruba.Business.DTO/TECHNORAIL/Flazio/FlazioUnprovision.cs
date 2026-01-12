using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class FlazioUnprovision
    {
        public int IdDominio { get; set; }
        public string GUID { get; set; }
        public string NomeDominio { get; set; }
        public string Login { get; set; }
        public string NomeDominioFlazio { get; set; }
        public int Status { get; set; }
        public System.DateTime DataScadenza { get; set; }
    }
}
