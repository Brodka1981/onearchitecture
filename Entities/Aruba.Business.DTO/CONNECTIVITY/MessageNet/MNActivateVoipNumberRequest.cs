using Aruba.Business.DTO.CONNECTIVITY.MessageNet;
using System.ComponentModel.DataAnnotations;

namespace Aruba.Interfaces.Connectivity.MessageNet
{
    public class MNActivateVoipNumberRequest
    {
        [FormFieldPropertyName(Name = "userid")]
        [Required]
        public string UserId { get; set; }

        [FormFieldPropertyName(Name = "source")]
        public string Source { get; set; }

        [FormFieldPropertyName(Name = "uri")]
        [Required]
        public string Uri { get; set; }

        [FormFieldPropertyName(Name = "numero")]
        [Required]
        public string Number { get; set; }

        [FormFieldPropertyName(Name = "pool")]
        public string Pool { get; set; }

        [FormFieldPropertyName(Name = "prefisso")]
        [Required]
        public string Prefix { get; set; }
    }
}
