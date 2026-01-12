using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.IO;
using System.Net;

namespace Aruba.Workflow.Office365.Management
{
    public class OPCreateOffice365Dns : OperationBase<CreateOffice365DnsRequest, bool, NullWorkflowOperationValidator<CreateOffice365DnsRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPCreateOffice365Dns(CreateOffice365DnsRequest parameter) : base(parameter) { }

        public override void Run()
        {
            string cgiUrl = string.Empty;
            try
            {
                var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var serviceDetail = delivery_ReadModelInterface.GetOffice365ServiceByServiceID(this.Parameter.ServiceID);
                var splittedInfo = serviceDetail.PrimaryDomainName.Split('.');

                var username = splittedInfo[0];
                var domain = splittedInfo[1] + "." + splittedInfo[2];


                cgiUrl = ConfigurationManager.AppSettings["UrlActivateDns"];
                cgiUrl = string.Format(cgiUrl, domain, username, "MS=mp111111");

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(cgiUrl);

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        string result = reader.ReadToEnd();
                        if (!result.ToLower().Contains("ok"))
                        {
                            throw new WorkflowOperationException(MessageCodesOffice365.ERR_CREATE_OFFICE365_DNS_CGI_FAILED.AddPar(cgiUrl, result));
                        }
                    }
                }

                this.Result = true;
            }
            catch (WebException ex)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_CREATE_OFFICE365_DNS_CGI_FAILED.AddPar(cgiUrl, ex.Message));
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_CREATE_OFFICE365_DNS_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {

        }
    }
}
