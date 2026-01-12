using Aruba.Business.DTO;
using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestInterface
{
    [TestClass]
    public class UnitTest_Interface_Base
    {
        static UnitTest_Interface_Base()
        {
        }

        public static string DefaultLoginWebSol = ConfigurationManager.AppSettings.Get("DefaultLoginWebSol");
        public static string DefaultLogin = ConfigurationManager.AppSettings.Get("DefaultLogin");
        public static string DefaultCompanyCodeWebSol = ConfigurationManager.AppSettings.Get("DefaultCompanyCodeWebSol");
        public static string DefaultCompanyCode = ConfigurationManager.AppSettings.Get("DefaultCompanyCode");

        public UserContext GetUserContext(string companyCode, string userName)
        {
            return ModelInterfaceBase.GetUserContext(companyCode, userName);
        }

        
    }
}
