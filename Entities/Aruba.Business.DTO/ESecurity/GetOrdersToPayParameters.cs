using System;

namespace Aruba.Business.DTO.ESecurity
{
    public class GetOrdersToPayParameters
    {
        public int TechnorailArticle { get; set; }
        public DateTime? FromDate { get; set; }
    }
}
