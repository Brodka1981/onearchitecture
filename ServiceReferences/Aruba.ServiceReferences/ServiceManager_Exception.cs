
namespace Aruba.ServiceReferences.AddebitiService
{
    public partial class WebServiceResult
    {
        public void CheckSuccess([System.Runtime.CompilerServices.CallerMemberName] string caller = "")
        {
            if(!this.Success)
            {
                if (this.ExceptionInfo != null)
                {
                    var exceptionInfo = string.Format("{0}, {1}, {2}", this.ExceptionInfo.Source, this.ExceptionInfo.Message, this.ExceptionInfo.StackTrace);
                    throw new ServiceReferenceException(string.Format("{3} ResultCode:{0}, ResultMessage:{1}, Exception:{2}", this.ResultCode, this.ResultMessage, exceptionInfo, caller));
                }
                else
                {
                    var message = string.Format("{2} ResultCode:{0}, ResultMessage:{1}", this.ResultCode, this.ResultMessage, caller);
                    throw new ServiceReferenceException(message);
                }
            }
        }
    }
}

namespace Aruba.ServiceReferences.DomainProvider
{
    public partial class WebServiceResult
    {
        public void CheckSuccess([System.Runtime.CompilerServices.CallerMemberName] string caller = "")
        {
            if (!this.Success)
            {
                if (this.ExceptionInfo != null)
                {
                    var exceptionInfo = string.Format("{0}, {1}, {2}", this.ExceptionInfo.Source, this.ExceptionInfo.Message, this.ExceptionInfo.StackTrace);
                    throw new ServiceReferenceException(string.Format("{3} ResultCode:{0}, ResultMessage:{1}, Exception:{2}", this.ResultCode, this.ResultMessage, exceptionInfo, caller));
                }
                else
                {
                    var message = string.Format("{2} ResultCode:{0}, ResultMessage:{1}", this.ResultCode, this.ResultMessage, caller);
                    throw new ServiceReferenceException(message);
                }
            }
        }
    }
}