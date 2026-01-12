namespace Aruba.Business.DTO
{
    public class MailboxData
    {
        /// <summary>
        /// OrderId associated to the new mailbox that is going to be created
        /// </summary>
        public int OrderId { get; set; }
        /// <summary>
        /// Email address to create
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// Password of the new mailbox. The password has to be encrypted using SecureString object
        /// </summary>
        public SecureString Password { get; set; }
        /// <summary>
        /// Set it to true to create the mailbox, or to false to make only the validations.
        /// </summary>
        public bool CreateMailbox { get; set; }
        /// <summary>
        /// 1 - Formmail 
        /// 2 - Freemail
        /// </summary>
        public int CreateMode { get; set; }
        
    }
}
