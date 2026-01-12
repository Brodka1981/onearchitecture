using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.ExternalProviders.Exentrica
{
    public class AllocateAidpDeVisuRequest
    {
        public string                       IdentityId { get; set; }
        public AidpDeVisuType               DeVisuType { get; set; }        
    }
}
