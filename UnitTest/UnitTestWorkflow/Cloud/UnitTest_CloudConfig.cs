using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Workflow.Cloud.Common;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_CloudConfig
    {
        [TestMethod]
        public void GetNotificationUserCredentials()
        {
            var credentials = CloudConfig.NotificationUser;
            Assert.IsNotNull(credentials);
            Assert.IsFalse(string.IsNullOrWhiteSpace(credentials.Username));
            Assert.IsFalse(string.IsNullOrWhiteSpace(credentials.Password));
        }
    }
}
