using System;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFSales;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using UnitTest.Common;
using Aruba.Workflow.ArubaWF.WFPayment;
using Aruba;
using Aruba.Business.DTO;
using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPostCreateMandateSdd : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void TestWFPostCreateMandateSdd_OK()
        {
            var createMandateRequest = new CreateMandateSddRequest();

            createMandateRequest.SkipNotification = true;
            createMandateRequest.Debtor = new CreateMandateSddRequest.CreateMandateDebtor();
            createMandateRequest.Debtor.City = "E808";
            createMandateRequest.Debtor.CountryCode = "IT";
            createMandateRequest.Debtor.FiscalCode = "tSTPWL61L04F205q";
            createMandateRequest.Debtor.Iban = "IT28I0307502200cc8500744733";
            createMandateRequest.Debtor.Name = "Dazassa Dasuvvo";
            createMandateRequest.Debtor.PostalCode = "00100";
            createMandateRequest.Debtor.Province = "Roma";
            createMandateRequest.Debtor.Type = DebtorType.NaturalPerson;

            //// Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(createMandateRequest, "Aruba", "10768536@aruba.it");

            //// Instantiate workflow
            var workflow = new WFPostCreateMandateSdd(messageBrokerRequest);

            //// Run workflow
            workflow.Run();

            //// Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void TestWFPostCreateMandateSddTrusted_OK()
        {
            var createMandateRequest = new CreateMandateSddRequest();

            createMandateRequest.SkipNotification = true;
            createMandateRequest.AccountHoldersCheckIban = Enum.GetName(typeof(SddPaymentAccountHoldersCheckIbanType), SddPaymentAccountHoldersCheckIbanType.TRUSTED);
            createMandateRequest.Debtor = new CreateMandateSddRequest.CreateMandateDebtor();
            createMandateRequest.Debtor.City = "E808";
            createMandateRequest.Debtor.CountryCode = "IT";
            createMandateRequest.Debtor.FiscalCode = "tSTPWL61L04F205q";
            createMandateRequest.Debtor.Iban = "AL35202111090000000001234567";
            createMandateRequest.Debtor.Name = "Dazassa Dasuvvo";
            createMandateRequest.Debtor.PostalCode = "00100";
            createMandateRequest.Debtor.Province = "Roma";
            createMandateRequest.Debtor.Type = DebtorType.NaturalPerson;

            //// Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(createMandateRequest, "Aruba", "10774085@aruba.it");

            //// Instantiate workflow
            var workflow = new WFPostCreateMandateSdd(messageBrokerRequest);

            //// Run workflow
            workflow.Run();

            //// Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void TestWFPostCreateMandateSddVerified_OK()
        {
            var createMandateRequest = new CreateMandateSddRequest();

            createMandateRequest.SkipNotification = true;
            createMandateRequest.AccountHoldersCheckIban = Enum.GetName(typeof(SddPaymentAccountHoldersCheckIbanType), SddPaymentAccountHoldersCheckIbanType.TRUSTED);
            createMandateRequest.Debtor = new CreateMandateSddRequest.CreateMandateDebtor();
            createMandateRequest.Debtor.City = "E808";
            createMandateRequest.Debtor.CountryCode = "IT";
            createMandateRequest.Debtor.FiscalCode = "tSTPWL61L04F205q";
            createMandateRequest.Debtor.Iban = "IT83C0123411111614779715539";
            createMandateRequest.Debtor.Name = "Dazassa Dasuvvo";
            createMandateRequest.Debtor.PostalCode = "00100";
            createMandateRequest.Debtor.Province = "Roma";
            createMandateRequest.Debtor.Type = DebtorType.NaturalPerson;

            //// Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(createMandateRequest, "Aruba", "10774085@aruba.it");

            //// Instantiate workflow
            var workflow = new WFPostCreateMandateSdd(messageBrokerRequest);

            //// Run workflow
            workflow.Run();

            //// Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
        
        [TestMethod]
        public void TestWFPostCreateMandateSdd_KO()
        {
            var createMandateRequest = new CreateMandateSddRequest();

            createMandateRequest.Debtor = new CreateMandateSddRequest.CreateMandateDebtor();
            createMandateRequest.Debtor.City = "H501";
            createMandateRequest.Debtor.CountryCode = "IT";
            createMandateRequest.Debtor.FiscalCode = "MSCKVN93D08H501O";
            createMandateRequest.Debtor.Iban = "IT60X0542811101000003456";
            createMandateRequest.Debtor.Name = "Kevin Moschella";
            createMandateRequest.Debtor.Province = "Roma";
            createMandateRequest.Debtor.Type = DebtorType.NaturalPerson;

            //// Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(createMandateRequest, "Aruba", "10768536@aruba.it");

            //// Instantiate workflow
            var workflow = new WFPostCreateMandateSdd(messageBrokerRequest);

            //// Run workflow
            workflow.Run();

            //// Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void TestWFPostCreateMandateSddTrusted_KO()
        {
            var createMandateRequest = new CreateMandateSddRequest();

            createMandateRequest.SkipNotification = true;
            createMandateRequest.AccountHoldersCheckIban = Enum.GetName(typeof(SddPaymentAccountHoldersCheckIbanType), SddPaymentAccountHoldersCheckIbanType.TRUSTED);
            createMandateRequest.Debtor = new CreateMandateSddRequest.CreateMandateDebtor();
            createMandateRequest.Debtor.City = "E808";
            createMandateRequest.Debtor.CountryCode = "IT";
            createMandateRequest.Debtor.FiscalCode = "GVVMBO92M04D662V";
            createMandateRequest.Debtor.Iban = "IT87Y0123400000215991286387";
            createMandateRequest.Debtor.Name = "Guvve Mobe";
            createMandateRequest.Debtor.PostalCode = "00100";
            createMandateRequest.Debtor.Province = "Roma";
            createMandateRequest.Debtor.Type = DebtorType.NaturalPerson;

            //// Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(createMandateRequest, "Aruba", "10774085@aruba.it");

            //// Instantiate workflow
            var workflow = new WFPostCreateMandateSdd(messageBrokerRequest);

            //// Run workflow
            workflow.Run();

            //// Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}