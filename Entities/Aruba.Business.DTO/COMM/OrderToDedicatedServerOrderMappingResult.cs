using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class OrderToDedicatedServerOrderMappingResult
    {
        public DedicatedServerOrder DedicatedServerOrder { get; set; }
        public Dictionary<int, string> ArticleIDToProductCodeMappings { get; set; }
    }
}