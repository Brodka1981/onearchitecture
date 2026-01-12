using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Interfaces.Notifications.ScriptGenerator.Entities
{
    public sealed class ReleaseViewModel
    {
        List<NotificationViewModel> _notifications;
        HashSet<ResourceViewModel> _resources;
        HashSet<SnippetViewModel> _snippets;

        public string Name { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
        public string ExternalUrl { get; set; }
        public int ScriptVersion { get; set; }
        public string ReleaseCreatorUserName { get; set; }
        public string UserName => $"Release: \"{Name}\"";

        public IEnumerable<ResourceViewModel> Resources => _resources;
        public IEnumerable<SnippetViewModel> Snippets => _snippets;
        public NotificationViewModel CurrentNotification { get; private set; }

        public ReleaseViewModel()
        {
            _notifications = new List<NotificationViewModel>();
            _resources = new HashSet<ResourceViewModel>();
            _snippets = new HashSet<SnippetViewModel>();
        }

        public string GetFormattedDateTimeNow() => DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

        public void AddNotification(NotificationViewModel notificationViewModel) => _notifications.Add(notificationViewModel);

        public void AddResouceIfNotAlreadyAdded(ResourceViewModel resourceViewModel) => _resources.Add(resourceViewModel);

        public void AddSnippetIfNotAlreadyAdded(SnippetViewModel snippetViewModel) => _snippets.Add(snippetViewModel);

        /// <summary>
        /// Cicla su tutte le notifiche e imposta la property CurrentNotification alla notifica corrente.
        /// </summary>
        public IEnumerable<NotificationViewModel> EnumerateNotifications()
        {
            foreach (var n in _notifications)
            {
                CurrentNotification = n;
                yield return n;
            }
            CurrentNotification = null;
        }

        public IEnumerable<ServiceTypeViewModel> GetUniqueServiceTypes() => _notifications.Select(n => n.ServiceType).Distinct();

        public IEnumerable<NotificationTypeViewModel> GetUniqueNotificationTypes() => _notifications.Select(n => n.NotificationType).Distinct();

        public IEnumerable<MasterTemplateViewModel> GetUniqueMasterTemplates() =>
            _notifications.SelectMany(n => n.EnumerateTemplates()).Select(nt => nt.MasterTemplate).Where(mt => mt != null).Distinct();
    }
}
