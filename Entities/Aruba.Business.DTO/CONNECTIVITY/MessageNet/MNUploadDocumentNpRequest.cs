using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Aruba.Business.DTO.CONNECTIVITY.MessageNet
{
    public class MNUploadDocumentNpRequest
    {
        [FormFieldPropertyName(Name = "userid")]
        [Required]
        public string UserId { get; set; }

        [FormFieldPropertyName(Name = "np_id")]
        [Required]
        public string NpId { get; set; }

        [FormFieldPropertyName(Name = "tipo")]
        [Required]
        public string Type { get; set; }

        [FormFieldPropertyName(Name = "data")]
        [Required]
        public DateTime DocumentIssueDate { get; set; }

        [FormFieldPropertyName(Name = "scadenza")]
        [Required]
        public DateTime DocumentExpiringDate { get; set; }

        [FormFieldPropertyName(Name = "metadata")]
        [Required]
        public string Metadata { get; set; }

        [FormFieldPropertyName(Name = "file")]
        [Required]
        public List<FormAttachment> DocumentAttachments { get; set; }
    }
}
