using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Log
{
    public interface ILogRepository
    {
        List<ConfigLog> GetConfigXML();
        List<ConfigLog> GetConfigXML(string appenderName);
    }
}
