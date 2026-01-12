namespace Aruba.Business.ReadModel
{
    public class FiberServiceAcdcStatusResult
    {
        public string OperationalOntStatus { get; set; }
        public string LanOntStatus { get; set; }
        public string Distance { get; set; }
        public string Attenuation { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}