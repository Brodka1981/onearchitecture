using System;
using System.Configuration;
using System.Collections.Generic;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.DTO.TECHNORAIL.ESecurity.Order;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Business.Entities.Mapping.Esecurity.Spid.Interface;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class WorkflowPaymentOrdersValidator : WorkflowOperationValidatorBase<OrdersToPaySetup>
    {
        private readonly IBusinessMapper _map;

        public WorkflowPaymentOrdersValidator()
        {
            _map = new BusinessMapper();
        }

        public override void Validate(OrdersToPaySetup body)
        {
            if (body == null)
                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar(new List<string>
                    {
                          "WorkflowPaymentOrdersValidator",
                          "OrdersToPaySetup"
                    }.ToArray())
                    );

            Business.DTO.Enums.ClassOfService classType = Business.DTO.Enums.ClassOfService.Office365;// use this for explode if not found correct
            try
            {
                classType = _map.GetClassOfServiceFromId(body.ClassOfService);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(
                     MessageCodesESecurity.ERR_PAYMENT_INVALID_DATA.AddPar(new List<string>
                     {
                          $"ClassOfService",
                          ex.Message
                     }.ToArray())
                     );
            }

            if (Math.Abs(body.LastDaysQty).Equals(0))
                throw new WorkflowOperationException(
                      MessageCodesESecurity.ERR_PAYMENT_INVALID_DATA.AddPar(new List<string>
                      {
                          $"LastDaysQty",
                          $"not found"
                      }.ToArray())
                      );


            if (Math.Abs(body.IDPrincipalTechnorailArticle).Equals(0))
                throw new WorkflowOperationException(
                      MessageCodesESecurity.ERR_PAYMENT_INVALID_DATA.AddPar(new List<string>
                      {
                          $"IDPrincipalTechnorailArticle",
                          $"not found"
                      }.ToArray())
                      );

            int SubConservationIDArticleOrder = 0, SpidIDArticleOrder = 0;

            if (!int.TryParse(ConfigurationManager.AppSettings["SubConservation.IDArticleOrder"], out SubConservationIDArticleOrder))
                throw new WorkflowOperationException(
                 MessageCodesESecurity.ERR_PAYMENT_INVALID_DATA.AddPar(new List<string>
                 {
                          $"SubConservation.IDArticleOrder configuration",
                          $"not found"
                 }.ToArray())
                 );

            if (!int.TryParse(ConfigurationManager.AppSettings["Spid.IDArticleOrder"], out SpidIDArticleOrder))
                throw new WorkflowOperationException(
                 MessageCodesESecurity.ERR_PAYMENT_INVALID_DATA.AddPar(new List<string>
                 {
                          $"Spid.IDArticleOrder configuration",
                          $"not found"
                 }.ToArray())
                 );


            if (
                (classType.Equals(Business.DTO.Enums.ClassOfService.SubConservation) && !SubConservationIDArticleOrder.Equals(body.IDPrincipalTechnorailArticle))
                ||
                (classType.Equals(Business.DTO.Enums.ClassOfService.Spid) && !SpidIDArticleOrder.Equals(body.IDPrincipalTechnorailArticle))
                )
                throw new WorkflowOperationException(
                     MessageCodesESecurity.ERR_PAYMENT_INVALID_DATA.AddPar(new List<string>
                     {
                          $"IDPrincipalTechnorailArticle",
                          $"{body.IDPrincipalTechnorailArticle} not valid"
                     }.ToArray())
                     );

            int spidRenewDaysLimit;
            if (!int.TryParse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"], out spidRenewDaysLimit))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WorkflowPaymentOrdersValidator", "Config : spidRenewDaysLimit"));

            string conventionCodeImportBE = ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"];
            if (string.IsNullOrWhiteSpace(conventionCodeImportBE))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidAutoRenewValidator", "Config : Spid.Import.ConventionCodeImportBE"));

            string conventionCodeRenewImportBE = ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"];
            if (string.IsNullOrWhiteSpace(conventionCodeRenewImportBE))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidAutoRenewValidator", "Config : Spid.Import.ConventionCodeRenewImportBE"));

        }
    }
}
