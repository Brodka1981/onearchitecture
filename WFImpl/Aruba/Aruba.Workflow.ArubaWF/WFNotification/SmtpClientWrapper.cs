using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.WFNotification
{
    public class SmtpClientWrapper : ISmtpClientWrapper
    {
        public void Send(MailMessage mailMessage, string host, int? port, System.Net.ICredentialsByHost credentialsByHost)
        {
            using (var smtpClient = new SmtpClient())
            {
                smtpClient.Host = host;

                if (port.HasValue)
                {
                    smtpClient.Port = port.Value;
                }

                if (credentialsByHost != null)
                {
                    smtpClient.Credentials = credentialsByHost;
                }

                smtpClient.Send(mailMessage);
            }
        }
    }

    public interface ISmtpClientWrapper
    {
        void Send(MailMessage mailMessage, string host, int? port, System.Net.ICredentialsByHost credentialsByHost);
    }
}
