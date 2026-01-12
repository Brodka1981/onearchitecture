using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Business.DTO
{
    public class PaymentReconciliation
    {
        public int Id { get; set; }
        public string ReconciliationCode { get; set; }
        public DateTime CollectionDate { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string Sender { get; set; }
        public string PaymentType { get; set; }
        public string PaymentDetails { get; set; }
        public string ProviderTransactionReference { get; set; }
        public DateTime ExecutionDate { get; set; }
        public string ProviderCode { get; set; }
        public Dictionary<string, List<string>> ExtraInfo { get; set; }
        public string RawData { get; set; }
        public string correlationid { get; set; } = Guid.NewGuid().ToString();
        public string conversationid { get; set; } = Guid.NewGuid().ToString();

        public PaymentType GetPaymentType()
        {
            return (PaymentType)Enum.Parse(typeof(PaymentType), PaymentType);
        }

        public List<string> GetOrders()
        {
            if (ExtraInfo != null && ExtraInfo.ContainsKey("Orders"))
                return ExtraInfo["Orders"];
            else return null;
        }

        public decimal? GetPayPalFee()
        {
            if (ExtraInfo != null && ExtraInfo.ContainsKey("PayPalFee") && ExtraInfo["PayPalFee"].Count > 0)
                return ExtraInfo["PayPalFee"].First().ToDecimal();
            else return null;
        }

        public decimal? GetPaypalNet()
        {
            if (ExtraInfo != null && ExtraInfo.ContainsKey("PayPalNet") && ExtraInfo["PayPalNet"].Count > 0)
                return ExtraInfo["PayPalNet"].First().ToDecimal();
            else return null;

        }

        public string GetAdditionalReference()
        {
            if (ExtraInfo != null && ExtraInfo.ContainsKey("AdditionalReference") && ExtraInfo["AdditionalReference"].Count > 0)
                return ExtraInfo["AdditionalReference"].First().ToString();
            else return null;
        }

        public string GetPaymentReference()
        {
            if (ExtraInfo != null && ExtraInfo.ContainsKey("PaymentReference") && ExtraInfo["PaymentReference"].Count > 0)
                return ExtraInfo["PaymentReference"].First().ToString();
            else return null;
        }

        public int? GerCustomerId()
        {
            if (ExtraInfo != null && ExtraInfo.ContainsKey("CustomerID") && ExtraInfo["CustomerID"].Count > 0)
                return ExtraInfo["CustomerID"].First().ToInt();
            else return null;
        }

        public string GetRecordtype()
        {
            if (ExtraInfo != null && ExtraInfo.ContainsKey("Recordtype") && ExtraInfo["Recordtype"].Count > 0)
                return ExtraInfo["Recordtype"].First().ToString();
            else return null;
        }

        public string GetPostOffice()
        {
            if (GetPaymentType() != DTO.PaymentType.Postagiro &&
                GetPaymentType() != DTO.PaymentType.BollettinoBianco &&
                GetPaymentType() != DTO.PaymentType.BollettinoPremarcato)
                return null;

            if (ExtraInfo != null && ExtraInfo.ContainsKey("PostOffice") && ExtraInfo["PostOffice"].Count > 0)
                return ExtraInfo["PostOffice"].First().ToString();
            else return null;
        }

        public string GetProgressiveFlow()
        {
            if (GetPaymentType() != DTO.PaymentType.Postagiro &&
                GetPaymentType() != DTO.PaymentType.BollettinoBianco &&
                GetPaymentType() != DTO.PaymentType.BollettinoPremarcato)
                return null;

            if (ExtraInfo != null && ExtraInfo.ContainsKey("ProgressiveFlow") && ExtraInfo["ProgressiveFlow"].Count > 0)
                return ExtraInfo["ProgressiveFlow"].First();
            else return null;
        }

        public string GetBulletinRef()
        {
            if (GetPaymentType() != DTO.PaymentType.Postagiro && 
                GetPaymentType() != DTO.PaymentType.BollettinoBianco && 
                GetPaymentType() != DTO.PaymentType.BollettinoPremarcato)
                return null;

            var paymentDetailsSplit = PaymentDetails?.Split('|');

            var indexBulletinRef = (GetPaymentType() == DTO.PaymentType.Postagiro ? 2 : 2);

            if (paymentDetailsSplit != null && paymentDetailsSplit.Count() > indexBulletinRef)
                return paymentDetailsSplit[indexBulletinRef].ToString();
            else return null;
        }

        public string GetCheckBulletinRef()
        {
            if (GetPaymentType() != DTO.PaymentType.BollettinoBianco &&
                GetPaymentType() != DTO.PaymentType.BollettinoPremarcato)
                return null;

            if (ExtraInfo != null && ExtraInfo.ContainsKey("CheckBulletinRef") && ExtraInfo["CheckBulletinRef"].Count > 0)
                return ExtraInfo["CheckBulletinRef"].First();
            else return null;
        }

        public string GetBulletinVCC()
        {
            if (GetPaymentType() != DTO.PaymentType.Postagiro &&
                GetPaymentType() != DTO.PaymentType.BollettinoBianco &&
                GetPaymentType() != DTO.PaymentType.BollettinoPremarcato)
                return null;

            var paymentDetailsSplit = PaymentDetails?.Split('|');

            var indexBulletinVCC = (GetPaymentType() == DTO.PaymentType.Postagiro ? 0 : 0);

            if (paymentDetailsSplit != null && paymentDetailsSplit.Count() > indexBulletinVCC)
                return paymentDetailsSplit[indexBulletinVCC].ToString();
            else return null;
        }

        public string GetCro()
        {
            if (GetPaymentType() != DTO.PaymentType.Bonifico)
                return null;

            var paymentDetailsSplit = PaymentDetails?.Split('|');

            var indexCro = 0;

            if (paymentDetailsSplit != null && paymentDetailsSplit.Count() > indexCro)
                return paymentDetailsSplit[indexCro].ToString();
            else return null;
        }
    }

    public class PaymentReconciliation_Result
    {
        public List<string> OrderIds { get; set; }
        public int PaymentId { get; set; }
        public List<string> Messages { get; set; }
    }

    public enum PaymentType
    {
        BollettinoBianco = 98,
        BollettinoPremarcato = 99,
        BollettinoPostale = 100,
        Postagiro = 122,
        CartaCredito = 101,
        Bonifico = 102,
        PayPal = 119,
        Ingenico = 124
    }

    public enum IngenicoOperationToDo
    {
        Process = 1,
        Skip = 2,
        Warning = 3,
        Unknow = 4
    }
    public enum IngenicoPaymentType
    {
        UNKNOW = 0,
        CREDIT_CARD = 1,
        BANK_TRANSFER = 2
    }
    public enum IngenicoTransactionType
    {
        Payment = 0,
        Refund = 1,
        Unknow = 2
    }

    public class ExtraTargetsPaymentReconciliation
    {
        public List<string> Orders { get; set; }
        public List<string> Invoices { get; set; }
        public List<string> PaymentNumbers { get; set; }
        public string CustomerName { get; set; }
        public string Description { get; set; }
    }

    public class GetPayments_Result
    {
        public int PaymentId { get; set; }
        public Nullable<int> DataPaymentId { get; set; }
        public Nullable<int> OrderId { get; set; }
        public string PaymentType { get; set; }
        public string IngenicoPaymentId { get; set; }
        public Nullable<int> IngenicoPaymentTypeId { get; set; }
        public Nullable<decimal> AmountPaid { get; set; }
        public Nullable<System.DateTime> CollectionDate { get; set; }
    }

    public class GetItemPaymentInfosByOrderid_Result
    {
        public Nullable<int> OrderId { get; set; }
        public int ItemsId { get; set; }
        public Nullable<int> ArticleId { get; set; }
        public string ArticleDescr { get; set; }
        public Nullable<int> PaymentId { get; set; }
        public int AdditionalServicesId { get; set; }
    }

    public class GetItemsForSetPaidByOrderId_Result
    {
        public Nullable<int> OrderId { get; set; }
        public int ItemsId { get; set; }
        public Nullable<int> ArticleId { get; set; }
        public string ArticleDescr { get; set; }
        public Nullable<int> PaymentId { get; set; }
        public int AdditionalServicesId { get; set; }
    }

    public class GetCloudOrderData_Result
    {
        public Nullable<int> OrderArticleId { get; set; }
        public Nullable<int> ArticleId { get; set; }
        public int OrderId { get; set; }
        public int ItemsId { get; set; }
        public Nullable<decimal> Cost { get; set; }
        public short TaxRateid { get; set; }
        public decimal TaxRatePercentage { get; set; }
        public bool ClosingInvoiceFlag { get; set; }
    }

    public class InfoBundleOrder_Result
    {
        public bool IsBundle { get; set; }
        public int ParentOrderId { get; set; }
    }

    public class GetReformulatedOrder_Result
    {
        public int CanceledOrderId { get; set; }
        public int ReformulatedOrderId { get; set; }
        public DateTime InsertDate { get; set; }
        public string InsertionOperator { get; set; }
    }

    public class CheckProcess_Result
    {
        public bool Exit { get { return (!PerformInsertPayment && !PerformUpdatePayment && !PerformSetPaid && !PerformUpdateOrderCost) || ForceExit; } }
        public bool ForceExit { get; set; }
        public bool ForceOk { get; set; }
        public bool PerformInsertPayment { get; set; }
        public bool PerformUpdatePayment { get; set; }
        public bool PerformIntertLogPayment { get; set; }
        public bool PerformUpdateCommunication { get; set; }
        public bool PerformSetPaid { get; set; }
        public bool PerformUpdateOrderCost { get; set; }
        public List<int> ExplodedOrderIds { get; set; } = new List<int>();

        //public PaymentReconciliation Parameter { get; set; }

        public int PaymentId { get; set; }
        public int PaymentIdFromOrderId { get; set; }
        public IngenicoPaymentType IngenicoPaymentType { get; set; }

        //public DateTime CollectionDate { get; set; }
        //public decimal Amount { get; set; }
        public bool OrderExists { get; set; }
        public bool IsAdvancedOrder { get; set; }
        public bool IngenicoUpdateOnlyDate { get; set; }

        public int CloudFoundItemId { get; set; }
        public decimal CloudFoundTaxRatePercentage { get; set; }

        public List<string> Message { get; set; } = new List<string>();
        public bool EnableScrapCreationTechnorail { get; set; }

        public Communication_Result Communication { get; set; }
        public int CheckPaymentDataFlow { get; set; } = 1;
        public int UpdateAmount { get; set; }

    }

    public class CheckIngenico_Result
    {
        public string Description { get; set; }
        public int StatusId { get; set; }
        public IngenicoOperationToDo IngenicoOperationToDo { get; set; } = IngenicoOperationToDo.Unknow;
        public IngenicoPaymentType IngenicoPaymentType { get; set; } = IngenicoPaymentType.UNKNOW;
        public IngenicoTransactionType IngenicoTransactionType { get; set; } = IngenicoTransactionType.Payment;
    }

    public class Communication_Result
    {
        public int? CommunicationId;
        public bool CommunicationExists;
        public List<string> OrderIds = new List<string>();
        public string DescriptionAnomaly;
        public bool AnomalyOrderMismatch;
    }


}
