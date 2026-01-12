using System;
using System.Linq;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.ReadModel;

namespace Aruba.Common.Extensions.Helpers
{
    public class DedicatedServerHelpers
    {

        public static int? GetFixedQuantityByProductCode(string productCode)
        {
            const string IP_PREFIX = "IP_";
            const string BACKUP_PREFIX = "BK_";

            int? quantity = null;
            if (!string.IsNullOrWhiteSpace(productCode) && (productCode.ToUpperInvariant().StartsWith(IP_PREFIX) || productCode.ToUpperInvariant().StartsWith(BACKUP_PREFIX)))
            {
                int parsedQuantity;
                var prefixProductCode = productCode.ToUpperInvariant().Substring(0, productCode.ToUpperInvariant().LastIndexOf('_') + 1);
                if (Int32.TryParse(productCode.ToUpperInvariant().Replace(prefixProductCode, String.Empty), out parsedQuantity))
                {
                    quantity = parsedQuantity;
                    return quantity;
                }
            }
            return null;
        }

        public static List<string> GetProductsToRepay(List<ProductInfo> lstProdNew, List<ProductInfo> lstProdOld)
        {
            var productsToRepay = new List<string>();
            productsToRepay.AddRange(GetProductsToRepayForPlesk(lstProdNew, lstProdOld));
            return productsToRepay;
        }

        private static List<string> GetProductsToRepayForPlesk(List<ProductInfo> lstProdNew, List<ProductInfo> lstProdOld)
        {
            var pleskCategories = GetProductCategoryPlesk();
            var prodToCheckA = lstProdNew
                .Where(pa => pleskCategories.Contains(pa.ProductCategoryCode))
                .Select(r=>r.ProductCode.ToUpperInvariant())
                .ToList();
            var prodToCheckB = lstProdOld
                .Where(pb => pleskCategories.Contains(pb.ProductCategoryCode))
                .Select(r=>r.ProductCode.ToUpperInvariant())
                .ToList();;

            if (prodToCheckA.Except(prodToCheckB).Any() || prodToCheckB.Except(prodToCheckA).Any())
            {
                return prodToCheckA;
            }
            else
            {
                return new List<string>();
            }
        }

        public static List<string> GetProductCategoryPlesk()
        {
            return new List<string>() { "PSK", "PSKM", "PSKLP_15A", "PSKW", "PSKMW", "PSKMWWP", "PSKL", "PSKML", "PSKMLWP", "PSKLPW", "PSKLPL", "PSKMGWP" };
        }



    }
}