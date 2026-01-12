using System.ComponentModel.DataAnnotations;

namespace Aruba.Business.DTO.CONNECTIVITY.MessageNet
{
    public class MNSendExecutionRequest
    {
        [FormFieldPropertyName(Name = "np_id")]
        [Required]
        public string NpId { get; set; }
    }
}
