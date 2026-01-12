using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{
    public class OpenSslResult
    {
        public string OutputString { get; set; }
        public string ErrorString { get; set; }
        public bool HasError { get; set; }
        public string DecyptedPrivateKey { get; set; }
        public string CustomErrorMessage { get; set; }
    }

    public class Basekit_Provisioning_ServiceWrapper
    {
        private string _OpenSslExePath = string.Empty;
        private OpenSslResult _Result;
        private string _domainName = string.Empty;
        private string _privateKey = string.Empty;
        private string _certificateContent = string.Empty;

        public Basekit_Provisioning_ServiceWrapper()
        {
            _OpenSslExePath = ConfigurationManager.AppSettings["SslCertificate_Basekit_OpenSslPath"];
#if DEBUG
            _OpenSslExePath = Directory.GetCurrentDirectory() + "\\ExternalLibs\\";
#endif
            _Result = new OpenSslResult();
        }

        public async Task DeleteDomain_Async(string domainName)
        {
		    var domainPattern = domainName.ToLower().StartsWith("www.") ? "*" + domainName.Remove(0, 3) : "*." + domainName;
            var client = new ServiceReferences.ServiceBasekit.ServiceBasekitClient();
            var result = await client.RemoveSslCertificateAsync(domainPattern);
            if (!result.Success)
            {
                var errorMessage = string.Format($"Basekit ---> DeleteDomain_Async() domainPattern:{domainPattern}  ServiceBasekit.RemoveSslCertificate failed whit error: {{0}} response content: {{1}} status code: {{2}}",
                           result.ExceptionInfo != null ? result.ExceptionInfo.Message + Environment.NewLine + result.ExceptionInfo.StackTrace   : "no error",
                           (result.Value != null && !string.IsNullOrEmpty(result.Value.Content)) ? result.Value.Content : "no content",
                           (result.Value != null && !string.IsNullOrEmpty(result.Value.Message)) ? result.Value.Message : "no status code");
                throw new ApplicationException(errorMessage); 
            }
        }

        public async Task DeployDomain_Async(string domainName, string pem_PrivateKey, string pem_Content, string password)
        {
            _domainName = domainName;
            _privateKey = pem_PrivateKey;
            _certificateContent = pem_Content;
            try
            {
                var sb = new StringBuilder(_privateKey.Replace(@"\n", Environment.NewLine));
                /* await openssl console command */
                await RemoveOpenSslPrivateKeyPassPhrase(sb.ToString(), password);

                if (!_Result.HasError)
                {
                    var client = new ServiceReferences.ServiceBasekit.ServiceBasekitClient();
                    var result = await client.AddSslCertificateAsync(_domainName.StartsWith("www.") ? _domainName.Remove(0, 4) : _domainName, _Result.DecyptedPrivateKey, _certificateContent);
                    if (!result.Success)
                    {
                        var errorMessage = string.Format($"Basekit ---> DeployDomain_Async() ServiceBasekit.AddSslCertificate failed domain:{domainName} error: {{0}} response content: {{1}} status code: {{2}}",
                            result.ExceptionInfo != null ? result.ExceptionInfo.Message + Environment.NewLine + result.ExceptionInfo.StackTrace  : "no error",
                            (result.Value != null && !string.IsNullOrEmpty(result.Value.Content)) ? result.Value.Content : "no content",
                            (result.Value != null && !string.IsNullOrEmpty(result.Value.Message)) ? result.Value.Message : "no status code");
                        throw new ApplicationException(errorMessage);
                    }
                }
                else
                {
                    throw new ApplicationException("Basekit ---> DeployDomain_Async() openssl rsa failed " + _Result.CustomErrorMessage);
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SSL_CERTIFICATE_BASEKIT_FAILED 
                   .AddPar(
                   string.Format("Basekit ---> DeployDomain_Async() Domain:{0}", domainName),
                   string.Format("PrivateKey:{0}", pem_PrivateKey),
                   string.Format("Certificate Content:{0}", pem_Content),
                   ex));
            }
        }

        private async Task RemoveOpenSslPrivateKeyPassPhrase(string encrypted, string password)
        {
            var guid = System.Guid.NewGuid().ToString();
            var args = BuildConsoleArgs(guid, password);
            var filename = Path.Combine(_OpenSslExePath, guid + ".key");

            using (var sw = new StreamWriter(filename))
            {
                sw.Write(encrypted);
                sw.Close();
            }

            var psi = new ProcessStartInfo(string.Format(@"{0}\{1}", _OpenSslExePath, "openssl.exe"), args)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                RedirectStandardInput = true,
                CreateNoWindow = false,
                UseShellExecute = false,
                ErrorDialog = true
            };

            await Task.Run(() =>
            {
                using (var process = new Process { StartInfo = psi })
                {
                    try
                    {
                        process.ErrorDataReceived += process_ErrorDataReceived;
                        process.OutputDataReceived += process_OutputDataReceived;
                        process.Start();

                        process.BeginErrorReadLine();
                        process.BeginOutputReadLine();
                        process.WaitForExit();

                        ProcessOpenSslResult();

                        if (File.Exists(filename))
                            File.Delete(filename);
                    }
                    catch (Exception ex)
                    {
                        if (File.Exists(filename))
                            File.Delete(filename);

                        _Result.HasError = true;
                        _Result.CustomErrorMessage = string.Format("Basekit ---> RemoveOpenSslPrivateKeyPassPhrase() openssl process fail with error: {0}", ex.Message);
                        throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SSL_CERTIFICATE_BASEKIT_DECRYPT_FAILED
                            .AddPar
                            (
                                string.Format("File:{0}", guid),
                                string.Format("Args{0}", args, ex)
                            ));
                    }
                }
            });
        }

        private void ProcessOpenSslResult()
        {
            /* Check if openssl process give back some errors
               Output from openssl can contains some warning we ingnore it */
            if (!string.IsNullOrEmpty(_Result.ErrorString))
                _Result.HasError = _Result.ErrorString.ToLower().Contains("error") ? true : false;
            
            if (!string.IsNullOrEmpty(_Result.OutputString) && !_Result.HasError)
            {
                if (_Result.OutputString.ToLower().Contains("rsa key ok"))
                {
                    var regBegin = new Regex("-----BEGIN RSA PRIVATE KEY-----", RegexOptions.RightToLeft);
                    var regEnd = new Regex("-----END RSA PRIVATE KEY-----", RegexOptions.RightToLeft);
                    var matchBegin = regBegin.Match(_Result.OutputString);
                    var matchEnd = regEnd.Match(_Result.OutputString);
                    _Result.DecyptedPrivateKey = _Result.OutputString.Substring(matchBegin.Index);
                }
                else
                {
                    _Result.HasError = true;
                    _Result.CustomErrorMessage = string.Format("Basekit ---> ProcessOpenSslResult() openssl check private key fail: output: {0} error: {1}", _Result.OutputString,!string.IsNullOrEmpty(_Result.ErrorString) ? _Result.ErrorString : "");
                }
            }
        }

        private void process_OutputDataReceived(object sender, DataReceivedEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.Data))
                _Result.OutputString += e.Data + Environment.NewLine;
        }

        private void process_ErrorDataReceived(object sender, DataReceivedEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                _Result.ErrorString += e.Data + Environment.NewLine;
                _Result.HasError = true;
            }
        }

        private string BuildConsoleArgs(string guid, string password)
        {
            return string.Format(@" rsa -check -in {0}\{1}.key -passin pass:{2}", this._OpenSslExePath, guid, password);
        }

        public async Task EditSitesByDomain_Async(string domainName, string protocol)
        {         
            var client = new ServiceReferences.ServiceBasekit.ServiceBasekitClient();
            var result = await client.EditSitesByDomainAsync(domainName, protocol);
            if (!result.Success)
            {
                var err = result.ExceptionInfo != null ? result.ExceptionInfo.Message + Environment.NewLine + result.ExceptionInfo.StackTrace : "no error";
                var msg = (result.Value?.Length > 0 ? string.Join(Environment.NewLine, result.Value.Select(r => r.Message)) : "no messages");
                var errorMessage = $"Basekit ---> EditSitesByDomain_Async() ServiceBasekit.EditSitesByDomainAsync failed with error:{err}, message:{msg}, protocol:{protocol}, domain:{domainName}";

                throw new ApplicationException(errorMessage);
            }
        }

        public async Task<string> GetSite_Async(int idBaseKit)
        {
            var client = new ServiceReferences.ServiceBasekit.ServiceBasekitClient();
            var result = await client.GetSiteAsync(idBaseKit);
            if (!result.Success)
            {
                var err = result.ExceptionInfo != null ? result.ExceptionInfo.Message + Environment.NewLine + result.ExceptionInfo.StackTrace : "no error";
                var errorMessage = string.Format("Basekit ---> GetSite_Async() ServiceBasekit.GetSiteAsync failed with error:{0}, code:{1}, message:{2}, idBasekit:{3} ", err,
                    result.ResultCode, result.ResultMessage, idBaseKit);

                throw new ApplicationException(errorMessage);
            }
            return result.Value;
        }
        public async Task EditSitesByBaseKitID_Async(int baseKitID, string protocol)
        {
            var client = new ServiceReferences.ServiceBasekit.ServiceBasekitClient();
            var result = await client.EditSiteByBaseKitIDAsync(baseKitID, protocol);
            if (!result.Success)
            {
                var err = result.ExceptionInfo != null ? result.ExceptionInfo.Message + Environment.NewLine + result.ExceptionInfo.StackTrace : "no error";
                var msg = !string.IsNullOrEmpty(result.Value?.Message) ? result.Value.Message : "no message";
                var errorMessage = $"Basekit ---> EditSitesByBaseKitID_Async() ServiceBasekit.EditSitesByBaseKitID_Async failed with error:{err}, message:{msg}, protocol:{protocol}, basekitId:{baseKitID}";

                throw new ApplicationException(errorMessage);
            }
        }
    }
}
