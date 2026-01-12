namespace Aruba.Business.Entities.Mapping
{
    public abstract class BaseMapper
    {
        protected virtual string GetUnknownedMessage(string method, string value) { return string.Empty; }
    }
}
