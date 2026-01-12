using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using System;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPVerifySslCertificateCARequest : OPSslCertificateBase<SslCertificateCARequestVerification, SslCertificateCARequestVerificationResult, NullWorkflowOperationValidator<SslCertificateCARequestVerification>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        private readonly CA_ServiceWrapper ca_ServiceWrapper;

        public OPVerifySslCertificateCARequest(SslCertificateCARequestVerification parameter) : base(parameter)
        {
            this.ca_ServiceWrapper = new CA_ServiceWrapper();
        }

        public override void Run()
        {
            Task<SslCertificateCARequestVerificationResult> verifySslCertificateCARequest_Task = null;
            var timer = WorkflowTimerManager.CreateTimer("VerifySslCertificateCARequest", UserContext.UserContextUniqId, true);
            try
            {
                // TIME CHECK 
                verifySslCertificateCARequest_Task = this.VerifySslCertificateCARequest_Async();
                verifySslCertificateCARequest_Task.Wait();
                this.Result = verifySslCertificateCARequest_Task.Result;
            }
            catch (Exception e)
            {
                this.SetServiceDeliveryStatus(this.Parameter.ServiceID, e);
                new ForceChangeStatusWrapper(ParentWorkflow, Parameter.ServiceID).SetErrorStatus();
                var taskResult = "";
                // From time to time can generate an error
                try { taskResult = verifySslCertificateCARequest_Task.Result.XmlSerializeObject() ?? ""; } catch { }

                if (e is WorkflowOperationException)
                    throw new WorkflowOperationException((e as WorkflowOperationException).MessageCode)
                    {
                        SystemException = new Exception($"Error during OPVerifySslCertificateCARequest  Run() " +
                        $"Error message - {e.Message} {e.InnerException?.Message ?? ""} Task Result {taskResult}", e)
                    };

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_CA_VERIFY_REQUEST_FAILED)
                {
                    SystemException = new Exception($"Error during OPVerifySslCertificateCARequest  Run() " +
                    $"Error message - {e.Message} {e.InnerException?.Message ?? ""} Task Result {taskResult}", e)
                };
            }
            finally
            {
                if(timer != null)
                    timer.Stop();
            }
        }

        public override void Reverse()
        {
            // nothing
        }

        private async Task<SslCertificateCARequestVerificationResult> VerifySslCertificateCARequest_Async()
        {
            X509Certificate2 x509Certificate2 = null;
            try
            { x509Certificate2 = this.ca_ServiceWrapper.Get_ClientCertificate_From_Store(); }
            catch(Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_CA_VERIFY_REQUEST_FAILED)
                {
                    SystemException = new Exception($"Error During VerifySslCertificateCARequest_Async ---> " +
                    $"Get_ClientCertificate_From_Store() Error Message - {ex.Message} InnerError:{ex.InnerException?.Message}", ex)
                };
            }
#if !DEBUG
            // delay for the first retrieve
            System.Threading.Thread.Sleep(10000);
#endif
            var maxAttempts = 2;
            if(!string.IsNullOrEmpty(ConfigurationManager.AppSettings["SslCertificate_CA_Request_Tries_DEVTEST"]))
            {
                if (!int.TryParse(ConfigurationManager.AppSettings["SslCertificate_CA_Request_Tries_DEVTEST"], out maxAttempts))
                    maxAttempts = 2;
            }
            var retryAttempt = 0;
            var retrieve_Response = default(CA_ServiceWrapper.Webra_Retrieve_Response);
            while (true)
            {
                try
                {
                    retrieve_Response = await this.ca_ServiceWrapper.Retrieve_Async(this.Parameter.CA_Certificate_Request_ID, x509Certificate2);
                }
                catch(Exception ex) 
                {
                    throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_CA_VERIFY_REQUEST_FAILED)
                    {
                        SystemException = new Exception($"Error During VerifySslCertificateCARequest_Async ---> " +
                        $"Retrieve_Async() CA_Certificate_Request_ID:{this.Parameter.CA_Certificate_Request_ID}" +
                        $"Error Message - {ex.Message} InnerError:{ex.InnerException?.Message}", ex)
                    };
                }

                if (retrieve_Response.certstatus == Aruba.Business.DTO.Enums.SslCertificateCAStatus.ISS.ToString() ||
                    retrieve_Response.certstatus == Aruba.Business.DTO.Enums.SslCertificateCAStatus.PUB.ToString())
                {
                    var certInfo_Response = await this.ca_ServiceWrapper.CertInfo_Async(retrieve_Response.certificateid, x509Certificate2);

                    return new SslCertificateCARequestVerificationResult
                    {
                        Certificate_PEM = retrieve_Response.certificate,
                        Certificate_ID = retrieve_Response.certificateid,
                        Certificate_SerialNumber = certInfo_Response.serialnumber,
                        Certificate_Policy = certInfo_Response.policy,
                        Certificate_ExpiresOnUtc = DateTime.ParseExact(certInfo_Response.notafter, 
                            "yyyyMMddHHmmss", CultureInfo.InvariantCulture).ToUniversalTime(),
                    };
                }
                else if (retrieve_Response.certstatus == Aruba.Business.DTO.Enums.SslCertificateCAStatus.ERR.ToString())
                {
                    break;
                }
                else
                {
#if DEBUG
                    if (retryAttempt > 100) break;
                    System.Threading.Thread.Sleep(3000);
#else
                    if (retryAttempt > maxAttempts) break;
                    System.Threading.Thread.Sleep(30000); //polling time suggested by Actalis
#endif
                }
                retryAttempt++;
            }
            throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_CA_VERIFY_REQUEST_FAILED
                .AddPar(string.Format(" ({0} - {1}: {2} {3})", retrieve_Response.status, retrieve_Response.certstatus ,
                    retrieve_Response.msg, this.ca_ServiceWrapper.LastRetrieveResponse)));
        }
    }
}
