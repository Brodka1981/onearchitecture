using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.Entities
{
    public class MapperWebApiWorkflow
    {
        public string Controller { get; set; }
        public string Action { get; set; }
        public int? CompanyID { get; set; }

        public string WorkflowClassAssembly { get; set; }
        public string WorkflowClassName { get; set; }

        public MapperWebApiWorkflow(string controller, string action, int? companyID, string workflowClassAssembly, string workflowClassName)
        {
            Controller = controller;
            Action = action;
            CompanyID = companyID;

            WorkflowClassAssembly = workflowClassAssembly;
            WorkflowClassName = workflowClassName;
        }

    }
}
