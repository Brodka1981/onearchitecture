using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ExternalServices.Response.Excentrica
{
    public class RevokeIdentityCredentialResponse : BaseResponse
    {
        public RevokeIdentityCredentialResponse(bool success, 
            string errorCode, 
            string errorMessage) : base(success, errorCode, errorMessage)
        {
        }
    }
}
