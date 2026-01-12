using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace NotificationsV2.ScriptGenerator.Helpers
{
    public class ResourceHelper
    {
        private static Assembly _executingAssembly;
        public static Assembly ExecutingAssembly
        {
            get
            {
                if (_executingAssembly == null)
                    _executingAssembly = Assembly.GetExecutingAssembly();
                return _executingAssembly;
            }
        }


        public static string GetTemplate(string templateName)
        {
            using (var stream = ExecutingAssembly.GetManifestResourceStream(string.Format("NotificationsV2.ScriptGenerator.Templates.{0}", templateName)))
            {
                using (var sr = new StreamReader(stream))
                {
                    return sr.ReadToEnd();
                }
            }
        }
    }
}
