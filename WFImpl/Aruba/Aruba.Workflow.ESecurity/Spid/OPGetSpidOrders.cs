using Aruba.Business.DTO.ESecurity;
using Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Order;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.Spid.OPValidators;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPGetSpidOrders : OperationBase<GetSpidOrdersParameter, EsecurityGetSpidOrdersResult, GetSpidOrdersParameterValidator>
    {
        private readonly ISpidBusinessLayer _spidBusinessLayer;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        public override void Reverse() { }
        
        public OPGetSpidOrders(ISpidBusinessLayer spidBusinessLayer, GetSpidOrdersParameter parameter) : base(parameter)
        {
            if (spidBusinessLayer == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(nameof(OPGetSpidOrders), "ISpidBusinessLayer"));

            _spidBusinessLayer = spidBusinessLayer;
        }

        public override void Run()
        {
            Result = new EsecurityGetSpidOrdersResult()
            {
                Message = string.Empty,
                Success = true,
                ServicesHasOrder = null
            };

            try
            {
                 var res = _spidBusinessLayer.GetServicesHasOrderFromDate(
                    DateTime.Now.AddDays(-Parameter.PaymentDeadlineDays).Date,
                    false, 
                    true);

                if (res != null)
                    Result.ServicesHasOrder = new List<int>(res.Select(b => b.Value).Distinct());                
            }
            catch (Exception ex)
            {
                Result.Message = ex.Message;
                Result.Success = false;
            }
        }
    }
}
