#region Namespaces

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.ReadModel;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.DnsProvider.Entities;
using Aruba.Interfaces.DnsProvider;
using Aruba.Interfaces.DnsProvider.PowerDNS;

#endregion

namespace Aruba.Workflow.DNS
{
    public class OPSaveSetReverseDNS : OperationBase<DTO.ReverseDNS.SetReverseDNSInternal, bool, NullWorkflowOperationValidator<DTO.ReverseDNS.SetReverseDNSInternal>>
    {
        #region Constructor

        public OPSaveSetReverseDNS(DTO.ReverseDNS.SetReverseDNSInternal parameter) : base(parameter) { }

        #endregion

        #region Overrides

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override void Reverse()
        {
        }

        #endregion

        #region Run method

        public override void Run()
        {
            var model = new DELIVERY_ModelInterface(UserContext);

            //Enqueue the ReverseDNS record to set
            model.EnqueueReverseDns(Parameter.IPAddress, Parameter.HostNames.ToArray());

            Result = true;
        }

        #endregion
    }
}