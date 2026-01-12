using System;

namespace Aruba.Provisioning.Gateway
{
    public class ProvisioningResult<TData>
    {
        public bool Success { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public ProvisioningResultErrorSource? ErrorSource { get; set; }
        public int ProvisiongStatusID { get; set; }
        public string ExternalID { get; set; }
        public string InternalID { get; set; }
        public TData Data { get; set; }

        public void SetError(ProvisioningResultErrorSource source, string code, string message)
        {
            this.Success = false;
            this.ErrorSource = source;
            this.ErrorCode = code;
            this.ErrorMessage = message;
        }

        public void SetError(ProvisioningResultErrorSource source, int code, string message)
        {
            SetError(source, code.ToString(), message);
        }

        internal ProvisioningResult<TData>[] ToArray()
        {
            return new[] { this };
        }
    }
}