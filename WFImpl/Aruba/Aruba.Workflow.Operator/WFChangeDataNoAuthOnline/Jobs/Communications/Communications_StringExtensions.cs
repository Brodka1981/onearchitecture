using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Operator.WFChangeDataNoAuthOnline.Jobs.Communications
{

    public static class Communications_StringExtensions
    {
        public static bool CompareIdsStatus(this string str, string stateToCompareWith)
        {
            // Compare the string with the enum's name
            return Extender.Equals_IgnoreCase(str, stateToCompareWith);
        }
    }


}
