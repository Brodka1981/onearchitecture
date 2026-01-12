using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.Classidra.ResponseModels
{
    public class ClassidraResponse<T>
    {
        public ClassidraAPIResponse APIResponse { get; set; }

        public Guid? APITransactionID
        {
            get
            {
                if (APIResponse == null) return null;
                return APIResponse.APITransactionID;
            }
        }

        public T ResponseData { get; set; }

        public bool Success { 
            get { 
                if (APIResponse == null) return false;
                return APIResponse.Success;
            } 
        }

        public ClassidraResponse()
        {
            APIResponse = null;
            ResponseData = default(T);
        }

        public ClassidraResponse(ClassidraAPIResponse apiResponse, T responseData = default(T))
        {
            this.APIResponse = apiResponse;
            this.ResponseData = responseData;
        }

    }
}
