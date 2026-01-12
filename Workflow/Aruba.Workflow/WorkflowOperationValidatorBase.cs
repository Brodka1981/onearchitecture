using Aruba.Interfaces.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow
{
    public abstract class WorkflowOperationValidatorBase<Tin>
    {
        public UserContext UserContext { get; set; }
        public string ClientIP { get; set; }
        public string SessionID { get; set; }

        public abstract void Validate(Tin body);
        
        public virtual bool ToBeValidated(Tin body) { return true; }
    }
}
