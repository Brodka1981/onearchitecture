using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.Entities
{
    public class WorkflowOperationOption
    {
        public string WorkflowClassName { get; set; }
        public string OperationClassName { get; set; }
        public int? CompanyID { get; set; }
        public int MaxAttemps { get; set; }
        public int NextAttempDelaySec { get; set; }

        public WorkflowOperationOption(string workflowClassName, string operationClassName, int? companyID, int maxAttemps, int nextAttempDelaySec)
        { 
            WorkflowClassName = workflowClassName;
            OperationClassName = operationClassName;
            CompanyID = companyID;
            MaxAttemps = maxAttemps;
            NextAttempDelaySec = nextAttempDelaySec;
        }
    }
}
