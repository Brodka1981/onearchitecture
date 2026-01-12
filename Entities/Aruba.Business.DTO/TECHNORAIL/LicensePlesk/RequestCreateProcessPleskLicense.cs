using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class RequestCreateProcessPleskLicense
    {
        public RequestCreateKey RequestCreateKey { get; set; }
        public RequestTerminateKey RequestTerminateKey { get; set; }

        public PleskMethods PleskMethods { get; set; }
    }

    public class RequestRemovePleskFromServerScheda
    {
        public long IdCreateProcessPleskLicense { get; set; }
        public int? ServiceID { get; set; }
    }
}
