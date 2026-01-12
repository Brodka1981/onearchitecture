using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.CUST
{
    public class CustomerCertifiedServices
    {
        public bool HasDigitalSignature { get; set; }
        public bool HasPec { get; set; }
        public bool HasPecPlus { get; set; }
        public bool HasPecAAA { get; set; }
        public bool HasFatturazionePa { get; set; }
        public bool HasSpid { get; set; }
        public bool HasSubConservationService { get; set; }
        public short? IdTipoFlussoRiconoscimento { get; set; }
    }
}
