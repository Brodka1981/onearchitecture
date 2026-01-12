using Aruba.Interfaces.Notifications.ScriptGenerator.Entities;

namespace Aruba.Interfaces.Notifications.ScriptGenerator.Templates
{
    public partial class Base
    {
        public ReleaseViewModel ViewModel { get; private set; }

        public void SetViewModel(ReleaseViewModel viewModel)
        {
            this.ViewModel = viewModel;
        }

        protected static string UnicodeData(string s)
        {
            if (s == null || string.Equals(s,"NULL"))
                return "NULL";
            return "N" + s;
        }
        protected static string SQL(string s)
        {
            if (s == null)
                return "NULL";

            return "'" + s.Replace("'", "''") + "'";
        }

        protected static string SQL(bool b)
        {
            return b ? "1" : "0";
        }
    }
}
