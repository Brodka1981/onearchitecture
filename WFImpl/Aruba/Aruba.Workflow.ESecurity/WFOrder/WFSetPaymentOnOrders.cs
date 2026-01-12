using Aruba.Business.DTO.ESecurity;
using Aruba.Business.DTO.TECHNORAIL.ESecurity.Order;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Order;
using Aruba.Interfaces.Esecurity;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Linq;
using System.Text;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class WFSetPaymentOnOrders : WorkflowBase<OrdersToPaySetup, ESecurityPaymentOrdersResult, WorkflowPaymentOrdersValidator>
    {

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>();
        }

        public WFSetPaymentOnOrders(MessageBrokerRequest message) : base(message)
        {
            int spidRenewDaysLimit = int.Parse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"]);
            var config = new Business.ReadModel.SpidBusinessConfiguration(
                ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"],
                            ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"],
                            spidRenewDaysLimit
                );

            var spidBusinessLayer = new SPIDBL(
                new ProviderMapper(),
                new BusinessMapper(),
                UserContext,
                config);

            this.Steps.Add(new OPGetOrdersToPay(
                new GetOrdersToPayParameters(),
                spidBusinessLayer
                ));


            this.Steps.Add(new OPSetPaymentOnFreeOrders(
                new SetPaymentOnFreeOrdersParameters()
                {
                    ListOrdersToPay = new List<OrderToPay>()
                },
                spidBusinessLayer
                ));

            this.Steps.Add(new OPSetPaymentOnOrdersInConvention(
                new SetPaymentOnOrdersInConventionParameters()
                {
                    ListOrdersToPay = new List<OrderToPay>()
                },
                spidBusinessLayer
                ));

        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {            
            switch (CurrentStepNumber)
            {
                case 1:
                    var fromDate = DateTime.Now.Date.AddDays(Parameter.LastDaysQty);

                    var par1 = GetStepOperation<OPGetOrdersToPay>().Parameter;
                    par1.FromDate = fromDate;
                    par1.TechnorailArticle = Parameter.IDPrincipalTechnorailArticle;
                    break;

                case 2:
                    var list = new List<OrderToPay>();

                    if (previousOperation != null)
                        list.AddRange(previousOperation.GetResult<ESecurityPaymentOrdersResult>().ListOrdersElaborated);

                    var par2 = GetStepOperation<OPSetPaymentOnFreeOrders>().Parameter;
                    par2.ListOrdersToPay.AddRange(list);
                    break;

                case 3:

                    var list2 = new List<OrderToPay>();

                    if (previousOperation != null)
                        list2.AddRange(previousOperation.GetResult<ESecurityPaymentOrdersResult>().ListOrdersElaborated);

                    var par3 = GetStepOperation<OPSetPaymentOnOrdersInConvention>().Parameter;
                    par3.ListOrdersToPay.AddRange(list2);
                    break;
            }

        }

        public override ESecurityPaymentOrdersResult GetResult()
        {
            var stringBuilder = new StringBuilder();
            stringBuilder.AppendLine($"Class of Service: {new BusinessMapper().GetClassOfServiceFromId(Parameter.ClassOfService)}");
            stringBuilder.AppendLine($"Interval Search : [{DateTime.Now.Date.AddDays(Parameter.LastDaysQty).ToShortDateString()} - {DateTime.Now.Date.ToShortDateString()} ]");

            var lastStepResult = GetStepOperation<OPSetPaymentOnOrdersInConvention>().GetResult<ESecurityPaymentOrdersResult>();

            if (lastStepResult.ListOrdersElaborated.Any())
            {
                foreach (var item in lastStepResult.ListOrdersElaborated.Where(x => !x.Processed || !x.Failed))
                {
                    stringBuilder.AppendLine($"Order: {item.IdOrdine} Error: {item.MessageError}");

                }
            }

            stringBuilder.AppendLine($"Total orders : {lastStepResult.CountTotal} - {lastStepResult.CountProcessed} processed, {lastStepResult.CountFailed} failed, {lastStepResult.CountSkipped} skipped.");

            Result = new ESecurityPaymentOrdersResult() { ListOrdersElaborated = new List<OrderToPay>(lastStepResult.ListOrdersElaborated), Message = stringBuilder.ToString() };

            return Result;
        }

    }

}