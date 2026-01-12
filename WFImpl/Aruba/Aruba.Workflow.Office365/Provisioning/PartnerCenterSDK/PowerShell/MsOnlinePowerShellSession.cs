using Aruba.Workflow.Office365.Provisioning.PartnerCenterSDK;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.IO;
using System.Management.Automation.Runspaces;

namespace PartnerCenterSDK.PowerShell
{
    public sealed class MsOnlinePowerShellSession : IDisposable
    {
        private const string msOnlineModulePath32 = @"C:\Windows\SysWOW64\WindowsPowerShell\v1.0\Modules\MSOnline\Microsoft.Online.Administration.Automation.PSModule.dll";
        private const string msOnlineModulePath64 = @"C:\Windows\System32\WindowsPowerShell\v1.0\Modules\MSOnline\Microsoft.Online.Administration.Automation.PSModule.dll";

        /*
         * http://blog.clauskonrad.net/2013/06/powershell-and-c-cant-load-msonline.html
         * Copy the folder MSOnline from (1) –> (2) as seen here
         * 1) C:\Windows\System32\WindowsPowerShell\v1.0\Modules\MSOnline
         * 2) C:\Windows\SysWOW64\WindowsPowerShell\v1.0\Modules\MSOnline
         */

        private readonly bool traceOutput;
        private readonly CustomPSHost host;
        private readonly Runspace runspace;

        public MsOnlinePowerShellSession(GraphApisAuthorization graphAuthService,
                                         bool traceOutput = false)
        {
            this.traceOutput = traceOutput;
            this.host = new CustomPSHost();
            var initialState = InitialSessionState.CreateDefault();
            initialState.ImportPSModule(new[] { "MsOnline" });
            this.runspace = RunspaceFactory.CreateRunspace(host, initialState);
            this.runspace.Open();

            MsOnlineLogin(graphAuthService);
        }

        private static void EnsurePowerShellModulesExist(GraphApisAuthorization graphAuthService)
        {
            var downloadRequiredExMsg =
                "Unable to load PowerShell MSOnline Module or Module not found."
                + "\nMS Online Services Sign-in Assistant download link: https://www.microsoft.com/en-us/download/details.aspx?id=41950"
                + "\nDownload link: http://go.microsoft.com/fwlink/p/?linkid=236297"
                + "\nExpected MSOnline Module Assembly version: 1.0.9031.1.";
            var has32BitModule = File.Exists(msOnlineModulePath32);
            var has64BitModule = File.Exists(msOnlineModulePath64);

            if (!has32BitModule && !has64BitModule)
            {
                throw new InvalidOperationException(downloadRequiredExMsg);
            }

            if (has32BitModule && !has64BitModule)
            {
                throw new InvalidOperationException(
                    string.Format("Missing x64 MSOnline PowerShell Module. Please copy all files from {0} to {1}",
                       Path.GetDirectoryName(msOnlineModulePath32), Path.GetDirectoryName(msOnlineModulePath64)));
            }

            using (var ps = new MsOnlinePowerShellSession(graphAuthService))
            {
                // the above constructor will throw in case of errors
            }
        }

        private void MsOnlineLogin(GraphApisAuthorization authService)
        {
            try
            {
                var token = authService.GetGraphAuth();                                                         
                const string importModule = "import-module MsOnline -ErrorAction Stop";
                var script = string.Format(
                    @"Connect-MsolService -AdGraphAccessToken '{0}' -ErrorAction Stop",
                    token.AccessToken);
                RunScriptAndThrowOnErrors(importModule);
                RunScriptAndThrowOnErrors(script);
            }
            catch (Exception ex)
            {
                throw new MsOnlineConnectException("Error occurred in 'msOnlineModuleLoadPs1Script' powershell script.", ex);
            }
        }

        public void RunScriptAndThrowOnErrors(string script)
        {
            string output;
            if (TryRunScript(script, out output)) return;

            throw new InvalidOperationException(
                "An error occurred while running a PowerShell script. " + output);
        }

        public bool TryRunScript(string script)
        {
            string output;
            return TryRunScript(script, out output);
        }

        public bool TryRunScript(string script, out string output)
        {
            using (var pipeline = runspace.CreatePipeline())
            {
                var cmd = new Command(script, isScript: true);
                pipeline.Commands.Add(cmd);
                pipeline.Commands.Add("out-default");
                pipeline.Invoke();

                var customOutput = ((CustomPSHostUserInterface)(host.UI));
                output = customOutput.Output;
                var hasErrors = customOutput.HasErrors;

                if (traceOutput)
                {
                    if (hasErrors)
                    {
                        Trace.TraceError(output);
                    }
                    else
                    {
                        Trace.WriteLine(output);
                    }
                }
                customOutput.Clear();

                return !hasErrors;
            }
        }

        public MsOnlineObjectResult<T> GetObject<T>(string script)
        {
            var result = new MsOnlineObjectResult<T>();

            using (var pipeline = runspace.CreatePipeline())
            {
                var wrappedScript = string.Format("({0}) | ConvertTo-Json | Write-Output -Verbose", script);
                var cmd = new Command(wrappedScript, isScript: true);

                pipeline.Commands.Add(cmd);
                pipeline.Commands.Add("out-default");
                pipeline.Invoke();

                var customOutput = ((CustomPSHostUserInterface)(host.UI));
                result.Output = customOutput.Output;
                result.HasErrors = customOutput.HasErrors;

                if (traceOutput)
                {
                    if (customOutput.HasErrors)
                    {
                        Trace.TraceError(result.Output);
                    }
                    else
                    {
                        Trace.WriteLine(result.Output);
                    }
                }

                customOutput.Clear();

                if (!string.IsNullOrWhiteSpace(result.Output))
                {
                    try
                    {
                        result.Value = JsonConvert.DeserializeObject<T>(result.Output);
                    }
                    catch (Exception e)
                    {
                        result.Output = string.Format("{0}.\n\n JSON to deserialize: {1}", e.Message, result.Output);
                    }
                }

                try
                {
                    if (pipeline.Error != null)
                    {
                        var reads = pipeline.Error.NonBlockingRead();
                        result.Errors = JsonConvert.SerializeObject(reads);
                    }
                }
                catch
                { }

                return result;
            }
        }

        #region IDisposable Support
        private bool disposedValue = false; // To detect redundant calls
        void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    this.runspace.Dispose();
                }
                disposedValue = true;
            }
        }

        // This code added to correctly implement the disposable pattern.
        public void Dispose()
        {
            Dispose(true);
        }
        #endregion
    }

    public sealed class MsOnlineObjectResult<T>
    {
        public T Value { get; set; }
        public bool HasErrors { get; set; }
        public string Output { get; set; }
        public string Errors { get; set; }

        public string GetFullString()
        {
            return string.Concat(this.Output, Environment.NewLine, this.Errors);
        }
    }
}
