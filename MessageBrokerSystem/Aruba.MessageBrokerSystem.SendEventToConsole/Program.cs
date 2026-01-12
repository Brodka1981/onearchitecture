using System;
using System.IO;
using System.IO.Pipes;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using System.Configuration;
using System.Threading;
using System.Text;
using System.Management;
using System.Text.RegularExpressions;

namespace Aruba.MessageBrokerSystem.SendEventToConsole
{
    class Program
    {
        static int PipeConnectTimeoutSec
        {
            get
            {
                return ConfigurationManager.AppSettings["PipeConnectTimeoutSec"].ToInt(3);
            }
        }
        static int PipeConnectTimeoutMilliSec
        {
            get
            {
                return PipeConnectTimeoutSec * 1000;
            }
        }

        static int? _waitForProgramExitTimeoutSec = null;
        static int WaitForProgramExitTimeoutSec
        {
            get
            {
                if (!_waitForProgramExitTimeoutSec.HasValue)
                    _waitForProgramExitTimeoutSec = ConfigurationManager.AppSettings["WaitForProgramExitTimeoutSec"].ToInt(30);
                return _waitForProgramExitTimeoutSec.Value;
            }
            set
            {
                _waitForProgramExitTimeoutSec = value;
            }
        }
        static int WaitForProgramExitTimeoutMilliSec
        {
            get
            {
                return WaitForProgramExitTimeoutSec * 1000;
            }
        }

        static List<Thread> ThreadsSendMessageToPipes = new List<Thread>();

        static object _lockObj = new object();

