using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.C4C
{
     public  class DocumentHelper
    {

        private static readonly string ColocationList = ConfigurationManager.AppSettings["C4C.Codes.ColocationLists"];
        private static readonly string ProductSheets = ConfigurationManager.AppSettings["C4C.Codes.ProductSheets"];
        private static readonly string WelcomePacks = ConfigurationManager.AppSettings["C4C.Codes.WelcomePacks"];


        public string[] GetColocationList()
        {
            return ColocationList.Split(',');
        }

        public string[] GetProductSheets()
        {
            return ProductSheets.Split(',');
        }

        public string[] GetWelcomePacks(List<int> farmsId)
        {
            var welcomePacksDict = WelcomePacks.Split(';')
                                  .Select(pair => pair.Split(':'))
                                  .ToDictionary(pair => pair[0], pair => pair[1]);


            string[] values = farmsId
                    .Where(key => welcomePacksDict.ContainsKey(key.ToString()))
                    .Select(key => welcomePacksDict[key.ToString()])
                    .ToArray();

            return values;
        }
    }
}
