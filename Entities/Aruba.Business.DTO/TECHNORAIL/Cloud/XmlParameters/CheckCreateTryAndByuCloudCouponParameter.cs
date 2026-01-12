using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    /// <summary>
    /// Object used as parameter calling stored procedures via xml 
    /// </summary>
    public class CheckCreateTryAndBuyCloudCouponParameter
    {
        /// <summary>
        /// Request Index
        /// </summary>
        public int RI { get; set; }
        /// <summary>
        /// Send to
        /// </summary>
        public string ST { get; set; }
        /// <summary>
        /// TaxId
        /// </summary>
        public string TI { get; set; }
        /// <summary>
        /// Result code
        /// </summary>
        public string RC { get; set; }
        /// <summary>
        /// Request date
        /// </summary>
        public DateTime RD { get; set; }

    }
}
