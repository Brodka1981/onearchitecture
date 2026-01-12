using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.Entities
{
    public class MapperWorkflowQueue
    {
        public string WorkflowClassAssembly { get; set; }
        public string WorkflowClassName { get; set; }
        public int? CompanyID { get; set; }
        public bool? IsAsync { get; set; }
        public string ConfigQueueName { get; set; }

        public MapperWorkflowQueue(string workflowClassAssembly, string workflowClassName, int? companyID, bool? isAsync, string configQueueName)
        {
            WorkflowClassAssembly = workflowClassAssembly;
            WorkflowClassName = workflowClassName;
            CompanyID = companyID;
            IsAsync = isAsync;

            ConfigQueueName = configQueueName;
        }

    }
}
