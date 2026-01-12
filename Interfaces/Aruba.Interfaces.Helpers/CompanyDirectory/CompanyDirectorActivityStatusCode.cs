using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.CompanyDirectory
{
    public class CompanyDirectorActivityStatusCode
    {
        private CompanyDirectorActivityStatusCode(string value) { Value = value; }

        public string Value { get; private set; }

        public static CompanyDirectorActivityStatusCode Ceased { get { return new CompanyDirectorActivityStatusCode("C"); } }
        public static CompanyDirectorActivityStatusCode Inactive { get { return new CompanyDirectorActivityStatusCode("I"); } }
        public static CompanyDirectorActivityStatusCode Failed { get { return new CompanyDirectorActivityStatusCode("F"); } }
        public static CompanyDirectorActivityStatusCode Cancelled { get { return new CompanyDirectorActivityStatusCode("T"); } }

        public override string ToString()
        {
            return Value;
        }
   
    }
}
