namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Parsing
{
    public interface IParser
    {
        void Parse(ParsingContext context,
            ref string textBlock);
    }
}
