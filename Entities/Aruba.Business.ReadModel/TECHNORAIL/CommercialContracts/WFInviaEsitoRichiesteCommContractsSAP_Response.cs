using System;
using System.Collections.Generic;


namespace Aruba.Business.ReadModel
{
    public class WFInviaEsitoRichiesteCommContractsSAP_Response
    {
        public List<WFInviaEsitoRichiesteCommContractsSAP_Response_DataProcessed> DataProcessed { get; set; }

        public WFInviaEsitoRichiesteCommContractsSAP_Response()
        {
            DataProcessed = new List<WFInviaEsitoRichiesteCommContractsSAP_Response_DataProcessed> ();
        }
    }

    public class WFInviaEsitoRichiesteCommContractsSAP_Response_DataProcessed
    {
        public int IDRichiesta { get; set; }
        public int IDOperazione { get; set; }
        public int CodiceOperazione { get; set; }
        public string Operazione { get; set; }
        public int IDContratto { get; set; }
        public string CodiceContratto { get; set; }
        public string StatoRichiesta { get; set; }
        public int? IDSequenza { get; set; }
        public string NomeSequenza { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
    }
    public class WFInviaEsitoRichiesteCommContractsSAP_DataProcessed
    {
        public int IDRichiesta { get; set; }
        public int IDOperazione { get; set; }
        public int CodiceOperazione { get; set; }
        public string Operazione { get; set; }
        public int IDContratto { get; set; }
        public string StatoRichiesta { get; set; }
        public int? IDSequenza { get; set; }
        public string NomeSequenza { get; set; }
        public bool Success { get; set; }
        public int? ErrorCode { get; set; }
        public string ErrorDescription { get; set; }

    }
}

