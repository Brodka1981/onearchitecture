using Aruba.Interfaces.Infrastructure.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestInterface
{
    [TestClass]
    public class UnitTest_SERVICEEXPIRY_ReadModelInterface : UnitTest_Interface_Base
    {
        private readonly SERVICEEXPIRY_ReadModelInterface _ServiceExpiryReadModelInterface;

        public UnitTest_SERVICEEXPIRY_ReadModelInterface()
        {
            _ServiceExpiryReadModelInterface = new SERVICEEXPIRY_ReadModelInterface(GetUserContext("ARUBA", "admin-cart@aruba.it"));
        }

        [TestMethod]
        public void Test_GetNotificationsSent_OK()
        {
            var getNotificatioSentList = _ServiceExpiryReadModelInterface.GetNotificationsSent(pageNum: 1, pageSize: 20, sortMode: "DESC", sortBy: "SentDate", serviceTypeName: "ser");
            Assert.IsNotNull(getNotificatioSentList);
        }
    }
}
