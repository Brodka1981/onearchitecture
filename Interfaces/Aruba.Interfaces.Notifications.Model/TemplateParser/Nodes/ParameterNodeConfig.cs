namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes
{
    public sealed class ParameterNodeConfig
    {
        public string Name { get; }
        public string FormatPattern { get; }
        public bool ToBeEncoded { get; }

        public ParameterNodeConfig(string name, string formatPattern, bool toBeEncoded)
        {
            Name = name;
            FormatPattern = formatPattern;
            ToBeEncoded = toBeEncoded;
        }
    }
}
