using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Common.Extensions.DTO
{
    internal class DedicatetServerOrderRenewDependencyItem
    {
        internal DedicatetServerOrderRenewDependencyItem()
        {
            DependedServerItems = new List<DependedServerDetailItem>();
            ParentCategories = new List<string>();
        }

        internal DedicatetServerOrderRenewDependencyItem(DependedServerDetailItem dependedServerItem)
        {
            DependedServerItems = new List<DependedServerDetailItem>();
            DependedServerItems.Add(dependedServerItem);
            ParentCategories = new List<string>();
        }

        internal DedicatetServerOrderRenewDependencyItem(List<DependedServerDetailItem> dependedServerItems)
        {
            DependedServerItems = new List<DependedServerDetailItem>();
            DependedServerItems.AddRange(dependedServerItems);
            ParentCategories = new List<string>();
        }

        internal int Qty { get; set; }

        internal string ProductCode { get; set; }

        internal bool IsNewProduct { get; set; }

        internal bool IsSameProduct { get; set; }

        internal bool IsDeleted { get; set; }

        internal List<string> ParentCategories { get; set; }

        internal List<DependedServerDetailItem> DependedServerItems { get; set; }
    }

    internal class DependedServerDetailItem
    {
        internal DependedServerDetailItem(string productCode, int dependedQty, List<string> parentCategories)
        {
            ProductCode = productCode;
            DependedQty = dependedQty;
            ParentCategories = parentCategories;
        }

        internal string ProductCode { get; set; }
        internal int DependedQty { get; set; }
        internal List<string> ParentCategories { get; set; }
    }
}
