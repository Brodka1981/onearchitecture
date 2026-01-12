using NotificationsV2.ScriptGenerator.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationsV2.ScriptGenerator.Builders
{
    public class Globals
    {
        public static void Initialize(StringBuilder builder)
        {
            Logger.Info("Initialize script");
            builder.AppendTemplate("Initialize.sql", DateTime.Now);
        }


        public static void Finalize(StringBuilder builder)
        {
            Logger.Info("Finalize script");
            builder.AppendTemplate("Finalize.sql");
        }


        public static void DeclareVariables(StringBuilder builder, string userName)
        {
            Logger.Info("01 Declare Global Variables\nUsername: '{0}'", userName);
            builder.AppendTemplate("01_Globals_DeclareVariables.sql", userName);
        }
    }
}
