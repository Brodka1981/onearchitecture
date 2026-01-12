using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CustomerHints
    {
        public string RequestToken { get; set; }
        public Dictionary<string, string> Emails { get; set; }
    }
}