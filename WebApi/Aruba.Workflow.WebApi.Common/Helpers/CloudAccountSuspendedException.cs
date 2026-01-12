using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.WebApi.Common.Helpers
{
    class CloudAccountSuspendedException : Exception
    {
        public CloudAccountSuspendedException()
        {
        }

        public CloudAccountSuspendedException(string message)
            : base(message)
        {
        }

        public CloudAccountSuspendedException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
