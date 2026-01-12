using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Aruba.Interfaces.Notifications.ScriptGenerator.Entities;
using Aruba.Interfaces.Notifications.ScriptGenerator.Templates;
using NotificationsV2.ScriptGenerator.Helpers;
using DAL = Aruba.Notifications.DAL.Contexts;

namespace Aruba.Interfaces.Notifications.ScriptGenerator.Builders
{
    public sealed class ScriptBuilder
    {
        private readonly ReleaseViewModel _viewModel;
        private readonly StringBuilder _sb;

        public ScriptBuilder(ReleaseViewModel releaseViewModel)
        {
            _sb = new StringBuilder();
            _viewModel = releaseViewModel;
        }

        public void AppendTemplate<TTemplate>() where TTemplate : Base, new()
        {
            var templateToRender = new TTemplate();
            templateToRender.SetViewModel(_viewModel);
            var renderedTemplate = templateToRender.TransformText();
            _sb.AppendLine(renderedTemplate);
        }

        public override string ToString()
        {
            return _sb.ToString();
        }
    }
}
