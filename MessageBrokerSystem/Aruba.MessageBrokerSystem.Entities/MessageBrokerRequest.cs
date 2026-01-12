using Aruba.Interfaces.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.Entities
{
    public class MessageBrokerRequest
    {
        /// <summary>
        /// If call wait for result (sync) or not (async)
        /// </summary>
        public bool IsAsync { get; set; }

        /// <summary>
        /// (ONLY FOR MESSAGEBROKERSYSYTEM CONSOLE, IGNORE) Message id
        /// </summary>
        public int? MessageId { get; set; }
        public int? ParentMessageId { get; set; }

        /// <summary>
        /// (ONLY FOR MESSAGEBROKERSYSYTEM CONSOLE, IGNORE) Assembly name, es.: Aruba.Workflow.ArubaWF
        /// </summary>
        public string WorkflowClassAssembly { get; set; }

        /// <summary>
        /// (ONLY FOR MESSAGEBROKERSYSYTEM CONSOLE, IGNORE) Fully qualified class name, es.: Aruba.Workflow.ArubaWF.WFDummy.WFCreateDummy
        /// </summary>
        public string WorkflowClassName { get; set; }

        /// <summary>
        /// (ONLY FOR MESSAGEBROKERSYSYTEM CONSOLE, IGNORE) Name of queue configuration
        /// </summary>
        public string QueueConfigName { get; set; }

        /// <summary>
        /// Dynamic parameters pass to workflow (call AddWorkflowParameter to add)
        /// </summary>
        public List<WorkflowDynamicParameter> WorkflowParameters { get; set; }

        public int? ReferenceId { get; set; }
        public string ReferenceValue { get; set; }
        public string ClientIP { get; set; }
        public string AppName { get; set; }
        public string SessionID { get; set; }
        public string RequestID { get; set; }
        public string Controller { get; set; }
        public string Action { get; set; }
        public string Version { get; set; }

        public UserContext UserContext { get; set; }
        public string Login { 
            get
            {
                if (UserContext != null)
                    return UserContext.UserName;
                return null;
            }
        }
        public int? CompanyID
        {
            get
            {
                if (UserContext != null)
                    return UserContext.CompanyID;
                return null;
            }
        }

        /// <summary>
        /// Attention do not use IsVolatile leave null 
        /// If Message Is Volatile then does not saved to db but all content in rabbit
        /// </summary>
        public bool? IsVolatile { get; set; }

        public MessageBrokerRequest()
        {
            WorkflowParameters = new List<WorkflowDynamicParameter>();
        }

        public static MessageBrokerRequest NewMessageBrokerRequest<T>(T par)
        {
            var messageBrokerRequest = new MessageBrokerRequest();
            messageBrokerRequest.AddWorkflowParameter(par);
            return messageBrokerRequest;
        }

        public void AddWorkflowParameter<T>(string name, T value)
        { 
            WorkflowParameters.Add(new WorkflowDynamicParameter(name, typeof(T), value));
        }

        public void AddWorkflowParameter<T>(T value)
        {
            AddWorkflowParameter(typeof(T).Name, value);
        }

        public T GetWorkflowParameterValue<T>(string name)
        {
            var parameter = WorkflowParameters.Where(x => x.Name == name || (x.Value != null && x.Value.GetType().Name == name)).FirstOrDefault();
            if (parameter != null)
            {
                try
                {
                    var ret = (T)parameter.Value;
                    return ret;
                }
                catch
                {
                    return default(T);
                }
            }
            return default(T);
        }

        public T GetWorkflowParameterValue<T>()
        {
            return GetWorkflowParameterValue<T>(typeof(T).Name);
        }

        public string GetJson()
        {
            return JsonSerializer.ObjectToString(this);
        }

        public string GetWorkflowParametersJson()
        {
            return JsonSerializer.ObjectToString(WorkflowParameters);
        }

        public string GetWorkflowParametersDescription()
        {
            string ret = "";
            foreach (var workflowParameter in WorkflowParameters)
            {
                if (ret.Length > 0)
                    ret += ", ";
                ret += string.Format("{0} = {1}", workflowParameter.Name, workflowParameter.Value.ToStringEx());
            }
            return ret;
        }

    }

}
