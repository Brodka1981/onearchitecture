using System;

namespace Aruba.Workflow.Swite
{
    public class GetInternalStatusRequest
    {
    }

    public class GetInternalStatusResponse
    {
        public int IdSwite { get; set; }
        public string Login { get; set; }
        public string NomeDominio { get; set; }
        public int IdLogin { get; set; }
        public int IdDominio { get; set; }
        public int IdArticolo { get; set; }
        public int IdArticoloServizio { get; set; }
        public string Token { get; set; }
        public int? Status { get; set; }
        public string IpAddress { get; set; }
        public DateTime? DataInserimento { get; set; }
        public DateTime? DataAttivazione { get; set; }
        public DateTime? DataAggiornamento { get; set; }
        public DateTime? DataDisattivazione { get; set; }
        public int? Type { get; set; }
        public string MessaggioErrore { get; set; }
    }
}