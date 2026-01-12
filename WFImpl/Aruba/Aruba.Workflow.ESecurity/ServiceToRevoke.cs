using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity
{
    public class ServiceToRevoke
    {
        public bool IsIdentity { get; set; }
        public int? ParentServiceId { get; set; }
        public List<int> CredentialServiceIds { get; set; }
        public bool Success { get; private set; }
        public string ErrorMessage { get; private set; }
        public int Offset { get; set; }

        public ServiceToRevoke(bool isIdentity, int? parentServiceId, List<int> serviceIds, bool success, string errorMessage)
        {
            IsIdentity = isIdentity;
            ParentServiceId = parentServiceId;
            CredentialServiceIds = serviceIds;
            Success = success;
            ErrorMessage = errorMessage;
            Offset = 1;
        }
    }
}
