using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public sealed class CloudState
    {
        public bool IsRunning { get; set; }

        public DateTime? LastSyncedDate { get; set; }

        public bool? HasErrors { get; set; }

        public string ErrorMessage { get; set; }

        public int? MessageBrokerMessageId { get; set; }

        public string InfoMessage { get; set; }
    }
}
