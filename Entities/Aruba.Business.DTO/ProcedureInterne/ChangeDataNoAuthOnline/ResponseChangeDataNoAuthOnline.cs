using System;

namespace Aruba.Business.DTO
{

    public class ResponseChangeDataNoAuthOnline : RequestChangeDataNoAuthOnline
    {
        public Guid? DossierGuid { get; set; }
        public DateTime? CreationUtcDate { get; set; }
        public DateTime? EditUtcDate { get; set; } = null;
        public string Status { get; set; }
        public string IdsIdentificationUrl { get; set; }
    }
}