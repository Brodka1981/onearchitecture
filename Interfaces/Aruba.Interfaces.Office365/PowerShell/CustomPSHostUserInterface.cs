using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Management.Automation;
using System.Management.Automation.Host;
using System.Text;

namespace Aruba.Interfaces.Office365.PowerShell
{
    internal class CustomPSHostUserInterface 
        : PSHostUserInterface
    {
        private StringBuilder sb;

        public CustomPSHostUserInterface()
        {
            sb = new StringBuilder();
        }

        public bool HasErrors { get; private set; }

        public string Output
        {
            get
            {
                return sb.ToString();
            }
        }

        public void Clear()
        {
            HasErrors = false;
            this.sb.Clear();
        }

        public override void Write(ConsoleColor foregroundColor, ConsoleColor backgroundColor, string value)
        {
            sb.Append(value);
        }

        public override void Write(string value)
        {
            sb.Append(value);
        }

        public override void WriteDebugLine(string message)
        {
            sb.AppendLine("DEBUG: " + message);
        }

        public override void WriteErrorLine(string value)
        {
            HasErrors = true;
            sb.AppendLine("ERROR: " + value);
        }

        public override void WriteLine(string value)
        {
            sb.AppendLine(value);
        }

        public override void WriteVerboseLine(string message)
        {
            sb.AppendLine("VERBOSE: " + message);
        }

        public override void WriteWarningLine(string message)
        {
            sb.AppendLine("WARNING: " + message);
        }

        public override void WriteProgress(long sourceId, ProgressRecord record)
        {
            return;
        }

        public override Dictionary<string, PSObject> Prompt(string caption, string message, Collection<FieldDescription> descriptions)
        {
            throw new NotImplementedException();
        }

        public override int PromptForChoice(string caption, string message, Collection<ChoiceDescription> choices, int defaultChoice)
        {
            throw new NotImplementedException();
        }

        public override PSCredential PromptForCredential(string caption, string message, string userName, string targetName, PSCredentialTypes allowedCredentialTypes, PSCredentialUIOptions options)
        {
            throw new NotImplementedException();
        }

        public override PSCredential PromptForCredential(string caption, string message, string userName, string targetName)
        {
            throw new NotImplementedException();
        }

        public override PSHostRawUserInterface RawUI
        {
            get { return null; }
        }

        public override string ReadLine()
        {
            throw new NotImplementedException();
        }

        public override System.Security.SecureString ReadLineAsSecureString()
        {
            throw new NotImplementedException();
        }

    }
}
