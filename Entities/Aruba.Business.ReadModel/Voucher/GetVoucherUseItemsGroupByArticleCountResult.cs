using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.Voucher
{
    public class GetVoucherUseItemsGroupByArticleCountResult
    {
        public List<UseItemsGroupByArticleCount> UseItemsGroupByArticleCounts { get; set; }

        public class UseItemsGroupByArticleCount
        {
            public DateTime? FirstDateOfPeriod { get; set; }
            public List<ArticleUsesCount> ArticleUsesCounts { get; set; }

            public class ArticleUsesCount
            {
                public string ArticleCode { get; set; }
                public int Count { get; set; }
            }
        }
    }
}
