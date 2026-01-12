using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.SSO
{
    public class GetSsoDestionationInfo
    {

        public string DestinationHttpMethod { get; set; }
        public string DestinationUrl { get; set; }
        public List<string> RequiredBrandCodes { get; set; }
        public List<int> RequiredSubjectTypes { get; set; }
        public List<string> RequiredRoles { get; set; }
    }
}
