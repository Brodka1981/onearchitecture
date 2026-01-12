using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportCompanyConsole.Helpers
{
    public static class Logger
    {
        static string str = Configurations.LogPath;
        static string FilenameImportService { get { return str + "\\ImportUser" + DateTime.Now.ToString("yyyyMMdd") + ".log"; } }

        public static void Write(string value)
        {
            try
            {
                var sw = new StreamWriter(FilenameImportService, true);
                sw.WriteLine(DateTime.Now.ToString("HH:mm:ss") + " - " + value);
                sw.WriteLine("*************************************************");
                sw.WriteLine(String.Empty);
                sw.Close();
                sw.Dispose();
            }
            catch
            { }
        }

        public static void Write(Exception exception)
        {
            try
            {
                Write(String.Format("message: {0} \n stacktrace: {1} \n innerexception: {2} ", exception.Message, exception.StackTrace, exception.InnerException != null ? exception.InnerException.Message : "NULL"));
            }
            catch
            { }

        }

        public static void Write(string description, Exception exception)
        {
            try
            {
                var value = String.Empty;

                if (exception == null)
                {
                    value = String.Format("description: {0}", description);
                }
                else
                {
                    value = String.Format("description: {3} \n message: {0} \n stacktrace: {1} \n innerexception: {2} ", exception.Message, exception.StackTrace, exception.InnerException != null ? exception.InnerException.Message : "NULL", description);
                }

                var sw = new StreamWriter(FilenameImportService, true);
                sw.WriteLine(DateTime.Now.ToString("HH:mm:ss") + " - " + value);
                sw.WriteLine("*************************************************");
                sw.WriteLine(String.Empty);
                sw.Close();
                sw.Dispose();
            }
            catch
            { }
        }

    }
}
