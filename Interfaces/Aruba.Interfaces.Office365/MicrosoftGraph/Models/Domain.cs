using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Office365.MicrosoftGraph.Models
{
    public class Domain
    {
        public string AuthenticationType { get; set; }
        public string AvailabilityStatus { get; set; }
        public string Id { get; set; }
        public bool? IsAdminManaged { get; set; }
        public bool? IsDefault { get; set; }
        public bool? IsInitial { get; set; }
        public bool? IsRoot { get; set; }
        public bool? IsVerified { get; set; }
        public List<string> SupportedServices { get; set; }
        public int? PasswordValidityPeriodInDays { get; set; }
        public int? PasswordNotificationWindowInDays { get; set; }
        public int? State { get; set; }
    }
}
