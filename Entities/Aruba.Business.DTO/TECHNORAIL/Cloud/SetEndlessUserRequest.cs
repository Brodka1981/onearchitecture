
using System;

namespace Aruba.Business.DTO
{
    public class SetEndlessUserRequest
    {
        public int UserId { get; set; }
        public bool Enabled { get; set; }
        public string Type { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string OperatorName { get; set; }
        public string Note { get; set; }
    }
}
