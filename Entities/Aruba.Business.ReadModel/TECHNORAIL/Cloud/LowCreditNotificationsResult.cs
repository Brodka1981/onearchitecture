using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class LowCreditNotificationsResult
    {

        public Dictionary<int, string> ProcessedUsers { get; }

        public LowCreditNotificationsResult()
        {
            ProcessedUsers = new Dictionary<int, string>();
        }
    }
}
