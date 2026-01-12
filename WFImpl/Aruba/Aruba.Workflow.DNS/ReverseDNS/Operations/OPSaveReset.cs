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
using Aruba.Interfaces.DnsProvider;
using Aruba.Interfaces.DnsProvider.PowerDNS;

#endregion

namespace Aruba.Workflow.DNS
{
    public class OPSaveReset : OperationBase<DTO.ReverseDNS.ResetInternal, bool, NullWorkflowOperationValidator<DTO.ReverseDNS.ResetInternal>>
    {
        #region Constructor

        public OPSaveReset(DTO.ReverseDNS.ResetInternal parameter) : base(parameter) { }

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

            Parameter.IPAddresses.ForEach(ip =>
            {
                //Enqueue the ReverseDNS reset record to set
                model.EnqueueReverseDns(ip, new string[] { });
            });

            Result = true;
        }

        #endregion
    }
}