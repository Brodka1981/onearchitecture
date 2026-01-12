using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.NV3
{
    public class ApiResultException : Exception
    {
        public ApiResult ApiResult { get; set; }

        public ApiResultException()
        {
        }

        public ApiResultException(ApiResult apiResult)
        {
            ApiResult = apiResult;
        }

    }
}
