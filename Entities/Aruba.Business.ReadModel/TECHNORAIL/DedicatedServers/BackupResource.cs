using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class BackupResource
    {
        /// <summary>
        /// ID of the associated resource type
        /// </summary>
        public int? ResourceTypeId { get; set; }
        /// <summary>
        /// Unit used for the current resource
        /// </summary>
        public int Unit { get; set; }
        /// <summary>
        /// Resource amount limit according to the plan.
        /// </summary>
        public int? Limit { get; set; }
        /// <summary>
        /// Amount of resource used above the limit.
        /// </summary>
        public long RateQuantity { get; set; }
        /// <summary>
        /// Associated resource type description.
        /// </summary>
        public string ResourceType { get; set; }
        /// <summary>
        /// Amount of resource used below the limit
        /// </summary>
        public int UsedLimitQuantity { get; set; }
    }
}
