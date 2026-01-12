using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class CancelItemRequest
    {
        public int ServiceId { get; set; }
        public int ServiceArticleId { get; set; }
        public List<int> ItemIds { get; set; }
    }
}
