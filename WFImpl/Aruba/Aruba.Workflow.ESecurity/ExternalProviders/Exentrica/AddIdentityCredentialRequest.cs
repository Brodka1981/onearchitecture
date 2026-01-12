using Aruba.ServiceReferences.ExentricaSignUpService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.ExternalProviders.Exentrica
{
    public class AddIdentityCredentialRequest
    {
        public string SpidId { get; set; }
        public int IdCredenzialeSostituita { get; set; }

        public tipoCredenzialeEnum TipoCredenziale { get; set; }

        public tipoTokenEnum TipoToken { get; set; }

        public int DurataCredenziale;

        public System.DateTime? ScadenzaSupporto;

        public string SerialeSmartcardField;
    }
}
