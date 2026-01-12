using System;
using System.ComponentModel.DataAnnotations;

namespace Aruba.Business.DTO.CONNECTIVITY.MessageNet
{
    public class MNAddFlatRequest
    {
        [FormFieldPropertyName(Name = "uri")]
        [Required]
        public string Uri { get; set; }

        [FormFieldPropertyName(Name = "flat_id")]
        [Required]
        public int FlatId { get; set; }

        [Obsolete("Only needed for Mock")]
        public string MockedUserId { get; set; }
    }
}
