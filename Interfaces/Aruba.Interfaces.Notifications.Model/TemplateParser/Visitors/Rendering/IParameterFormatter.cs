using Aruba.Business.Notifications.Model.Enums;
using System;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Rendering
{
    public interface IParameterFormatter
    {
        string FormatParameter(ParameterTypes parameterType, object parameterValue, string fmt);
    }
}
