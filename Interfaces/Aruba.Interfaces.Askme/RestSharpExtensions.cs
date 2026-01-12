using RestSharp;
using System;
using System.Linq;

namespace Aruba.Interfaces.Askme
{
    internal static class RestSharpExtensions
    {
        public static void RemoveHeader(this IRestRequest request, string key)
        {
            foreach (var header in request.Parameters.Where(parameter => parameter.Name.Equals(key, StringComparison.OrdinalIgnoreCase)).ToArray())
            {
                request.Parameters.Remove(header);
            }
        }
    }
}
