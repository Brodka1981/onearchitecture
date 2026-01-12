using System;
namespace Aruba.Workflow.Swite
{
    public class AddDomainRequest
    {
        public string Login { get; set; }
        public string Domain { get; set; }
        public bool Force { get; set; }
        public int IdDominio { get; set; }
        public int IdLogin { get; set; }
        public int IdArticolo { get; set; }
        public int IdArticoloServizio { get; set; }
        public string IpAddress { get; set; }
        public string Language { get; set; }
    }

    public class AddDomainResponse
    {
        public string Token { get; set; }
    }
}

