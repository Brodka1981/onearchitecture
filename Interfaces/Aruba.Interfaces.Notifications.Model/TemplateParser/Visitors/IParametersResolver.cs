using Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors
{
    public interface IParametersResolver
    {
        bool TryGetParameterByName(string parameterName, out NotificationParameter parameter);
    }
}
