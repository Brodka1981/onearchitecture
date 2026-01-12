using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class Office365LicenseInfo : BaseOffice365License
    {
        public OrderInfo UnpaidOrder { get; set; }
    }
}
