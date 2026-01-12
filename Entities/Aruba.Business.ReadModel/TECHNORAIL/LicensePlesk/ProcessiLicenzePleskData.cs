using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessiLicenzePleskData
    {
        public int IDPleskLicense { get; set; }
        public int IDMetodoPlesk { get; set; }
        public int IDLicenza { get; set; }
        public string ServizioChiamante { get; set; }
        public int IDStatoProcesso { get; set; }
        public string ProcessBrokerRequest { get; set; }
        public string Metodo { get; set; }
        public int TotaleFasi { get; set; }
        public int NumeroTentativi { get; set; }
        public string StatoProcesso { get; set; }
        public int? NumeroFase { get; set; }
        public DateTime? DataInserimento { get; set; }
        public bool? Evaso { get; set; }
        public DateTime? DataElaborazione { get; set; }
        public string MessaggioElaborazione { get; set; }
        public int? NumeroTentativiEseguiti { get; set; }
        public int NumeroTentativiRestanti { get; set; }

    }
}
