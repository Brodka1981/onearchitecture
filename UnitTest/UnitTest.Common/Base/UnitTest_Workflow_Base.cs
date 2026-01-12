using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Configuration;
using System.Linq;
using System.Net;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_Workflow_Base
    {
        static UnitTest_Workflow_Base()
        {
            ServicePointManager.ServerCertificateValidationCallback = (sender2, cert, chain, errors) =>
            {
                return true;
            };
        }

        public static string DefaultLoginWebSol = ConfigurationManager.AppSettings.Get("DefaultLoginWebSol");
        public static string DefaultLogin = ConfigurationManager.AppSettings.Get("DefaultLogin");
        public static string DefaultCompanyCodeWebSol = ConfigurationManager.AppSettings.Get("DefaultCompanyCodeWebSol");
        public static string DefaultCompanyCode = ConfigurationManager.AppSettings.Get("DefaultCompanyCode");

        public UserContext GetUserContext(string companyCode, string userName)
        {
            return ModelInterfaceBase.GetUserContext(companyCode, userName);
        }

        public MessageBrokerRequest GetMessageBrokerRequestv2<T>(T par)
        {
            var messageBrokerRequest = new MessageBrokerRequest();
            messageBrokerRequest.UserContext = new UserContext() {
                CompanyCerberoCompanyId = 1,
                CompanyCompatibilityLevel = enCompatibilityLevel.OldArch,
                CompanyCompatibilityLevelId = 2,
                CompanyID = 1,
                CompanyCode = "ARUBA",
                CompanyStatusID = 1,
                CompanyType = SubjectType.Company, // 2
                CompanyTypeID = 2,
                IDAnagraficaTechnorail  = null,
                IDLoginTechnorail = null,
                ParentCompanyBrandCode = "PLATFORM",
                ParentCompanyBrandID = 0,
                Provider = null,
                ProviderLogin = null,
                SubjectCode = "ARUBA",
                SubjectID = 1,
                SubjectStatusID = 1,
                SubjectType = SubjectType.Company,
                SubjectTypeID = 2,
                UseCache = false,
                UserID = 6,
                UserName = "admin-intranet@aruba.it",
                UserStatus = 1,
            };
            messageBrokerRequest.AddWorkflowParameter(par);

            messageBrokerRequest.ClientIP = "::1"; // 127.0.0.1";
            messageBrokerRequest.AppName = "Intranet-HostingSSL"; //"Unit Test";
            messageBrokerRequest.RequestID = Guid.NewGuid().ToString();
            messageBrokerRequest.SessionID = Guid.NewGuid().ToString();
            messageBrokerRequest.Version = "0.1.23";

            return messageBrokerRequest;
        }

        public MessageBrokerRequest GetMessageBrokerRequest<T>(T par, string companyCode = null, string userName = null)
        {
            if (string.IsNullOrEmpty(companyCode))
                companyCode = DefaultCompanyCode;
            if (string.IsNullOrEmpty(userName))
                userName = DefaultLogin;

            var messageBrokerRequest = new MessageBrokerRequest();
            messageBrokerRequest.UserContext = GetUserContext(companyCode, userName);
            messageBrokerRequest.AddWorkflowParameter(par);

            messageBrokerRequest.ClientIP = "127.0.0.1";
            messageBrokerRequest.AppName = "Unit Test";
            messageBrokerRequest.RequestID = Guid.NewGuid().ToString();
            messageBrokerRequest.SessionID = Guid.NewGuid().ToString();
            messageBrokerRequest.Version = "0.1.23";

            return messageBrokerRequest;
        }

        protected MessageBrokerResponse MockOnExecuteWorkflow(MessageBrokerRequest request)
        {
            var wf = Aruba.MessageBrokerSystem.RuntimeAssemblyResolver.GetWorkflowObject(request);
            wf.OnExecuteWorkflow = MockOnExecuteWorkflow;
            wf.Run();            

            return new MessageBrokerResponse()
            {
                IsAsync = wf.IsAsync,
                MessageId = (wf.Message ?? new MessageBrokerRequest()).MessageId,
                Error = wf.Error,
                Success = wf.IsSuccess,
                ResultValue = wf.GetResultJson()
            };
        }

        protected string RandomString(int length)
        {
            const string chars = "abcdefghijklmnopqrstuvwxyz0123456789";
                        
            var random = new Random();
            var charArray = Enumerable.Repeat(chars, length).Select(s => s[random.Next(s.Length)]).ToArray();
            var result = new string(charArray);

            return result;
        }
    }
}
