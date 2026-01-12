using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class SslDomainAndProduct
    {
        public int IdDominio { get; set; }
        public string NomeDominio { get; set; }
        public int IdArticoloServizio { get; set; }
    }
}
