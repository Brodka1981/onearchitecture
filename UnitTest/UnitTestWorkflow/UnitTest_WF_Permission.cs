using Aruba.Business.Infrastructure.Model.DTO.Permission;
using Aruba.Workflow.Operator.Infrastructure.WFOperator;
using Aruba.Workflow.Operator.Infrastructure.WFPermission;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using UnitTestWorkflow;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WF_Permission : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void PostPermission()
        {
            var postPermissionInternal = new PostPermissionInternal { Description = "UnitTest", OperationIds = new List<int>() { 1, 2, 3 } };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(postPermissionInternal);

            // Instantiate workflow 
            var workflow = new WFPostPermission(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void PostRole()
        {
            var postRoleInternal = new PostRoleInternal { Description = "UnitTest", PermissionIds = new List<int>() { 1, 2, 3 } };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(postRoleInternal);

            // Instantiate workflow 
            var workflow = new WFPostRole(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void PutPermission()
        {
            var putPermissionInternal = new PutPermissionInternal { PermissionID = 1, Description = "UnitTest", OperationIds = new List<int>() { 1, 2, 3 } };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(putPermissionInternal);

            // Instantiate workflow 
            var workflow = new WFPutPermission(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void PutRole()
        {
            var putRoleInternal = new PutRoleInternal { RoleID = 1, Description = "UnitTest", PermissionIds = new List<int>() { 1, 2, 3 } };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(putRoleInternal);

            // Instantiate workflow 
            var workflow = new WFPutRole(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void PutOperationPermissions()
        {
            var putOperationPermissionsInternal = new PutOperationPermissionsInternal { OperationID = 1, PermissionIds = new List<int> { 1, 2, 3 } };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(putOperationPermissionsInternal);

            // Instantiate workflow 
            var workflow = new WFPutOperationPermissions(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
