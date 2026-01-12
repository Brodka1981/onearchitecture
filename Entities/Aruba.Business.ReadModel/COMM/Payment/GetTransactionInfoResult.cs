using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class GetTransactionInfoResult
    {
        public TransactionInfo TransactionInfo { get; set; }
    }

    public class TransactionInfo
    {
        public Guid ID { get; set; }
        public bool Success { get; set; }
        public string State { get; set; }
        public string Username { get; set; }
        public int Company_ID { get; set; }
        public int UserType_ID { get; set; }
        public int ProductType_ID { get; set; }
        public bool User_Certified { get; set; }
        public string Holder { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string Order_ID { get; set; }
        public string Description { get; set; }
        public string CustomInfo { get; set; }
        public DateTime? Paid_Date { get; set; }
        public bool AutomaticPayment { get; set; }
        public bool TestPayment { get; set; }
        public DateTime Date_Ins { get; set; }
        public String User_Ins { get; set; }
        public DateTime? Date_Mod { get; set; }
        public String User_Mod { get; set; }

        public List<TransactionInfo_Item> TransactionInfo_Items { get; set; }
    }

    public class TransactionInfo_Item
    {
        public Guid ID { get; set; }
        public string State { get; set; }
        public string Provider { get; set; }
        public string Device { get; set; }
        public int? Device_ID { get; set; }
        public decimal Amount { get; set; }
        public string ShopTransactionId { get; set; }
        public string BankTransactionId { get; set; }
        public DateTime? Paid_Date { get; set; }
        public int? Error_Code { get; set; }
        public string Error_Message { get; set; }
        public string Provider_Error_Code { get; set; }
        public DateTime Date_Ins { get; set; }
        public String User_Ins { get; set; }
        public DateTime? Date_Mod { get; set; }
        public String User_Mod { get; set; }
    }

}
