using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Infrastructure.Model.DTO.Notification
{
    public class CopyDeliveryDataToMongoDBParameters
    {
        public int TotalItemsInSnapshot { get; set; }

        public int ItemsPerPage { get; set; }
    }
}
