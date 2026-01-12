using Aruba.Business.DTO;
using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Net;

namespace Aruba.Interfaces.Model
{
    public class TECHNO_OPER_ModelInterface : ModelInterfaceBase
    {
        ArubaTechnorailDAL dal = new ArubaTechnorailDAL();

        private System.Data.Entity.DbContextTransaction _technorailTransaction;

        public TECHNO_OPER_ModelInterface(UserContext userContext) : base(userContext) { }

        public void BeginTransaction()
        {
            _technorailTransaction = dal.ArubaTechnorailContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
        }

        public void RollbackTransaction()
        {
            if (_technorailTransaction != null)
            {
                _technorailTransaction.Rollback();
                _technorailTransaction.Dispose();
                _technorailTransaction = null;
            }
        }

        public void CommitTransaction()
        {
            if (_technorailTransaction != null)
            {
                _technorailTransaction.Commit();
                _technorailTransaction.Dispose();
                _technorailTransaction = null;
            }
        }

        public bool UpdatePayment(PaymentType paymentType, int paymentId, decimal amount, DateTime collectionDate,
                                    bool orderExists, bool advanceOrder, string ingenicoPaymentId, int? ingenicoPaymentTypeId,
                                    string ingenicoPaymentReference, bool ingenicoUpdateOnlyDate, int checkPaymentDataFlow, 
                                    int updateAmount, string postOffice, int paymentIdFromOrderId, string progressiveLoad, string cRO)
        {
            ObjectParameter updatePayment = new ObjectParameter("return", typeof(bool));
            dal.ArubaTechnorailContext.USP_PaymentReconciliation_UpdatePayment(paymentType.ToString(), paymentId, amount, collectionDate,orderExists, advanceOrder, 
                                                                                ingenicoPaymentId, Convert.ToByte(ingenicoPaymentTypeId), ingenicoPaymentReference, 
                                                                                ingenicoUpdateOnlyDate, postOffice, paymentIdFromOrderId, progressiveLoad, checkPaymentDataFlow, 
                                                                                updateAmount, cRO, updatePayment);

            return updatePayment.Value.ToBool();
        }

        public int? InsertPayment(PaymentType paymentType, decimal amount, DateTime collectionDate, bool orderExists,
                                    DateTime paymentDate, string paymentDetails, decimal? rateCost,
                                    decimal? netCost, int? ingenicoPaymentTypeId, string ingenicoPaymentReference, 
                                    string postOffice, string VCY, string bulletinRef, string checkBulletinRef, string progressiveLoad, string cRO)
        {
            var missingOrder = orderExists ? 0 : 1;


            if (paymentType == PaymentType.Postagiro) 
            {
                checkBulletinRef = (long.Parse(bulletinRef) % 93).ToString();
                while (checkBulletinRef.Length < 2)
                    checkBulletinRef = "0" + checkBulletinRef;
            }

            ObjectParameter paymentId = new ObjectParameter("paymentId", typeof(int?));
            ObjectParameter codeError = new ObjectParameter("return", typeof(int));
            ObjectParameter descriptionError = new ObjectParameter("errorDescription", typeof(string));
            dal.ArubaTechnorailContext.USP_PaymentReconciliation_InsertPayment(paymentType.ToString(), amount, collectionDate, missingOrder, paymentDate.ToString("dd/MM/yyyy"), paymentDetails, paymentDetails, rateCost, 
                netCost, paymentDetails, Convert.ToByte(ingenicoPaymentTypeId), ingenicoPaymentReference, postOffice, VCY, 
            bulletinRef, paymentDate, progressiveLoad, checkBulletinRef, orderExists, cRO, paymentId, descriptionError, codeError);


            //throw new Exception("DEBUG: return --> " + (codeError.Value != null ? codeError.Value.ToInt().ToString() : "NULL") + " - errorDescription --> " + (descriptionError.Value != null ? descriptionError.Value.ToString() : "NULL"));

            if (codeError.Value.ToInt() != 0)
                throw new WorkflowOperationException(MessageCodesPaymentReconciliation.ERR_CREATEPAYMENT_ERROR.AddPar(descriptionError.Value.ToString()));

            return paymentId.Value.ToIntNull();
        }

