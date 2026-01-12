using System;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Globalization;
using System.Linq;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class OPSaveOrderSms : OperationBase<DTO.SmsOrder, ReadModel.SmsOrderResult, NullWorkflowOperationValidator<DTO.SmsOrder>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSaveOrderSms(DTO.SmsOrder parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            try
            {
                string salesAreaName = ConfigurationManager.AppSettings["Sms.SalesAreaName"];
                int idRivAna = Convert.ToInt32(ConfigurationManager.AppSettings["Sms.SaveOrder.IDRivAna"]);
                bool useTrendooForNewProfiles = Convert.ToBoolean(ConfigurationManager.AppSettings["Sms.SaveOrder.UseTrendooForNewProfiles"]);

                var technorailDal = new ArubaTechnorailDAL();
                var commSysDal = new ArubaCommSysReadDAL();

                int? salesAreaId = technorailDal.ArubaTechnorailContext.USP_GetIdAreaVendita(salesAreaName).SingleOrDefault();
                if (!salesAreaId.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_SAVEORDER_SALESAREA_NOTFOUND.AddPar(salesAreaName));
                }

                var productArticleMapping = commSysDal.Context.GetProductTechnorailMappingArticleVariant(Parameter.ProductCode).SingleOrDefault();
                if (productArticleMapping == null)
                {
                    throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_SAVEORDER_ARTICLEMAPPING_NOTFOUND.AddPar(Parameter.ProductCode));
                }
                if (!productArticleMapping.IDVarianteArticolo_Technorail.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_SAVEORDER_ARTICLEMAPPING_INCOMPLETE.AddPar(Parameter.ProductCode));
                }

                int productArticleVariantId = productArticleMapping.IDVarianteArticolo_Technorail.Value;
                string productBillId = technorailDal.ArubaTechnorailContext.USP_SmsCart_GetBillIdByArticleVariant(productArticleVariantId).SingleOrDefault();
                if (string.IsNullOrWhiteSpace(productBillId))
                {
                    throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_SAVEORDER_BILLMAPPING_NOTFOUND.AddPar(productArticleVariantId));
                }

                var productArticleDetails = technorailDal.ArubaTechnorailContext.USP_SmsCart_GetArticleVariantDetails(productArticleMapping.TechnorailID, productArticleVariantId).SingleOrDefault();
                if (productArticleDetails == null)
                {
                    throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_SAVEORDER_ARTICLEVARIANTDETIALS_NOTFOUND.AddPar(productArticleVariantId));
                }

                string inputPrice = productArticleDetails.Costo.ToString(CultureInfo.InvariantCulture);
                var returnValueParameter = new ObjectParameter("return", typeof(int));
                var errorDescriptionParameter = new ObjectParameter("descErrore", typeof(string));

                if (!Parameter.SmsProfileId.HasValue)
                {
                    technorailDal.ArubaTechnorailContext.USP_SmsMobyt_InserisciPrimoOrdine(inputPrice, null, Parameter.Login, false,
                        null, idRivAna, ClientIP, salesAreaId, null, null, productBillId, errorDescriptionParameter, returnValueParameter);                    
                }
                else
                {
                    technorailDal.ArubaTechnorailContext.USP_SmsMobyt_InserisciOrdineRinnovo(Parameter.SmsProfileId, inputPrice, null, idRivAna, ClientIP, salesAreaId, null, null,
                        productBillId, errorDescriptionParameter, returnValueParameter);
                }

                //Get ServiceId (remove this part when USP_SmsMobyt_InserisciPrimoOrdine will return serviceId and value it)
                int returnValue = (int)returnValueParameter.Value;
                if (returnValue < 0)
                {
                    throw new InvalidOperationException((string)errorDescriptionParameter.Value);
                }

                var serviceId = Parameter.SmsProfileId;
                if (!serviceId.HasValue && returnValue > 0)
                {
                    var items = technorailDal.ArubaTechnorailContext.USP_Items_GetItemsByOrderId(returnValue).ToList();
                    if (items != null && items.Any())
                    {
                        serviceId = items.FirstOrDefault().IDCollegamento;
                    }
                }
                //END Get ServiceId

                Result = new ReadModel.SmsOrderResult
                {
                    ServiceID = serviceId ?? 0,
                    OrderID = returnValue,
                    TotalPrice = productArticleDetails.Costo,
                    SmsQuantity = productArticleDetails.Quantita
                };
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_SAVEORDER_FAILED, e);
            }
        }

        public override void Reverse()
        {
        }
    }
}