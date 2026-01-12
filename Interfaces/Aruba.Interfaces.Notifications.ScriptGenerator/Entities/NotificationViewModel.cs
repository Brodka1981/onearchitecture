using System.Collections.Generic;

namespace Aruba.Interfaces.Notifications.ScriptGenerator.Entities
{
    public sealed class NotificationViewModel
    {
        List<NotificationTemplateViewModel> _templates;

        public string Description { get; set; }
        public int Priority { get; set; }
        public int? QueueID { get; set; }
        public int MaxRetries { get; set; }
        public int CertificationTypeID { get; set; }
        public ServiceTypeViewModel ServiceType { get; set; }
        public NotificationTypeViewModel NotificationType { get; set; }
        public IEnumerable<NotificationSenderViewModel> Senders { get; set; }
        public IEnumerable<ParameterViewModel> Parameters { get; set; }
        public NotificationTemplateViewModel CurrentTemplate { get; private set; }

        public NotificationViewModel()
        {
            _templates = new List<NotificationTemplateViewModel>();
        }

        public void AddTemplate(NotificationTemplateViewModel template) => _templates.Add(template);

        public IEnumerable<NotificationTemplateViewModel> EnumerateTemplates()
        {
            foreach (var t in _templates)
            {
                CurrentTemplate = t;
                yield return t;
            }
            CurrentTemplate = null;
        }
    }
}
