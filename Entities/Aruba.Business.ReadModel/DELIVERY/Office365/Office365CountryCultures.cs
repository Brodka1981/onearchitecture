using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class Office365CountryCultures
    {
        public int CultureId { get; set; }
        public string CultureName { get; set; }
        public string DisplayName { get; set; }
        public string CountryISO2 { get; set; }
        public Nullable<int> CountryOrder { get; set; }
    }
}
