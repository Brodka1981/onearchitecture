using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Common;
using UnitTest.Common.EF.ArubaCommSys;
using UnitTest.Common.EF.ArubaNotification;

namespace UnitTestWorkflow
{
    public class UnitTest_WFUtils
    {
        private static UnitTest_WFUtils _unitTest_WFUtils;
        public static UnitTest_WFUtils Instance { get { if (_unitTest_WFUtils == null) _unitTest_WFUtils = new UnitTest_WFUtils(); return _unitTest_WFUtils; } }
        private UnitTest_WFUtils() { }

        ArubaCommSys_DbContext ArubaCommSys_DbContext = new ArubaCommSys_DbContext();
        ArubaNotification_DbContext ArubaNotification_DbContext = new ArubaNotification_DbContext();

        public int Get_BrandID_NotExists()
        {
            while (true)
            {
                var brandID = Utils.RandomNumber();

                if (!this.ArubaCommSys_DbContext.COMM_Brands.Any(n => n.BrandId == brandID))
                {
                    return brandID;
                }
            }
        }

        public int Get_BrandStatusID_NotExists()
        {
            while (true)
            {
                var statusId = Utils.RandomNumber();

                if (!this.ArubaCommSys_DbContext.COMM_BrandStatus.Any(n => n.StatusId == statusId))
                {
                    return statusId;
                }
            }
        }

        //public int Get_CustomerId_NotExists()
        //{
        //    while (true)
        //    {
        //        var customerId = Utils.RandomNumber();

        //        if (!this.ArubaCommSys_DbContext.CUST_Customers.Any(n => n.CustomerId == customerId))
        //        {
        //            return customerId;
        //        }
        //    }
        //}

        public int Get_CurrencyID_NotExists()
        {
            while (true)
            {
                var currencyId = Utils.RandomNumber();

                if (!this.ArubaCommSys_DbContext.COMM_Currencies.Any(n => n.CurrencyID == currencyId))
                {
                    return currencyId;
                }
            }
        }

        public int Get_CommSys_PaymentFile_NotExists()
        {
            while (true)
            {
                var PaymentFileID = Utils.RandomNumber();

                if (!this.ArubaCommSys_DbContext.COMM_PaymentFile.Any(n => n.PaymentFileID == PaymentFileID))
                {
                    return PaymentFileID;
                }
            }
        }

        #region "Notification"

        public int Get_Notf_NotificationID_NotExists()
        {
            while (true)
            {
                var notificationID = Utils.RandomNumber();

                if (!this.ArubaNotification_DbContext.Notification.Any(n => n.NotificationID == notificationID))
                {
                    return notificationID;
                }
            }
        }

        public int Get_Notf_ParameterTypeID_NotExists()
        {
            while (true)
            {
                var parameterTypeID = Utils.RandomNumber();

                if (!this.ArubaNotification_DbContext.ParameterTypes.Any(pt => pt.ParameterTypeID == parameterTypeID))
                {
                    return parameterTypeID;
                }
            }
        }

        public int Get_Notf_NotificationTypesID_NotExists()
        {
            while (true)
            {
                var notificationTypesID = Utils.RandomNumber();

                if (!this.ArubaNotification_DbContext.NotificationTypes.Any(n => n.NotificationTypeID == notificationTypesID))
                {
                    return notificationTypesID;
                }
            }
        }

        public int Get_Notf_LanguageID_NotExists()
        {
            while (true)
            {
                var languageID = Utils.RandomNumber();

                if (!this.ArubaNotification_DbContext.Languages.Any(n => n.LanguageID == languageID))
                {
                    return languageID;
                }
            }
        }

        #endregion


        

    }
}
