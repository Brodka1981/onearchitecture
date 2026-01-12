using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow;
using Aruba.MessageBrokerSystem.DAL;
using System;
using System.Reflection;

namespace LocalDebugWorkflowProducer
{
    public class SimpleProducer : IProviderProducer
    {
        public MessageBrokerResponse EnqueueMessage(MessageBrokerRequest message)
        {
            var workflowInfo = ArubaMessageBrokerDal.GetMapperWebApiWorkflow(message);

            var workflowAssemblyName = message.WorkflowClassAssembly;
            if (String.IsNullOrWhiteSpace(workflowAssemblyName))
            {
                workflowAssemblyName = workflowInfo.WorkflowClassAssembly;
            }

            var workflowTypeName = message.WorkflowClassName;
            if (String.IsNullOrWhiteSpace(workflowTypeName))
            {
                workflowTypeName = workflowInfo.WorkflowClassName;
            }

            var workflowAssembly = Assembly.Load(workflowAssemblyName);
            var workflowType = workflowAssembly.GetType(workflowTypeName);
            var workflow = (IWorkflowBase)Activator.CreateInstance(workflowType, message);

            try
            {
                workflow.Run();
            }
            catch (WorkflowOperationException wex)
            {
                return new MessageBrokerResponse(wex);
            }

            return new MessageBrokerResponse
            {
                Success = true,
                ResultValue = workflow.GetResultJson()
            };
        }
    }
}