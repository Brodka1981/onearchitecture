using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.Entities
{
    public class WorkflowAnagraphicDataUpdateException:Exception
    {
        public WorkflowAnagraphicDataUpdateException()
        {
        }

        public WorkflowAnagraphicDataUpdateException(string message)
            : base(message)
        {
        }

        public WorkflowAnagraphicDataUpdateException(string message, Exception inner)
            : base(message, inner)
        {
        }


    }

}
