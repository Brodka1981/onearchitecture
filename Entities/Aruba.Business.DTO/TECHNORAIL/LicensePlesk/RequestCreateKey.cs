using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class RequestCreateKey
    {
        public int IdTypeLicense { get; set; }
        public ICollection<int> IdTypeLicenseAddon { get; set; }
        public string NameTabService { get; set; }
        public string OperatorAssignment { get; set; }
        public string AssignedTo { get; set; }
        public string IP { get; set; } = string.Empty;
        public int? ServiceID { get; set; }

    }

}
