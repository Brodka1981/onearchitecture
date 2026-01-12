using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.ExternalProviders.Exentrica
{
    public class RenewIdentityCredentialRequest
    {
        public int DurataCredenziale { get; set; }

        public int IdCredenziale { get; set; }

        public string IdSpid { get; set; }

    }
}
