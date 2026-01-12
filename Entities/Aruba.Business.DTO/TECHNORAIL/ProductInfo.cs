//using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ProductInfo
    {
        public ArticlesInfo Articles { get; set; }
        public List<AttributeInfo> Attributes { get; set; }
        public string ParentProductDescription { get; set; }
        public int ParentProductID { get; set; }

        //TODO Gianni: Verificare se serve effettivamente, altrimenti togliere
        public bool Selected { get; set; }
        //[Term]
        //[JsonIgnore]
        [DataType(DataType.Currency)]
        public decimal Price
        {
            get
            {
                if (this.Articles == null || this.Articles.ListOfArticles == null)
                    return 0;
                return this.Articles.ListOfArticles.Sum(x => x.Prices.Sum(p => p.Value));
            }
        }

        //[Term]
        //[JsonIgnore]
        [DataType(DataType.Currency)]
        public string PriceFormatValue
        {
            get
            {
                return Price.ToString("N2").Substring(0, Price.ToString("N2").Length - 3);
            }
        }

        //[Term]
        //[JsonIgnore]
        [DataType(DataType.Currency)]
        public string PriceFormatDecimalValue
        {
            get
            {
                return Price.ToString("N2").Substring(Price.ToString("N2").Length - 3, 3);
            }
        }

        //[Term]
        //[JsonIgnore]
        public string PaymentType
        {
            get
            {
                if (this.Articles == null || this.Articles.ListOfArticles == null)
                    return PaymentTypes.Monthly.ToString();
                foreach (var item in this.Articles.ListOfArticles)
                {
                    return item.Prices.Where(x => x.Value > 0).Select(x => x.PaymentType.ToString()).FirstOrDefault();
                }
                return PaymentTypes.Monthly.ToString();
            }
        }

        //[Term]
        //[JsonIgnore]
        public int Quantity
        {
            get
            {
                if (this.Articles == null || this.Articles.ListOfArticles == null)
                    return 0;
                return this.Articles.ListOfArticles.Where(x => x.RowOrderID == x.ParentRowID).Sum(x => x.Quantity);
            }
        }


        public int OrderProductID
        {
            get 
            {
                if(this.Attributes == null)
                    return 0;
                return Convert.ToInt32(this.Attributes.Where(x => x.Key.Equals("Order_ProductID")).Select(x => x.Value).SingleOrDefault());
            }
        }

        public int BundlePackageID
        {
            get
            {
                if (this.Attributes == null)
                    return 0;
                return Convert.ToInt32(this.Attributes.Where(x => x.Key.Equals("Bundle_PackageID")).Select(x => x.Value).SingleOrDefault());
            }
        }


        public int MNGArticleID()
        {
            if (this.Articles == null || this.Articles.ListOfArticles == null)
                return 0;
            return Articles.ListOfArticles.Where(x => x.Attributes.Any(y => y.Value.Equals("MANAGED"))).Select(x => x.ProductID).FirstOrDefault();
        }

        public int WBMArticleID()
        {
            if (this.Articles == null || this.Articles.ListOfArticles == null)
                return 0;
            return Articles.ListOfArticles.Where(x => x.Attributes.Any(y => y.Value.Equals("WEBMATRIX"))).Select(x => x.ProductID).FirstOrDefault();
        }

        public int HSGArticleID()
        {
            if (this.Articles == null || this.Articles.ListOfArticles == null)
                return 0;
            return Articles.ListOfArticles.Where(x => x.Attributes.Any(y => y.Value.Equals("HOUSING"))).Select(x => x.ProductID).FirstOrDefault();
        }
    }
}
