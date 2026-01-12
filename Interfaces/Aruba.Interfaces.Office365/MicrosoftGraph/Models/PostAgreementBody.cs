using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Office365.MicrosoftGraph.Models
{
    public class PostAgreementBody
    {
        [Required]
        public string userId { get; set; } // Es. samueledipatti@aruba1api.onmicrosoft.com = ad4da6de-d7ee-41bc-ae9c-f23b3ca1fa1 
        [Required]
        public PrimaryContact primaryContact { get; set; }
        [Required]
        public string templateId { get; } = "117a77b0-9360-443b-8795-c6dedc750cf9";
        [Required]
        public string dateAgreed { get; } = DateTime.Now.ToString("yyyy-MM-dd");

        public PostAgreementBody(string userId, PrimaryContact primaryContact)
        {
            this.userId = userId;
            this.primaryContact = primaryContact;
        }
    }
    public class PrimaryContact
    {
        [Required]
        public string firstName { get; set; }
        [Required] 
        public string lastName { get; set; }
        [Required]
        public string email { get; set; }
        public string phoneNumber { get; set; } = ""; 
    }
}
