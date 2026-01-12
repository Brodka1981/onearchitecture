using Aruba.Business.DTO.CONNECTIVITY.MessageNet;
using System.ComponentModel.DataAnnotations;

namespace Aruba.Interfaces.Connectivity.MessageNet
{
    public class MNBindAddressToNumberRequest
    {
        [FormFieldPropertyName(Name = "number")]
        [Required]
        public string Number { get; set; }

        [FormFieldPropertyName(Name = "town")]
        [Required]
        public string Town { get; set; }

        [FormFieldPropertyName(Name = "address")]
        [Required]
        public string Address { get; set; }

        [FormFieldPropertyName(Name = "cap")]
        [Required]
        public string Cap { get; set; }

        [FormFieldPropertyName(Name = "location")]
        [Required]
        public string Location { get; set; }

    }
}
