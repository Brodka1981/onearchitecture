namespace NotificationsV2.ScriptGenerator.Helpers
{
    public interface ILogger
    {
        void Error(string message, params object[] arg);
        void Info(string message, params object[] arg);
    }
}