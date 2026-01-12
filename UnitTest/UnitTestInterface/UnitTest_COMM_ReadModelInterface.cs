using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestInterface
{
    [TestClass]
    public class UnitTest_COMM_ReadModelInterface : UnitTest_Interface_Base
    {
        [TestMethod]
        public void Test_GetMOSSVatRateDefault_OK()
        {
            COMM_ReadModelInterface commReadModelI = new COMM_ReadModelInterface(GetUserContext("ARUBA", "admin-cart@aruba.it"));
            var vatDefault = commReadModelI.GetMOSSVatRateDefault();

            Assert.IsNotNull(vatDefault, "VAT default NULL");
            Assert.IsFalse(string.IsNullOrWhiteSpace(vatDefault.VatRateCode), "VAT Code empty");
            Assert.IsTrue(vatDefault.VatRateCode == "22");
            Assert.IsTrue((vatDefault.Rate > 0), "VAT Rate minor or equal to 0");
            Assert.IsFalse(string.IsNullOrWhiteSpace(vatDefault.Token.ToString()));
        }

        [TestMethod]
        public void TEST_GetMyDatacenterModuleOwnerInfo()
        {
            var readModel = new TECHNO_SERV_ReadModelInterface(GetUserContext("ARUBA", "admin-cart@aruba.it"));
            var modelInterface = new TECHNO_SERV_ModelInterface(GetUserContext("ARUBA", "admin-cart@aruba.it"));
            var custReadModelInterface = new CUST_ReadModelInterface(GetUserContext("ARUBA", "admin-cart@aruba.it"));

            var res1 = readModel.GetMyDatacenterModuleOwnerInfo(Aruba.Business.DTO.Enums.MyDatacenterAutoRenewModuleType.DedicatedServer, 51590);

            var res2 = readModel.GetAutoRenewModulesFromMultiOrder("MO11723542");

            var res3 = readModel.GetAutoRenewModule(51590,1);
            List<DeviceType> deviceTypeIds = new List<DeviceType>
            {
                DeviceType.CreditCard,
                DeviceType.Ingenico,
                DeviceType.PayPal,
                DeviceType.Sdd
            };

            var res4 = readModel.GetMyDatacenterModulesToAutoRenew(7, deviceTypeIds);

            modelInterface.SetMyDatacenterModuleCustomName(Aruba.Business.DTO.Enums.MyDatacenterModuleType.Switch, 10, "TESTCUSTOMNAME");

            modelInterface.DeleteMyDatacenterProjectModule(1, 1, 59, 2); //10051691
            modelInterface.DeleteMyDatacenterProjectModule(10051691, 1, 59, 2);

            modelInterface.SetAutoRenewFrequencyDurationMyDatacenter(Aruba.Business.DTO.Enums.MyDatacenterModuleType.Switch, 59, 7);

            var resultIP = custReadModelInterface.GetIPAddress("1094947@aruba.it", 588);

        }
    }
    
}
