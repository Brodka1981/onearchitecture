
namespace Aruba.Business.DTO.SslCertificate
{
    public class SslInsertServiceNoteRequest
    {
        public int ServiceID { get; set; }
        public string Text { get; set; }
        public string @Operator { get; set; }
    }
}