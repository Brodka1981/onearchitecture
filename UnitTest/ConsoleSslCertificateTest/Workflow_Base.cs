using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;

using Aruba;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Interfaces.Common;
//using Aruba.Interfaces.ReadModel;
//using Aruba.Managment.DAL.ReadDAL;
//using Aruba.ServiceReferences;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;

//using HostingWindows_DomainSNI = Aruba.ServiceReferences.HostingWindows_DomainSNI_ServiceReference;

using Aruba.MessageBrokerSystem.Entities;
using Aruba.MessageBrokerSystem;

namespace ConsoleSslCertificateTest
{
    public class UnitTest_Workflow_Base
    {
        public MessageBrokerRequest GetMessageBrokerRequestv2<T>(T par)
        {
            var messageBrokerRequest = new MessageBrokerRequest();
            messageBrokerRequest.UserContext = new UserContext()
            {
                CompanyCerberoCompanyId = 1,
                CompanyCompatibilityLevel = enCompatibilityLevel.OldArch,
                CompanyCompatibilityLevelId = 2,
                CompanyID = 1,
                CompanyCode = "ARUBA",
                CompanyStatusID = 1,
                CompanyType = SubjectType.Company, // 2
                CompanyTypeID = 2,
                IDAnagraficaTechnorail = null,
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

    }
}
