using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Swite.Enums
{
    public enum SwiteStatus
    {
        NotPresented = 0,
        InAttivazioneSwite = 66,
        InAttivazioneDNS = 67,
        InDisattivazioneSwite = 68,
        InDisattivazioneDNS = 69,
        AttivatoSwite = 70,
        DisattivatoSwite = 71,
        ErroreInAttivazioneSwite = 72,
        ErroreInAttivazioneDNS = 73,
        ErroreInDisattivazioneSwite = 74,
        ErroreInDisattivazioneDNS = 75,
        InAttivazioneFunnel = 78,
        ErroreInAttivazioneFunnel = 79
    }
}
