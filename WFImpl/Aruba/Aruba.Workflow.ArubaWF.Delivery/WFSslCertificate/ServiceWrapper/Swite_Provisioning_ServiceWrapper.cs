using Aruba.Workflow.Swite;
using System;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{
    public class Swite_Provisioning_ServiceWrapper
    {
        private OpenSsl _OpenSsl = null;
        private SwiteServiceWrapper _SwiteIntWrapper = null;
        private string _domainName = string.Empty;
        private string _privateKey = string.Empty;
        private string _certificateContent = string.Empty;

        public Swite_Provisioning_ServiceWrapper()
        {
            _OpenSsl = new OpenSsl();
            _SwiteIntWrapper = new SwiteServiceWrapper();
        }

        public async Task DeleteDomain_Async(string domainName)
        {
            _SwiteIntWrapper.DeleteSSL(domainName);
            await Task.FromResult(0);
        }

        public async Task DeployDomain_Async(string domainName, string pem_PrivateKey, string pem_Content, string password)
        {
            _domainName = domainName; 
            _privateKey = pem_PrivateKey; 
            _certificateContent = pem_Content;
            StringBuilder sb = new StringBuilder(_privateKey.Replace(@"\n", Environment.NewLine));
            /* await openssl console command */
            await _OpenSsl.RemoveOpenSslPrivateKeyPassPhrase(sb.ToString(), password);

            if (!_OpenSsl.Result.HasError)
            {
                var result = _SwiteIntWrapper.AddSSL(domainName, _OpenSsl.Result.DecyptedPrivateKey, _certificateContent);
                if (!result.Success)
                {
                    var errorMessage = string.Format("SwiteIntWrapper.AddSSL failed whit error: {0}",
                                        result.Exception != null ? result.Exception.ToString() : "no error");
                    throw (new Exception(errorMessage));
                }

            }
            else
            {
                throw (new Exception("openssl rsa failed " + _OpenSsl.Result.CustomErrorMessage));
            }
            
            await Task.FromResult(0);
        }
    }
}
