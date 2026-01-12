using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationsV2.DeviceMigrator.Utilities
{
    public class Convert
    {
        public static Entities.Languages ToLanguage(string languageCode)
        {
            var result = Entities.Languages.en;
            try { result = (Entities.Languages)Enum.Parse(typeof(Entities.Languages), languageCode.Substring(0, 2), true); }
            catch { }
            return result;
        }
    }
}
