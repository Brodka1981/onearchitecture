using System;
using System.Net.Mail;

namespace Aruba.Business.DTO.TECHNORAIL.ESecurity.Conventions
{
    public class OwnerDataInternal
    {
        public OwnerDataInternal(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException(@"Value cannot be null or whitespace", nameof(email));

            try
            {
                Email = new MailAddress(email);
            }
            catch
            {
                throw new FormatException("Formato della casella e-mail non valido");
            }
        }
        public MailAddress Email { get; private set; }
    }
}