        public int? RollBackInsertPayment(int paymentId)
        {
            ObjectParameter codeError = new ObjectParameter("return", typeof(int));
            ObjectParameter descriptionError = new ObjectParameter("errorDescription", typeof(string));
            dal.ArubaTechnorailContext.USP_PaymentReconciliation_RollBackInsertPayment(paymentId, descriptionError, codeError);

            if (codeError.Value.ToInt() != 0)
                throw new WorkflowOperationException(MessageCodesPaymentReconciliation.ERR_ROLLBACK_CREATEPAYMENT_ERROR.AddPar(descriptionError.Value.ToString()));

            return codeError.Value.ToIntNull();
        }

        public bool UpdateOrderCost(int orderId, int itemId, decimal amount, decimal vatRate)
        {
            decimal cost = (100 * amount) / (100 + vatRate);
            cost = ((int)(cost * 10000)) / 10000;

            var codeError = new ObjectParameter("return", typeof(int));
            var descriptionError = new ObjectParameter("errorDescription", typeof(string));
            dal.ArubaTechnorailContext.USP_PaymentReconciliation_UpdateOrderCost(orderId, itemId, cost, descriptionError, codeError);

            if (codeError.Value.ToInt() != 0)
                throw new WorkflowOperationException(MessageCodesPaymentReconciliation.ERR_UPDATEORDERCOST_FAILED.AddPar(descriptionError.Value.ToString()));

            return true;
        }

        private List<GetItemsForSetPaidByOrderId_Result> GetItemsForSetPaidByOrderId(int orderId)
        {
            return dal.ArubaTechnorailContext.USP_PaymentReconciliation_GetItemsForSetPaidByOrderId(orderId).Select(itemsForSetPaid =>
            new GetItemsForSetPaidByOrderId_Result
            {
                OrderId = itemsForSetPaid.OrderId,
                ItemsId = itemsForSetPaid.ItemsId,
                ArticleId = itemsForSetPaid.ArticleId,
                ArticleDescr = itemsForSetPaid.ArticleDescr,
                PaymentId = itemsForSetPaid.PaymentId,
                AdditionalServicesId = itemsForSetPaid.AdditionalServicesId
            }).ToList();
        }

        public bool SetPaidOrders(PaymentType paymentType, int paymentId, List<int> explodedOrderIds, bool sendEmail)
        {
            var itemIds = string.Empty;

            explodedOrderIds.ForEach(orderId =>
                                 GetItemsForSetPaidByOrderId(orderId).Where(item => item.ItemsId > 0).ToList()
                                     .ForEach(list =>
                                          itemIds += list.ItemsId + ";"));

            var strExplodedOrderIds = string.Join(";", explodedOrderIds.ToArray());

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            var managementPaymentService = new ServiceManager().GetGestionePagamentiService();

            var result = managementPaymentService.ImpostaPagatoAsync(paymentId.ToString(), strExplodedOrderIds, itemIds, GetPaymentTypeNumber(paymentType), sendEmail).Result;
            //System.Threading.Thread.Sleep(200);

            if (result.ErrorNumber != "0")
                throw new WorkflowOperationException(MessageCodesPaymentReconciliation.ERR_SETPAID_FAILED.AddPar(result.ErrorDescription));

            return true;
        }

        public bool UpdateCommunication(PaymentType paymentType, int? paymentId, int communicationPaymentDataId, bool? adnormalOrders,bool? abnormalPaidSetup, string anomalyDescription)
        {
            ObjectParameter UpdateCommunication = new ObjectParameter("return", typeof(bool));

            dal.ArubaTechnorailContext.USP_PaymentReconciliation_UpdateCommunication(paymentType.ToString(), paymentId, communicationPaymentDataId, adnormalOrders, abnormalPaidSetup, anomalyDescription, UpdateCommunication);

            return UpdateCommunication.Value.ToBool();
        }

        public bool LogPaymentId(int? paymentId, string note)
        {
            ObjectParameter Logged = new ObjectParameter("return", typeof(bool));

            dal.ArubaTechnorailContext.USP_PaymentReconciliation_LogPaymentId(paymentId, note, Logged);

            return Logged.Value.ToBool();
        }

        private long GetPaymentTypeNumber(PaymentType paymentType) 
        {
            return paymentType.Equals(PaymentType.BollettinoBianco) || paymentType.Equals(PaymentType.BollettinoPremarcato) ? (long)PaymentType.BollettinoPostale : (long)paymentType;
        }
    }
}
