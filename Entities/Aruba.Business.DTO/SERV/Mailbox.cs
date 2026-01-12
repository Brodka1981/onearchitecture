using System;

namespace Aruba.Business.DTO
{
    public class Mailbox
    {
        public string MailboxName { get; set; }

        public Mailbox()
        { }

        public Mailbox(string mailboxName)
        {
            if (mailboxName == null)
            {
                throw new ArgumentNullException("mailboxName");
            }
            MailboxName = mailboxName;
        }
    }
}
