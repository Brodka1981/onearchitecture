using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class MyDatacenterBaseConfiguration
    {
        public int TechnorailArticleId { get; set; }
        public int ServerHardwareProductId { get; set; }
        public string ServerHardwareProductCode { get; set; }
        public int ServerAddonProductId { get; set; }
        public string ServerAddonProductCode { get; set; }
        public string ServerAddonName { get; set; }
        public int ServerAddonQuantity { get; set; }
        public string ServerAddonProductCategoryCode { get; set; }
        public DateTime StartDate { get; set; }
        public string ServerCategoryCode { get; set; }

    }
}