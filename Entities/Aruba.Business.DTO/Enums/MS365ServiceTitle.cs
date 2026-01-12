using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.Enums
{
    public class MS365ServiceTitle
    {
        public MS365ServiceTitle()
        {
            Titles = new List<string>();
            Titles.Add(Microsoft_365_Business_Basic);
            Titles.Add(Microsoft_365_Apps_For_Business);
            Titles.Add(Microsoft_365_Business_Standard);
        }
        public const string Microsoft_365_Business_Basic = "Microsoft 365 Business Basic";
        public const string Microsoft_365_Apps_For_Business = "Microsoft 365 Apps For Business";
        public const string Microsoft_365_Business_Standard = "Microsoft 365 Business Standard";
        public List<string> Titles { get; set; }
    }
}
