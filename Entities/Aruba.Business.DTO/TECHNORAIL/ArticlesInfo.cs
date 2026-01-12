using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ArticlesInfo
    {
        public List<ArticleInfo> ListOfArticles { get; set; }

        public decimal PriceByParentRow(int parentRowId, PaymentTypes paymentType)
        {
            var articles = ListOfArticles.Where(a => a.ParentRowID == parentRowId).ToList();
            return articles.Sum(a => a.PricesByType(paymentType));
        }

        public int OSArticleIDByParentRow(int parentRowId)
        {
            var articles = ListOfArticles.Where(a => a.ParentRowID == parentRowId).ToList();
            return articles.Where(b => b.Attributes.Any(c => c.Value.Equals("OS"))).Select(b => b.ProductID).SingleOrDefault();
        }

        public int BNDArticleIDByParentRow(int parentRowId)
        {
            var articles = ListOfArticles.Where(a => a.ParentRowID == parentRowId).ToList();
            return articles.Where(b => b.Attributes.Any(c => c.Value.Equals("BANDA"))).Select(b => b.ProductID).SingleOrDefault();
        }

        public int MNGArticleIDByParentRow(int parentRowId)
        {
            var articles = ListOfArticles.Where(a => a.ParentRowID == parentRowId).ToList();
            return articles.Where(b => b.Attributes.Any(c => c.Value.Equals("MANAGED"))).Select(b => b.ProductID).SingleOrDefault();
        }

        public int WBMArticleIDByParentRow(int parentRowId)
        {
            var articles = ListOfArticles.Where(a => a.ParentRowID == parentRowId).ToList();
            return articles.Where(b => b.Attributes.Any(c => c.Value.Equals("WEBMATRIX"))).Select(b => b.ProductID).SingleOrDefault();
        }

        public decimal TotPriceForPackageByParentRow(int parentRowId, PaymentTypes paymentType)
        {
            var articles = ListOfArticles.Where(a => a.ParentRowID == parentRowId && (a.Attributes.Any(c => c.Value.Equals("PACKAGE_ARTICLE")))).ToList();
            return articles.Sum(a => a.PricesByType(paymentType));
        }

    }
}
