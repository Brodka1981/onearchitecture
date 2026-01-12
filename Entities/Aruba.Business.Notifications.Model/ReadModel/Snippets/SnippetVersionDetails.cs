namespace Aruba.Business.Notifications.Model.ReadModel
{
    public sealed class SnippetVersionDetails : SnippetVersion
    {
        public string Snippet { get; set; }
        public int Parameters { get; set; }
    }
}
