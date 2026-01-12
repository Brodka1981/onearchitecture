using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DcServiceOwnerInfo
    {
        public int IdLogin { get; set; }
        public string Login { get; set; }
        public int IdAnagrafica { get; set; }
        public string ServiceName { get; set; }
    }
}
