using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class EndlessUser
    {
        public int UserID { get; set; }
        public string Type { get; set; }
        public DateTime? ExpirationDate { get; set; }
    }
}
