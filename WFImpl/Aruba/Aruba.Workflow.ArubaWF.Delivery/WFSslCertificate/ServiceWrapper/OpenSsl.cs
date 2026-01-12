using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{
    public class OpenSslOutput
    {
        public string OutputString { get; set; }
        public string ErrorString { get; set; }
        public bool HasError { get; set; }
        public string DecyptedPrivateKey { get; set; }
        public string CustomErrorMessage { get; set; }
    }

    public class OpenSslCSR
    {
        public string private_encrypted_key { get; set; }
        public string csr { get; set; }
    }

    public class OpenSsl
    {
        private const string _confWarning = "WARNING: can't open config file: /usr/ssl/openssl.cnf";
        private const int MILLISECONDS_PS_TIMEOUT = 60000; //60 seconds before kill openssl process
        public  const int MAX_CN_SIZE = 64; // cn field lenght limit - do not cross otherwise CSR gen will crash
        private readonly string _openSslExeFolder = string.Empty;
        private readonly string _openSslExePath = string.Empty;
        private readonly string _openSslConfig = string.Empty;


        private OpenSslOutput _Result;
        public OpenSslOutput Result
        {
            get { return _Result; }
        }

        public OpenSsl()
        {
            _openSslExeFolder = ConfigurationManager.AppSettings["SslCertificate_Basekit_OpenSslPath"];
#if DEBUG
            _openSslExeFolder = Directory.GetCurrentDirectory() + "\\ExternalLibs\\";
            //_openSslExeFolder = "F:\\AM9193_OnArch\\UnitTest\\UnitTestWorkflow.Ssl\\bin\\Debug\\ExternalLibs";
#endif
            _openSslExePath = Path.Combine(_openSslExeFolder, "openssl.exe");
            _openSslConfig = Path.Combine(_openSslExeFolder, "usr\\ssl\\openssl.cnf");

            if (string.IsNullOrEmpty(_openSslExeFolder))
                throw new Exception("OpenSsl ---> Constructor error related to config value SslCertificate_Basekit_OpenSslPath");

            _Result = new OpenSslOutput();
        }

        public async Task<OpenSslCSR> GetCSRAsync(string st, string l, string o, string ou, string cn_par, string password)
        {
            string csr = null;
            string private_encrypted_key = null;

            var guid = Guid.NewGuid().ToString();
            var key_filename = Path.Combine(_openSslExeFolder, guid + ".key");
            var csr_filename = Path.Combine(_openSslExeFolder, guid + ".csr");
            var args = $" genrsa -out {key_filename} -aes128 -passout pass:{password} 2048";

            var psi = new ProcessStartInfo(_openSslExePath, args)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                RedirectStandardInput = true,
                CreateNoWindow = false,
                UseShellExecute = false,
                ErrorDialog = true
            };

            try
            {
                await Task.Run(() =>
                {
                    using (var process = new Process { StartInfo = psi })
                    {
                        process.OutputDataReceived += diag_process_OutputDataReceived;
                        process.ErrorDataReceived += diag_process_ErrorDataReceived;
                        process.Start();
                        process.BeginErrorReadLine();
                        process.BeginOutputReadLine();

                        if (!process.WaitForExit(MILLISECONDS_PS_TIMEOUT))
                            process.Kill();

                        _Result.OutputString += $"ExitCode={process.ExitCode}";
                        _Result.HasError = process.ExitCode != 0;
                    }
                });

                if (_Result.HasError)
                    throw new ApplicationException($"OpenSSL ---> GetCSRAsync:  ErrorString:{_Result.ErrorString} OutputString:{Result.OutputString}");

                string adjusted_args = null, cn = cn_par; //, dom_name;
                if (cn_par.Length > MAX_CN_SIZE) { // QA-16531 bug fix
                    // according to suggestion in DEC-15553 we decided to use approach2 isntead of ap.1, anyway I leave the ap.1 code 
                    // commented in this source because it might be useful for future uses or as a reference for an advanced CSR creation

                    // approach 1: create a CSR with domain name in the SAN field
                    /*
                    var cn_labels = cn_par.Split('.');
                    if (cn_labels.Length > 1 && cn_labels[0] == "*") {  // we expect and can process only a classic cn like *.domainname.tld
                        dom_name = string.Join(".", cn_labels.Skip(1));
                        // there are 2 approaches to solve this problem: set cn to the domain 1st label (truncation) or set cn empty, we choose empty   
                        //cn = cn_labels[1].Substring(0, Math.Min(cn_labels[1].Length, MAX_CN_SIZE));
                        cn = string.Empty;
                        adjusted_args = $@" req -new -sha256 -out {csr_filename} -key {key_filename} -subj ""/C=IT/ST={st}/L={l}/O={o}/OU={ou}/CN={cn}"" -addext ""subjectAltName = DNS:{dom_name}""  -passin pass:{password} -config {_openSslConfig}";
                    }
                    */

                    // approach 2: create a CSR with empty subj, our CA will take domain data from the API request
                    adjusted_args = $@" req -new -sha256 -out {csr_filename} -key {key_filename} -subj ""/"" -passin pass:{password} -config {_openSslConfig}";
                }
                psi.Arguments = adjusted_args ?? $@" req -new -sha256 -out {csr_filename} -key {key_filename} -subj ""/C=IT/ST={st}/L={l}/O={o}/OU={ou}/CN={cn}"" -passin pass:{password} -config {_openSslConfig}";

                await Task.Run(() =>
                {
                    using (var process = new Process { StartInfo = psi })
                    {
                        process.ErrorDataReceived += process_ErrorDataReceived;
                        process.OutputDataReceived += process_OutputDataReceived;
                        process.Start();
                        process.BeginErrorReadLine();
                        process.BeginOutputReadLine();

                        if (!process.WaitForExit(MILLISECONDS_PS_TIMEOUT))
                            process.Kill();

                        _Result.HasError = process.ExitCode != 0;
                    }
                });

                if (_Result.HasError)
                    throw new ApplicationException($"OpenSSL ---> GetCSRAsync()  ErrorString:{_Result.ErrorString} OutputString:{Result.OutputString}");

                private_encrypted_key = File.ReadAllText(key_filename);
                csr = File.ReadAllText(csr_filename);
            }
            catch (Exception ex)
            {
                _Result.HasError = true;
                // ERR_SSL_CERTIFICATE_DECRYPT_FAILED ---> 1 Par
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SSL_CERTIFICATE_DECRYPT_FAILED
                    .AddPar($"OpenSSL ---> GetCSRAsync() File:{guid} ErrorString:{_Result.ErrorString} Exeption:{ex.Message}"), ex);
            }
            finally
            {
                if (File.Exists(key_filename))
                    File.Delete(key_filename);
                if (File.Exists(csr_filename))
                    File.Delete(csr_filename);
            }

            return new OpenSslCSR()
            { 
                csr = csr,
                private_encrypted_key = private_encrypted_key,
            };
        }

        public async Task<string> ConvertPEM2PKCS12Async(string pem, string private_encrypted_key, string csr_password, string password)
        {
            byte[] pfx;
            var guid = Guid.NewGuid().ToString();
            var pfx_filename = Path.Combine(_openSslExeFolder, guid + ".pfx");

            var pkey_filename = Path.Combine(_openSslExeFolder, guid + ".pkey");
            using (var sw = new StreamWriter(pkey_filename))
            {
                sw.Write(private_encrypted_key);
                sw.Close();
            }

            var pem_filename = Path.Combine(_openSslExeFolder, guid + ".pem");
            using (var sw = new StreamWriter(pem_filename))
            {
                sw.Write(pem);
                sw.Close();
            }
            
            var args = $" pkcs12 -export -inkey {pkey_filename} -in {pem_filename} -out {pfx_filename} -passin pass:{csr_password} -password pass:{password}";
            var psi = new ProcessStartInfo(_openSslExePath, args)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                RedirectStandardInput = true,
                CreateNoWindow = false,
                UseShellExecute = false,
                ErrorDialog = true
            };

            try
            {
                await Task.Run(() =>
                {
                    using (var process = new Process { StartInfo = psi })
                    {
                        process.ErrorDataReceived += process_ErrorDataReceived;
                        process.Start();
                        process.BeginErrorReadLine();
                        process.BeginOutputReadLine();

                        if (!process.WaitForExit(MILLISECONDS_PS_TIMEOUT))
                            process.Kill();

                        _Result.HasError = process.ExitCode != 0;
                    }
                });

                if (_Result.HasError)
                    throw new ApplicationException($"openssl ---> ConvertPEM2PKCS12Async(): {_Result.ErrorString} {_Result.OutputString}");

                pfx = File.ReadAllBytes(pfx_filename);
            }
            catch (Exception ex)
            {
                _Result.HasError = true;
                // ERR_SSL_CERTIFICATE_DECRYPT_FAILED ---> 1 Par
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SSL_CERTIFICATE_DECRYPT_FAILED
                    .AddPar($"openssl ---> ConvertPEM2PKCS12Async() File:{guid} ErrorString:{_Result.ErrorString}"), ex);
            }
            finally
            {
                if (File.Exists(pfx_filename))
                    File.Delete(pfx_filename);

                if (File.Exists(pkey_filename))
                    File.Delete(pkey_filename);

                if (File.Exists(pem_filename))
                    File.Delete(pem_filename);
            }

            return System.Convert.ToBase64String(pfx);
        }

        public async Task RemoveOpenSslPrivateKeyPassPhrase(string encrypted, string password)
        {
            var guid = Guid.NewGuid().ToString();
            var args = string.Format(@" rsa -check -in {0}\{1}.key -passin pass:{2}", _openSslExeFolder, guid, password);
            var filename = Path.Combine(_openSslExeFolder, guid + ".key");

            using (var sw = new StreamWriter(filename))
            {
                sw.Write(encrypted);
                sw.Close();
            }

            var psi = new ProcessStartInfo(_openSslExePath, args)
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
                        if (!process.WaitForExit(MILLISECONDS_PS_TIMEOUT))
                            process.Kill();

                        ProcessOpenSslResult();

                        if (File.Exists(filename))
                            File.Delete(filename);
                    }
                    catch (Exception ex)
                    {
                        if (File.Exists(filename))
                            File.Delete(filename);
                        _Result.HasError = true;
                        _Result.CustomErrorMessage = string.Format("openssl process fail with error: {0}", ex.Message);
                        //ERR_SSL_CERTIFICATE_DECRYPT_FAILED ---> 1 Par
                        throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SSL_CERTIFICATE_DECRYPT_FAILED
                            .AddPar($"File:{guid} Args{args} Exeption:{ex.Message}"));
                    }
                }
            });
        }

        private void ProcessOpenSslResult()
        {
            /* Check if openssl process give back some errors
               Output from openssl can contains some warning we ingnore it */
            if (!string.IsNullOrEmpty(_Result.ErrorString))
            {
                 _Result.HasError = _Result.ErrorString.ToLower().Contains("error");
				 if (_Result.HasError)
				     _Result.CustomErrorMessage = $"Error: {_Result.ErrorString}\r\nOutput: {_Result.OutputString}";
            }
            if (!string.IsNullOrEmpty(_Result.OutputString) && !_Result.HasError)
            {
                if (_Result.OutputString.ToLower().Contains("rsa key ok"))
                {
                    var start = Result.OutputString.IndexOf("-----", _Result.OutputString.ToLower().IndexOf("rsa key ok"));
					var regBegin =  new Regex("-----BEGIN RSA PRIVATE KEY-----", RegexOptions.RightToLeft);
					var matchBegin = regBegin.Match(_Result.OutputString);
					Result.DecyptedPrivateKey = _Result.OutputString.Substring(start != - 1 ? start : matchBegin.Index);
                }
                else
                {
                    _Result.HasError = true;
 			        _Result.CustomErrorMessage = string.Format("openssl check private key fail: output: {0} error: {1}", _Result.OutputString, !string.IsNullOrEmpty(_Result.ErrorString) ? _Result.ErrorString : "");
                }
            }
        }

        private void diag_process_OutputDataReceived(object sender, DataReceivedEventArgs e) {
            if (!string.IsNullOrEmpty(e.Data))
                _Result.OutputString += e.Data + Environment.NewLine;
        }

        private void diag_process_ErrorDataReceived(object sender, DataReceivedEventArgs e) {
            if (!string.IsNullOrEmpty(e.Data)) {
                _Result.ErrorString += e.Data + Environment.NewLine;
                _Result.HasError = true;
            }
        }

        private void process_OutputDataReceived(object sender, DataReceivedEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.Data))
                _Result.OutputString += (e.Data + Environment.NewLine).Replace(_confWarning, string.Empty);
        }

        private void process_ErrorDataReceived(object sender, DataReceivedEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                _Result.ErrorString += (e.Data + Environment.NewLine).Replace(_confWarning, string.Empty);
                _Result.HasError = true;
            }
        }

        /// <summary>
        /// Returns certificate serial number for aruba host (OpenSsl.Result.DecyptedPrivateKey)
        /// </summary>
        /// <param name="hostedName">hosted name (key + "." + domainName)</param>
        /// <param name="hostedName">ip address (if empty then using hosted name)</param>
        /// <returns>void, but set this.Result property as OpenSslOutput</returns>
        //public async Task GetRemoteCertSerial(string hostedName, string hostIp = "")
        public void GetRemoteCertSerial(string hostedName, string hostIp = "")
        {
            const string Serial = "serial=";
            const string Port = "443";
            var hostArubaIp = hostIp;
            if (string.IsNullOrEmpty(hostArubaIp))
                hostArubaIp = hostedName;

            var args = string.Format(@"/C echo | {0} s_client -showcerts -servername {1} -connect {2}:{3} 2>&1 | {0} x509 -serial -noout", _openSslExePath, hostedName, hostArubaIp, Port);

            // reset previous results
            _Result.HasError = false;
            _Result.ErrorString = string.Empty;
            _Result.OutputString = string.Empty;

            var psi = new ProcessStartInfo("cmd.exe", args)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                RedirectStandardInput = true,
                CreateNoWindow = false,
                UseShellExecute = false,
                ErrorDialog = true
            };

            using (var process = new Process { StartInfo = psi })
            {
                try
                {
                    process.ErrorDataReceived += process_ErrorDataReceived;
                    process.OutputDataReceived += process_OutputDataReceived;
                    process.Start();

                    process.BeginErrorReadLine();
                    process.BeginOutputReadLine();
                    if (!process.WaitForExit(MILLISECONDS_PS_TIMEOUT))
                        process.Kill();

                    #region parse result
                    if (!string.IsNullOrEmpty(_Result.ErrorString))
                        _Result.HasError = _Result.ErrorString.ToLower().Contains("error");

                    if (!string.IsNullOrEmpty(_Result.OutputString) && !_Result.HasError)
                    {
                        if (_Result.OutputString.ToLower().StartsWith(Serial))
                        {
                            var firstLine = _Result.OutputString.Split(new[] { '\r', '\n' }).FirstOrDefault();
                            _Result.DecyptedPrivateKey = firstLine.Substring(Serial.Length);
                            _Result.CustomErrorMessage = string.Empty;
                        }
                        else
                        {
                            _Result.HasError = true;
                            _Result.CustomErrorMessage = string.Format("openssl get certificate fail: domain: {0} ({1}) output: {2} error: {3}", hostedName, hostArubaIp, _Result.OutputString, !string.IsNullOrEmpty(_Result.ErrorString) ? _Result.ErrorString : "");
                        }
                    }
                    #endregion parse result
                    process.Close();
                }
                catch (Exception ex)
                {
                    _Result.HasError = true;
                    _Result.CustomErrorMessage = string.Format("openssl GetRemoteCertSerial() process fail with error: {0}", ex.Message);
                    throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SSL_GET_CERTIFICATE_FAILED
                        .AddPar(
                            string.Format($"openssl GetRemoteCertSerial() Error:{ex.Message} Args{{0}}", args, ex)
                        ));
                }
            }
        }
    }
}