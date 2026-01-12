using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry
{
    public class DeleteWindowInternal
    {
        public string ChannelType { get; set; }
        public string ProductCode { get; set; }
        public Guid WindowID { get; set; }
    }
}
