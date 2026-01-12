using System;
using System.Configuration;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{
    public class Flazio_Provisioning_ServiceWrapper
    {
        private OpenSsl _OpenSsl = null;
        private string _domainName = string.Empty;
        private string _privateKey = string.Empty;
        private string _certificateContent = string.Empty;
        private string _CAIntermediateCertificateContent = string.Empty;
        private FlazioService flazioService = null;

        const string CAIntermediateCertificate = "CAIntermediateCertificate";

        public Flazio_Provisioning_ServiceWrapper()
        {
            _OpenSsl = new OpenSsl();
            flazioService = new FlazioService();
            _CAIntermediateCertificateContent = SafeGetConfigMissing(CAIntermediateCertificate);
            if (!string.IsNullOrEmpty(_CAIntermediateCertificateContent))
            {
                if (!IsBase64String(_CAIntermediateCertificateContent))
                {
                    throw new InvalidDataException($"Flazio_Provisioning_ServiceWrapper ---> Constructor() The {CAIntermediateCertificate} configuration value is not a valid base64 string.");
                }

                _CAIntermediateCertificateContent = FromBase64(_CAIntermediateCertificateContent);
                // Remarks: the expected result is:
                //-----BEGIN CERTIFICATE-----
                // a sequence of 65 character strings (except the last) + \n\r
                //e.g. MIIEzTCCA7WgAwIBAgIQd3Si11xoaWiGVRTTPRUvFzANBgkqhkiG9w0BAQsFADBv
                //-----END CERTIFICATE-----
            }
        }

        public void _BuildCertificateChainContent(string pem_Content, string pem_PrivateKey, string caIntermediate)
        {
            BuildCertificateChainContent(pem_Content, pem_PrivateKey, caIntermediate);
        }

        #region IsBase64String
        private static bool IsBase64String(string base64)
        {
            if (string.IsNullOrEmpty(base64))
                return false;
            if (base64.Length % 4 != 0)
                return false;
            var base64Regex = new Regex(@"^[a-zA-Z0-9\+/]*={0,3}$", RegexOptions.None);
            if (!base64Regex.IsMatch(base64))
                return false;

            try
            {
                Convert.FromBase64String(base64);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
        #endregion

        #region FromBase64
        private static string FromBase64(string base64Input)
        {
            return Encoding.UTF8.GetString(Convert.FromBase64String(base64Input));
        }
        #endregion

        private string SafeGetConfigMissing(string name) =>  ConfigurationManager.AppSettings.Get(name) ?? "";
        private string GetDomainNameWithoutPrefix(string domainName) => (domainName.StartsWith("www.")) ? domainName.Remove(0, 4) : domainName;
        private string ReplaceCarriageReturnLineFeedWithLineFeed(string content) => content.Replace("\r\n", "\n");
        private string EnsureTrailingNewLine(string content) =>  (!content.EndsWith("\n")) ? content + "\n" : content;
        
        private string BuildCertificateChainContent(string pem_Content, string pem_PrivateKey, string caIntermediate)
        {
            pem_Content = ReplaceCarriageReturnLineFeedWithLineFeed(pem_Content);
            pem_Content = EnsureTrailingNewLine(pem_Content);

            bool caIntermediateExist = !string.IsNullOrEmpty(caIntermediate);
            if (caIntermediateExist)
            {
                caIntermediate = ReplaceCarriageReturnLineFeedWithLineFeed(caIntermediate);
                caIntermediate = EnsureTrailingNewLine(caIntermediate);
            }

            pem_PrivateKey = ReplaceCarriageReturnLineFeedWithLineFeed(pem_PrivateKey);

            return caIntermediateExist ? $"{pem_Content}{caIntermediate}{pem_PrivateKey}" :
                $"{pem_Content}{pem_PrivateKey}";
        }

        public async Task DeployDomain_Async(string domainName, string pem_Content, string password, string pem_private_encrypted_key)
        {
            _domainName = domainName;
            _privateKey = pem_private_encrypted_key;
            _certificateContent = pem_Content;
            StringBuilder sb = new StringBuilder(_privateKey.Replace(@"\n", Environment.NewLine));
            /* await openssl console command */
            await _OpenSsl.RemoveOpenSslPrivateKeyPassPhrase(sb.ToString(), password);
            if (!_OpenSsl.Result.HasError)
            {
                _domainName = GetDomainNameWithoutPrefix(_domainName);

                int siteRef = flazioService.GetSiteRef(_domainName);
                string certificateChainContent = BuildCertificateChainContent(_certificateContent, _OpenSsl.Result.DecyptedPrivateKey, _CAIntermediateCertificateContent);
                // During the renew of a certificate, the old certificate must be deleted before adding the new one
                // an error is not thrown if the certificate does not exist.
                InternalDeleteSsl(siteRef, _domainName, throwException: false);

                AddSSLResponseInt response = flazioService.AddSsl(
                        siteRef, new EditMappedCertificateRequestInt()
                        {
                            Domain = _domainName,
                            Certificate = certificateChainContent
                        }
                );
                if (!response.Result)
                {
                    throw new ApplicationException($"Flazio_Provisioning_ServiceWrapper ---> DeployDomain_Async() flazioService.AddSsl failed with " +
                        $"error: {response?.Error?.Text ?? ""} code: {response?.Error?.Code ?? ""} _domainName {_domainName}");
                }
            }
            else
                throw (new Exception("Flazio_Provisioning_ServiceWrapper ---> DeployDomain_Async() openssl rsa failed " + _OpenSsl.Result.CustomErrorMessage));
        }

        private void InternalDeleteSsl(int siteRef, string domainName, bool throwException = true)
        {
            var response = flazioService.DeleteSsl(siteRef, new DeleteDomainRequestInt() { Domain = _domainName });
            if (!response.Result && throwException)
            {
                throw new ApplicationException($"Flazio_Provisioning_ServiceWrapper ---> InternalDeleteSsl() flazioService.DeleteSsl failed with " +
                    $"error: {response?.Error?.Text ?? ""} code: {response?.Error?.Code ?? ""} _domainName {_domainName}");
            }
        }

        public async Task DeleteDomain_Async(string domainName)
        {
            _domainName = domainName;
            _domainName = GetDomainNameWithoutPrefix(_domainName);
            InternalDeleteSsl(flazioService.GetSiteRef(_domainName), _domainName, throwException: true);
        }
    }
}