using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.Entities
{
    public class WorkflowDynamicParameter
    {
        public string Name { get; set; }
        public object Value { get; set; }

        public WorkflowDynamicParameter(string name, Type type, object value)
        {
            Name = name;
            Value = value;
        }
    }
}