        static void Main(string[] args)
        {
            string consoleName = "";
            string consoleIdPar = "";
            List<string> consoleIds = new List<string>();
            string message = "";
            string option = "";

            Console.WriteLine("");
            Console.WriteLine("********** CONSOLE TERMINATOR **********");
            Console.WriteLine("");
            Console.WriteLine("Parameters: {0}", string.Join(" ", args));
            Console.WriteLine("");

            try
            {   
                if (args.Length >= 3)
                {
                    consoleName = args[0];
                    consoleIdPar = args[1];
                    message = args[2];

                    if (args.Length >= 4)
                        option = args[3];

                    if (args.Length >= 5)
                    {
                        var parInt = args[4].ToIntNull();
                        if (parInt.HasValue)
                            WaitForProgramExitTimeoutSec = parInt.Value;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid Parameters (use <ConsoleName> <ConsoleId> <Message> <Option> <TimeOut>");
                    Console.WriteLine("");
                    return;
                }

                consoleIds = consoleIdPar.ToListString(',').Distinct().ToList();

                foreach (var consoleId in consoleIds)
                {
                    if (!string.IsNullOrWhiteSpace(consoleId) && consoleId.Trim() != "0")
                    {
                        var threadSendMessageToPipe = new Thread(() => SendMessageToPipeWorker(consoleName, consoleId, message, option.Equals("ALL", StringComparison.InvariantCultureIgnoreCase)));
                        threadSendMessageToPipe.Start();

                        ThreadsSendMessageToPipes.Add(threadSendMessageToPipe);
                    }
                }

                ThreadsSendMessageToPipes.ForEach(x => x.Join());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: {0}", ex.ToString());
                Console.WriteLine("");
            }

            Console.WriteLine("");
            Console.WriteLine("****************************************");
            Console.WriteLine("");
            Environment.Exit(0);
        }

        static void SendMessageToPipeWorker(string consoleName, string consoleId, string message, bool allInstance)
        {
            StringBuilder sbConsole = new StringBuilder();
            var pipeName = string.Format("{0}-{1}", consoleName, consoleId);
            
            try
            {
                bool pipeExist = true;

                while (pipeExist)
                {
                    int? processId = null;

                    using (var pipeClient = new NamedPipeClientStream(".", pipeName, PipeDirection.InOut, PipeOptions.None))
                    {
                        // CONNECT TO PIPE
                        sbConsole.AppendLine(string.Format("Pipe: {0} - Connecting...", pipeName));
                        try
                        {
                            pipeClient.Connect(PipeConnectTimeoutMilliSec);
                            sbConsole.AppendLine(string.Format("Pipe: {0} - Connected", pipeName));
                            pipeExist = true;
                        }
                        catch
                        {
                            sbConsole.AppendLine(string.Format("Pipe: {0} does not exist", pipeName));
                            sbConsole.AppendLine(string.Format(""));
                            pipeExist = false;
                        }

                        // SEND MESSAGE
                        if (pipeExist)
                        {
                            StreamWriter streamWriter = new StreamWriter(pipeClient) { AutoFlush = true };
                            StreamReader streamReader = new StreamReader(pipeClient);

                            sbConsole.AppendLine(string.Format("Pipe: {0} - Send: {1}", pipeName, message));
                            streamWriter.WriteLine(message);
                            pipeClient.WaitForPipeDrain();

                            //var response = streamReader.ReadLine();
                            //processId = response.ToIntNull();

                            var buffer = new char[255];
                            var response = streamReader.Read(buffer, 0, buffer.Length);
                            var bufferStr = new string(buffer).RemoveCharInString("\0").RemoveCharInString("\r").RemoveCharInString("\n").Trim();
                            processId = bufferStr.ToIntNull();

                            sbConsole.AppendLine(string.Format("Pipe: {0} - Process: {1}", pipeName, processId));
                        }

                        // IF MESSAGE = CLOSE WAIT FOR CLOSING WITH TIMEOUT OTHERWISE KILL
                        if (message.Equals("Close", StringComparison.InvariantCultureIgnoreCase))
                        {
                            // IF NOT PROCESSID TRY TO FIND PROCESS
                            if (!processId.HasValue)
                            {
                                processId = GetProcessIdByNamePar(consoleName, consoleId);
                                if (processId.HasValue)
                                    sbConsole.AppendLine(string.Format("Pipe: {0} - Found Process: {1}", pipeName, processId));
                            }

                            if (processId.HasValue)
                            {
                                Process process = null;
                                try
                                {
                                    process = Process.GetProcessById(processId.Value);
                                }
                                catch
                                { }

                                if (process != null)
                                {
                                    sbConsole.AppendLine(string.Format("Pipe: {0} - Wait for exit process: {1} timeout: {2}", pipeName, processId, WaitForProgramExitTimeoutSec));
                                    process.WaitForExit(WaitForProgramExitTimeoutMilliSec);
                                    if (!process.HasExited)
                                    {
                                        process.Kill();
                                        sbConsole.AppendLine(string.Format("Pipe: {0} - Process: {1} hard killed!!!", pipeName, processId));
                                    }
                                    else
                                    {
                                        sbConsole.AppendLine(string.Format("Pipe: {0} - Process: {1} soft terminated", pipeName, processId));
                                    }
                                }
                            }
                        }

                        sbConsole.AppendLine(string.Format(""));
                    }

                    if (!allInstance)
                        break;
                }
            }
            catch (Exception ex)
            {
                sbConsole.AppendLine(string.Format("Error sending message to pipe: {0} message: {1}", pipeName, message));
                sbConsole.AppendLine(string.Format("Error: {0}", ex.ToString()));
                sbConsole.AppendLine(string.Format(""));
            }
            finally
            {
                lock (_lockObj)
                {
                    Console.WriteLine(sbConsole.ToString());
                }
            }
        }

        static int? GetProcessIdByNamePar(string consoleName, string consoleId)
        {
            int? processId = null;
            try
            {
                string exeName = string.Format("{0}.exe", consoleName);
                string commandLine = "";
                string requiredCommandLine = string.Format("{0} {1}", exeName, consoleId);
                
                using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(string.Format("SELECT * FROM Win32_Process where Name = '{0}'", exeName)))
                {
                    foreach (ManagementObject managementObject in managementObjectSearcher.Get())
                    {
                        commandLine = managementObject["CommandLine"].ToStringEx().ReplaceDoubleSpaces();
                        processId = managementObject["ProcessId"].ToIntNull();
                        if (MatchRequiredCommandLine(commandLine, requiredCommandLine))
                            break;
                        else
                        {
                            commandLine = "";
                            processId = null;
                        }
                    }
                }
            }
            catch
            { }
            return processId;
        }

        static bool MatchRequiredCommandLine(string commandLine, string requiredCommandLine)
        {
            if (commandLine.IndexOf(requiredCommandLine, StringComparison.InvariantCultureIgnoreCase) == 0)
            {
                if (commandLine.Length > requiredCommandLine.Length)
                {
                    if (commandLine.Substring(requiredCommandLine.Length, 1) != " ")
                        return false;
                }
                return true;
            }
            else
            {
                return false;
            }
        }
        
    }
}
