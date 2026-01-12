using System;
using System.Collections.Generic;
using System.Web;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization;


namespace Aruba.Private.DTO.Billing.CallBacks.CBA
{
    public class VerifyOrderIsToPay_CallBack_Request : CBA_Request<VerifyOrderIsToPay_CallBack_RequestData>
    {
    }

    public class VerifyOrderIsToPay_CallBack_RequestData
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
    }

    public class VerifyOrderIsToPay_CallBack_Response : CBA_Response
    {
    }
}