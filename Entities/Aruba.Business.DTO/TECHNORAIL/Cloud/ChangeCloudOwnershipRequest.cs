using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ChangeCloudOwnershipRequest
    {
        public int IDLogin { get; set; }
        public int NewIDLogin { get; set; }
    }
}
