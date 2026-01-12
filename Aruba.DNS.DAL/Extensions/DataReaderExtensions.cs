using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.DNS.DAL.Extensions
{
    static class DataReaderExtensions
    {
        public static object GetSafe(this IDataReader reader, string name)
        {
            try
            {
                var value = reader[name];
                if (Convert.IsDBNull(value))
                {
                    return null;
                }
                return value;
            }
            catch
            {
                return null;
            }
        }
    }
}