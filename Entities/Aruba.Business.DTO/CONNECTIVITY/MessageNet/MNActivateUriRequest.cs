using System.ComponentModel.DataAnnotations;

namespace Aruba.Business.DTO.CONNECTIVITY.MessageNet
{
    public class MNActivateUriRequest
    {
        [FormFieldPropertyName(Name = "userid")]
        [Required]
        public string UserId { get; set; }

        [FormFieldPropertyName(Name = "uri")]
        public ulong? Uri { get; set; }

        [FormFieldPropertyName(Name = "source")]
        public string Source { get; set; }

        [FormFieldPropertyName(Name = "password")]
        public string Password { get; set; }

    }
}
