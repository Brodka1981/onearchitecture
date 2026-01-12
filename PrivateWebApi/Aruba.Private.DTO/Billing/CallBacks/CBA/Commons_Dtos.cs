using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aruba.Private.DTO.Billing.CallBacks.CBA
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

    public class CBA_Result_Data // : IEquatable<CBA_Result_Data>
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


        //#region IEquatable<ResponseResult> Members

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

}