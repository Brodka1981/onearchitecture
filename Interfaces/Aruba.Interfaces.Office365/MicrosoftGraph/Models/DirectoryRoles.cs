using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Office365.MicrosoftGraph.Models
{
    public class DirectoryRoles
    {
        public string Id { get; set; }
        public DateTime? DeletedDateTime { get; set; }
        public string Description { get; set; }
        public string DisplayName { get; set; }
        public string RoleTemplateId { get; set; }
    }
}
