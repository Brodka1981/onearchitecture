using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Order;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class OPGetOrdersToPay : OperationBase<GetOrdersToPayParameters, ESecurityPaymentOrdersResult, OPGetOrdersToPayValidator>
    {
        private readonly ISpidBusinessLayer _spidBusinessLayer;

        public OPGetOrdersToPay(GetOrdersToPayParameters parameters, ISpidBusinessLayer spidBusinessLayer) : base(parameters)
        {
            if (spidBusinessLayer == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPGetOrdersToPay", "ISpidBusinessLayer"));

            _spidBusinessLayer = spidBusinessLayer;
        }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override void Reverse() { }

        public override void Run()
        {
            string errorMEssage = string.Empty;
            List<OrderToPay> extracted = new List<OrderToPay>();

            try
            {
                var response = _spidBusinessLayer.GetEsecurityOrdersToPay(Parameter.TechnorailArticle, Parameter.FromDate.Value);
                if (response != null)
                {                    
                    extracted.AddRange(response.ToList());
                }

            }
            catch (Exception e)
            {
                errorMEssage = e.Message;
            }

            Result = new ESecurityPaymentOrdersResult()
            {
                ListOrdersElaborated = extracted,
                Message = errorMEssage
            };

        }
    }
}
