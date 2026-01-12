using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Common;
using UnitTest.Common.EF.ArubaCommSys;
using UnitTest.Common.EF.ArubaNotification;


namespace UnitTestInterface
{
    public class UnitTest_InterfaceUtils
    {
        private static UnitTest_InterfaceUtils _unitTest_WFUtils;
        public static UnitTest_InterfaceUtils Instance { get { if (_unitTest_WFUtils == null) _unitTest_WFUtils = new UnitTest_InterfaceUtils(); return _unitTest_WFUtils; } }
        private UnitTest_InterfaceUtils() { }

        ArubaCommSys_DbContext ArubaCommSys_DbContext = new ArubaCommSys_DbContext();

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
    }
}
