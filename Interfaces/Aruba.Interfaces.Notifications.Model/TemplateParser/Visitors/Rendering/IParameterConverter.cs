using Aruba.Business.Notifications.Model.Enums;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Rendering
{
    public interface IParameterConverter
    {
        object ConvertTo(ParameterTypes parameterType, string parameterValue);
    }
}
