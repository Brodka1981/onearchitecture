using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel.CONNECTIVITY.Egon;

namespace Aruba.Interfaces.Connectivity.Egon
{
    public interface IEgonServiceProvider
    {
        List<NormalizedAddress> GetNormalizedAddress(string city, string address, string number, string zipCode, string provinceCode);
    }
}
