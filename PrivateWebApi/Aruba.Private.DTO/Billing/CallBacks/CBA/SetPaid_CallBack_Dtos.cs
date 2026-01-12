using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aruba.Private.DTO.Billing.CallBacks.CBA
{    
    public class SetPaid_CallBack_Request : CBA_Request<SetPaid_CallBack_RequestData>
    {
    }

    public class SetPaid_CallBack_RequestData
    {
        public Guid Transaction_ID { get; set; }

        public DateTime Paid_Date { get; set; }

        public decimal Amount { get; set; }

        public string Order_ID { get; set; }

        public int? Account_ID { get; set; }

        public int ProductType_ID { get; set; }

        public bool User_Certified { get; set; }

        public string Holder { get; set; }

        public string Description { get; set; }

        public Currency Currency { get; set; }

        public string[] CustomInfo { get; set; }

        public bool AutomaticPayment { get; set; }

        public DateTime Date_Ins { get; set; }

        public String User_Ins { get; set; }

        public DateTime? Date_Mod { get; set; }

        public String User_Mod { get; set; }

        public ICollection<Transaction_Item> Transaction_Items { get; set; }

        public class Transaction_Item
        {
            public Guid Transaction_Item_ID { get; set; }

            public decimal Amount { get; set; }

            public DateTime Paid_Date { get; set; }

            public string AuthorizationCode { get; set; }

            public string ShopTransactionId { get; set; }

            public string BankTransactionId { get; set; }

            public Provider Provider { get; set; }

            public Device Device { get; set; }

            public int? Device_ID { get; set; }

            public bool Device_IsDuplicate { get; set; }

            public int? Device_ID_AlreadyRegistered { get; set; }

            public String TokenMasked { get; set; }

            public DateTime TokenExpiryDate { get; set; }

            public DateTime Date_Ins { get; set; }

            public String User_Ins { get; set; }

            public DateTime? Date_Mod { get; set; }

            public String User_Mod { get; set; }
        }
    }

    public class SetPaid_CallBack_Response : CBA_Response
    {
    }
}