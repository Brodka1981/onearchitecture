using System;
using System.ComponentModel.DataAnnotations;

namespace Aruba.Business.DTO.CONNECTIVITY.MessageNet
{
    public class MNSendPrenotificationRequest
    {
        [FormFieldPropertyName(Name = "np_id")]
        [Required]
        public string NpId { get; set; }

        [FormFieldPropertyName(Name = "codice_ordine_whs")]
        [Required]
        public string CodiceOrdineWhs { get; set; }

        [FormFieldPropertyName(Name = "dac")]
        public DateTime Dac { get; set; }
    }
}
