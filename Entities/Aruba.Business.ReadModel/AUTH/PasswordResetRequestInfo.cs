using System;

namespace Aruba.Business.ReadModel
{
    public class PasswordResetRequestInfo
    {
        public string ObfuscatedEmail { get; set; }
        public string Token { get; set; }
    }
}
