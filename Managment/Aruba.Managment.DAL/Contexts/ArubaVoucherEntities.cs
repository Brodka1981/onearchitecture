using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Managment.DAL.Contexts
{
    public partial class ArubaVoucherEntities
    {
        public const string Metadata = "res://*/Contexts.ArubaVoucher.csdl|res://*/Contexts.ArubaVoucher.ssdl|res://*/Contexts.ArubaVoucher.msl";

        public ArubaVoucherEntities(string connectionString)
            : base(connectionString)
        { }
       
    }
}
