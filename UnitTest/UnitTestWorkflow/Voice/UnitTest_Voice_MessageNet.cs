using Aruba.Business.DTO;
using Aruba.Business.DTO.CONNECTIVITY.MessageNet;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Connectivity.MessageNet;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Text;

namespace UnitTestWorkflow.Voice
{
    [TestClass]
    public class UnitTest_Voice_MessageNet : UnitTest_Workflow_Base
    {
        private readonly IMessageNetServiceProvider messageNetServiceProvider;

        public UnitTest_Voice_MessageNet()
        {
            messageNetServiceProvider = MessageNetServiceProviderFactory.GetProviderReal();
        }

        [TestMethod]
        public void CreateUser_OK()
        {
            // Arrange
            var request = new MNCreateUserRequest
            {
                FirstName = "Mario",
                LastName = "Rossi",
                Email = "mario.rossi@aruba.it",
                Private = 1,
                CF = "RSSMRA80A01H501U",
                VatNumber = "",
                Address = "Via Garibaldi 45",
                City = "Roma",
                Province = "RM",
                Company = "",
                ZipCode = "00050",
                Gender = "M",
                Nationality = "Italy",
            };

            // Act
            messageNetServiceProvider.CreateUser(request);
        }

        [TestMethod]
        public void UploadIdentityDocument_OK()
        {
            // Arrange
            var buffer = new byte[512];
            new Random().NextBytes(buffer);
            
            var request = new MNUploadDocumentRequest
            {
                UserId = "7E6A12165056327",
                Type = "ID",
                DocumentIssueDate = DateTime.Now.AddDays(-1),
                DocumentExpiringDate = DateTime.Now.AddDays(1),
                DocumentNumber = "ABC123",
                DocumentAttachments = new List<FormAttachment> { new FormAttachment("pippo.png", buffer) },
                Metadata = "{}"
            };

            // Act
            messageNetServiceProvider.UploadDocument(request);
        }


    }
}
