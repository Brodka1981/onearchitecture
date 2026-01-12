using Aruba.Notifications.Private.Models.CBA_Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aruba.Notifications.Private.Models.CallBacks.CBA_CallBacks
{
    public class CBA_Request
    {
        public Int32 Company_ID { get; set; }

        public Int32 UserType_ID { get; set; }

        public string User_Login { get; set; }     

        public string User_IPAddress { get; set; }

        public Guid Correlation_ID { get; set; }

        public bool TestRun { get; set; }
    }

    public class CBA_Request<T> : CBA_Request
    {
        public T _Request_Data = default(T);

        public T Request_Data
        {
            get { return _Request_Data; }
            set { _Request_Data = value; }
        }

        public CBA_Request()
        {
            this.Request_Data = Activator.CreateInstance<T>();
        }
    }
    
    public class CBA_Response
    {
        public CBA_Response()
        {
            this.Result_Data = new CBA_Result_Data();
        }

        //public int? UserTypeID_CBA { get; set; }

        //public string User_CBA { get; set; }
       
        public CBA_Result_Data Result_Data { get; set; }
    }

    public class CBA_Result_Data //: IEquatable<CBA_Result_Data> (it's necessary?)
    {
        public static readonly int Success_Code = 0;
        public static readonly int Generic_Error_Code = 1;

        public CBA_Result_Data()
        {
        }

        public bool Success
        {
            get
            {
                return (this.Result != Response_Result.Failed);
            }
            set
            {

            }
        }

        private Response_Result _Result;

        public Response_Result Result
        {
            get
            {
                return _Result;
            }
            set
            {
                _Result = value;

                if (value == Response_Result.Success)
                {
                    if (this.Code != CBA_Result_Data.Success_Code)
                    {
                        this.Code = CBA_Result_Data.Success_Code;
                    }
                }
            }
        }

        public string Message
        { get; set; }

        private int _Code;

        public int Code
        {
            get
            {
                return _Code;
            }
            set
            {
                _Code = value;

                if (_Code == CBA_Result_Data.Success_Code)
                {
                    if (this.Result != Response_Result.Success)
                    {
                        this.Result = Response_Result.Success;
                    }
                }
            }
        }


        //#region IEquatable<ResponseResult> Members  (it's necessary?)

        //public bool Equals(CBA_Result_Data other)
        //{
        //    return (Code == other.Code && Message == other.Message && Result == other.Result && Success == other.Success);
        //}

        //public override bool Equals(object obj)
        //{
        //    return this.Equals(obj as CBA_Result_Data);
        //}

        //#endregion

        #region overrides

        public override string ToString()
        {
            return string.Format("Message: {0}\nResult: {1}\nCode: {2}", this.Message, this.Result, this.Code);
        }

        #endregion

        public enum Response_Result
        {           
            Failed = 0,
            Success = 1,
            Warning = 2,
        }
    }

    #region SetPaid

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

    #endregion
}