using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using System;
using System.Diagnostics;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPGenerateCSR : OPSslCertificateBase<CSRGeneration, CSRGenerationResult, NullWorkflowOperationValidator<CSRGeneration>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPGenerateCSR(CSRGeneration parameter) : base(parameter) 
        {
        }

        public override void Run()
        {
            Stopwatch timer = null;
            try
            {             
                var sslRobot = new Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations.SSLRobot();
                timer = WorkflowTimerManager.CreateTimer("GenerateCSR", UserContext.UserContextUniqId, true);
                var generateCSR_Task = sslRobot.GenerateCSR_Async(this.Parameter.DomainName);   
                generateCSR_Task.Wait();
                this.Result = new CSRGenerationResult 
                {
                    CSR_ID = generateCSR_Task.Result.id,
                    Certificate_CSR = generateCSR_Task.Result.csr,
                    Certificate_CN = generateCSR_Task.Result.cn,                       
                };
            }
            catch (Exception e)
            { 
                this.SetServiceDeliveryStatus(this.Parameter.ServiceID, e);
                new ForceChangeStatusWrapper(ParentWorkflow, Parameter.ServiceID).SetErrorStatus();

                if (e is WorkflowOperationException)
                {
                    throw;
                }

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_CSR_GENERATE_FAILED)
                {
                    SystemException = e
                };
            }
            finally
            {
                if(timer != null)
                    timer.Stop();
            }
        }

        public override void Reverse()
        { }
    }
}
