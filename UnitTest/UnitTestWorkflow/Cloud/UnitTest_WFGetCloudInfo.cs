using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud.WFUtils;
using Aruba;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_WFGetCloudInfo : UnitTest_Workflow_Base
    {        
        [TestMethod]
        public void TestOK_Technorail_MachineExists()
        {
            try
            {
                var request = new DTO.GetCloudInfoRequest()
                {
                    VirtualMachineUniqueName = "DC1_AWI-23115_valebil0906_1008"
                };

                // Incapsulate parameter in MessageBrokerRequest
                var messageBrokerRequest = GetMessageBrokerRequest(request);

                // Instantiate workflow
                var workflow = new WFGetCloudInfo(messageBrokerRequest);

                // Run workflow
                workflow.Run();

                // Test result
                Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
            }
            catch(WorkflowOperationException woe)
            {
                Assert.Fail(woe.Message);
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }

        [TestMethod]
        public void TestKO_Technorail_MachineExists_CCServiceNull()
        {
            try
            {
                var request = new DTO.GetCloudInfoRequest()
                {
                    VirtualMachineUniqueName = "DC1_aru-1001_sdad_1"
                };

                // Incapsulate parameter in MessageBrokerRequest
                var messageBrokerRequest = GetMessageBrokerRequest(request);

                // Instantiate workflow
                var workflow = new WFGetCloudInfo(messageBrokerRequest);

                // Run workflow
                workflow.Run();

                // Test result
                Assert.IsFalse(workflow.IsSuccess, "Workflow must fail");
                Assert.IsTrue(workflow.Error.MessageCode.Code == MessageCodesCloud.ERR_CLOUD_GETCLOUDINFO_TECHNORAIL_CC_NULL.Code);
            }
            catch (WorkflowOperationException woe)
            {
                Assert.Fail(woe.Message);
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }

        [TestMethod]
        public void TestKO_Technorail_MachineNotExists()
        {
            try
            {
                var request = new DTO.GetCloudInfoRequest()
                {
                    VirtualMachineUniqueName = "ThatMachineNotExists"
                };

                // Incapsulate parameter in MessageBrokerRequest
                var messageBrokerRequest = GetMessageBrokerRequest(request);

                // Instantiate workflow
                var workflow = new WFGetCloudInfo(messageBrokerRequest);

                // Run workflow
                workflow.Run();

                // Test result
                Assert.IsFalse(workflow.IsSuccess, "Workflow must fail");
                Assert.IsTrue(workflow.Error.MessageCode.Code == MessageCodesCloud.ERR_CLOUD_GETCLOUDINFO_WSADMIN.Code);
            }
            catch (WorkflowOperationException woe)
            {
                Assert.Fail(woe.Message);
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }

        [TestMethod]
        public void TestOK_Technorail_Reseller()
        {
            try
            {
                var request = new DTO.GetCloudInfoRequest()
                {
                    VirtualMachineUniqueName = "DC1_DXCS-23113_aaaa_1004"
                };                

                // Incapsulate parameter in MessageBrokerRequest
                var messageBrokerRequest = GetMessageBrokerRequest(request);

                // Instantiate workflow
                var workflow = new WFGetCloudInfo(messageBrokerRequest);

                // Run workflow
                workflow.Run();

                // Test result
                Assert.IsTrue(workflow.IsSuccess, "Workflow fail");
            }
            catch (WorkflowOperationException woe)
            {
                Assert.Fail(woe.Message);
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }

        [TestMethod]
        public void TestOK_ExternalService()
        {
            try
            {
                var request = new DTO.GetCloudInfoRequest()
                {
                    VirtualMachineUniqueName = "DC1_DXCS-23113_aaaa_1004"
                };                

                // Incapsulate parameter in MessageBrokerRequest
                var messageBrokerRequest = GetMessageBrokerRequest(request);

                // Instantiate workflow
                var workflow = new WFGetCloudInfo(messageBrokerRequest);

                // Run workflow
                workflow.Run();

                // Test result
                Assert.IsTrue(workflow.IsSuccess, "Workflow fail");
            }
            catch (WorkflowOperationException woe)
            {
                Assert.Fail(woe.Message);
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }

        [TestMethod]
        public void TestKO_ExternalService()
        {
            try
            {
                var request = new DTO.GetCloudInfoRequest()
                {
                    VirtualMachineUniqueName = "DC1_DXCS-23113_aaaa_1004"
                };                

                // Incapsulate parameter in MessageBrokerRequest
                var messageBrokerRequest = GetMessageBrokerRequest(request);

                // Instantiate workflow
                var workflow = new WFGetCloudInfo(messageBrokerRequest);

                // Run workflow
                workflow.Run();

                // Test result
                Assert.IsTrue(workflow.IsSuccess, "Workflow fail");
            }
            catch (WorkflowOperationException woe)
            {
                Assert.Fail(woe.Message);
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }

        [TestMethod]
        public void TestOK_ByUserID_Reseller()
        {
            try
            {
                var request = new DTO.GetCloudInfoRequest()
                {
                    UserID = 22113
                };

                // Incapsulate parameter in MessageBrokerRequest
                var messageBrokerRequest = GetMessageBrokerRequest(request);

                // Instantiate workflow
                var workflow = new WFGetCloudInfo(messageBrokerRequest);

                // Run workflow
                workflow.Run();

                // Test result
                Assert.IsTrue(workflow.IsSuccess, "Workflow fail");
                Assert.IsTrue(workflow.Result.isReseller, "Expected reseller");
            }
            catch (WorkflowOperationException woe)
            {
                Assert.Fail(woe.Message);
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }

        [TestMethod]
        public void TestOK_ByUserID()
        {
            try
            {
                var request = new DTO.GetCloudInfoRequest()
                {
                    UserID = 22115
                };

                // Incapsulate parameter in MessageBrokerRequest
                var messageBrokerRequest = GetMessageBrokerRequest(request);

                // Instantiate workflow
                var workflow = new WFGetCloudInfo(messageBrokerRequest);

                // Run workflow
                workflow.Run();

                // Test result
                Assert.IsTrue(workflow.IsSuccess, "Workflow fail");
                Assert.IsFalse(workflow.Result.isReseller, "Not expected reseller");
            }
            catch (WorkflowOperationException woe)
            {
                Assert.Fail(woe.Message);
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }

        [TestMethod]
        public void TestKO_ByUserID()
        {
            try
            {
                var request = new DTO.GetCloudInfoRequest()
                {
                    UserID = 9999999
                };

                // Incapsulate parameter in MessageBrokerRequest
                var messageBrokerRequest = GetMessageBrokerRequest(request);

                // Instantiate workflow
                var workflow = new WFGetCloudInfo(messageBrokerRequest);

                // Run workflow
                workflow.Run();

                // Test result
                Assert.IsFalse(workflow.IsSuccess, "Workflow must fail");
                Assert.IsTrue(workflow.Error.MessageCode.Code == MessageCodesCloud.ERR_CLOUD_GETCLOUDINFO_WSADMIN.Code);
            }
            catch (WorkflowOperationException woe)
            {
                Assert.Fail(woe.Message);
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }


        [TestMethod]
        public void TestOK_ByUsername_Reseller()
        {
            try
            {
                var request = new DTO.GetCloudInfoRequest()
                {
                    Username = "DXCS-23113"
                };

                // Incapsulate parameter in MessageBrokerRequest
                var messageBrokerRequest = GetMessageBrokerRequest(request);

                // Instantiate workflow
                var workflow = new WFGetCloudInfo(messageBrokerRequest);

                // Run workflow
                workflow.Run();

                // Test result
                Assert.IsTrue(workflow.IsSuccess, "Workflow fail");
                Assert.IsTrue(workflow.Result.isReseller, "Expected reseller");
            }
            catch (WorkflowOperationException woe)
            {
                Assert.Fail(woe.Message);
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }

        [TestMethod]
        public void TestOK_ByUsername()
        {
            try
            {
                var request = new DTO.GetCloudInfoRequest()
                {
                    Username = "AWI-23115"
                };

                // Incapsulate parameter in MessageBrokerRequest
                var messageBrokerRequest = GetMessageBrokerRequest(request);

                // Instantiate workflow
                var workflow = new WFGetCloudInfo(messageBrokerRequest);

                // Run workflow
                workflow.Run();

                // Test result
                Assert.IsTrue(workflow.IsSuccess, "Workflow fail");
                Assert.IsFalse(workflow.Result.isReseller, "Not expected reseller");
            }
            catch (WorkflowOperationException woe)
            {
                Assert.Fail(woe.Message);
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }        
    }
}
