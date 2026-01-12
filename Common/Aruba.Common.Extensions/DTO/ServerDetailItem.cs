using System;

namespace Aruba.Common.Extensions.DTO
{
    public class ServerDetailItem
    {
        /// <summary>
        /// Expiration date of each product
        /// </summary>
        public DateTime? ExpirationDate { get; set; }

        /// <summary>
        /// Product ID
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Product Code
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        /// Product Code
        /// </summary>
        public string ProductCategoryCode { get; set; }

        /// <summary>
        /// Qty of ordered products.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Unit price of product. Price of 1 qty. No activation price shuld be included.
        /// </summary>
        public decimal UnitPrice { get; set; }
        
    }
}