using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.CONNECTIVITY.MessageNet
{
    public class MNUploadDocumentRequest
    {
        [FormFieldPropertyName(Name = "userid")]
        [Required]
        public string UserId { get; set; }

        [FormFieldPropertyName(Name = "tipo")]
        [Required]
        public string Type { get; set; }

        [FormFieldPropertyName(Name = "num")]
        public string DocumentNumber { get; set; }

        [FormFieldPropertyName(Name = "data")]
        [Required]
        public DateTime DocumentIssueDate { get; set; }

        [FormFieldPropertyName(Name = "metadata")]
        [Required]
        public string Metadata { get; set; }

        [FormFieldPropertyName(Name = "scadenza")]
        [Required]
        public DateTime DocumentExpiringDate { get; set; }

        [FormFieldPropertyName(Name = "file")]
        [Required]
        public List<FormAttachment> DocumentAttachments { get; set; }
    }
}
