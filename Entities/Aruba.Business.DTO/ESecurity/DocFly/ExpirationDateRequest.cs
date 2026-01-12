using System;

namespace Aruba.Business.DTO
{
    public class ExpirationDateRequest
    {
        public string Token { get; set; }
        public string Username { get; set; }
        public DateTime ExpirationDateUtc { get; set; }
    }
}
