using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

using Aruba.Notifications.Private.Controllers.Notifications;
using System.Net;


namespace UnitTestPrivateWebApi.Fakes
{
    public class SmtpClientWrapper_Fake : ISmtpClientWrapper
    {
        public int Send_Called_Count { get; private set; }
        public Action<int, MailMessage, string, int?, ICredentialsByHost> Send_Action { get; set; }

        public SmtpClientWrapper_Fake()
        {
            this.Send_Called_Count = 0;
        }

        public void Send(MailMessage mailMessage, string host, int? port, ICredentialsByHost credentialsByHost)
        {
            this.Send_Called_Count++;

            this.Send_Action(this.Send_Called_Count, mailMessage, host, port, credentialsByHost);
        }
    }
}
