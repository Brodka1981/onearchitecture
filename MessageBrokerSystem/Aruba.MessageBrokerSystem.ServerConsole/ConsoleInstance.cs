using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.MessageBrokerSystem.ServerConsole
{
    public static class ConsoleInstance
    {
        //public static Mutex _mutex;

        //public static string ConsoleId { get; set; }
        //private static string MutexConsoleId
        //{
        //    get
        //    {
        //        return string.Format("Aruba.MessageBrokerSystem.ServerConsole_{0}", ConsoleId);
        //    }
        //}

            // modifica per forzatura build
        public static string MachineName { get; private set; }
        public static string OSVersion { get; private set; }
        public static decimal MemoryByte { get; private set; }
        public static decimal MemoryKB
        { 
            get
            {
                return MemoryByte / 1024;
            }
        }
        public static decimal MemoryMB
        { 
            get
            {
                return MemoryKB / 1024;
            }
        }
        public static decimal MemoryGB
        { 
            get
            {
                return MemoryMB / 1024;
            }
        }
        public static int ProcessorCount { get; private set; }

        //public static bool IsSingleConsoleIdInstance { get; private set; }

        static ConsoleInstance()
        {   
            //ConsoleId = ConfigurationManager.AppSettings.Get("ConsoleId").ToStringEx("1");
            MachineName = System.Environment.MachineName;
            OSVersion = System.Environment.OSVersion.ToString();
            ProcessorCount = System.Environment.ProcessorCount;

            try
            {
                var c = new Microsoft.VisualBasic.Devices.ComputerInfo();
                MemoryByte = c.TotalPhysicalMemory;
            }
            catch { }

            //Mutex mutex;
            //if (Mutex.TryOpenExisting(MutexConsoleId, out mutex))
            //{
            //    IsSingleConsoleIdInstance = false;
            //}
            //else
            //{
            //    _mutex = new Mutex(true, MutexConsoleId);
            //    IsSingleConsoleIdInstance = true;
            //}
        }

        //public static void CloseMutex()
        //{
        //    if (_mutex != null)
        //        _mutex.Close();
        //}

        
    }
}
