using System;
using System.Collections.Generic;
using Aruba.ImportTool.Models.Helpers;

namespace Aruba.ImportTool.Models
{
    public class ImportAddonProduct
    {
        public string CategoryCode { get; set; }
        public string ProductCode { get; set; }
        public string Description { get; set; }
        public decimal? Price { get; set; }
        public decimal? OneTimePrice { get; set; }
        public decimal? RenewPrice { get; set; }
        public int? OldArticleId { get; set; }
        public Dictionary<string, AddonCustomColumn> ServerProducts { get; set; }

        public override string ToString()
        {
            return String.Format("CategoryCode: {0}, ProductCode: {1}", CategoryCode, ProductCode);
        }
    }
}