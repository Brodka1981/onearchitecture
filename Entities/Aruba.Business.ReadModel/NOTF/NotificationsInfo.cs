using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class NotificationsInfo
    {
        /// <summary>
        /// Gets or sets the notification events.
        /// </summary>
        /// <value>
        /// The notification events.
        /// </value>
        public List<ReadModel.NotificationEvent> NotificationEvents { get; set; }

        /// <summary>
        /// Gets or sets the total record number.
        /// </summary>
        /// <value>
        /// The total record number.
        /// </value>
        public int TotalRecordNumber { get; set; }
    }
}
