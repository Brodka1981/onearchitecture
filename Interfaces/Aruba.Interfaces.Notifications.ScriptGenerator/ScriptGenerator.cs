using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.Notifications.ScriptGenerator.Builders;
using Aruba.Interfaces.Notifications.ScriptGenerator.Entities;
using Aruba.Notifications.DAL;
using NotificationsV2.ScriptGenerator.Helpers;
using DAL = Aruba.Notifications.DAL.Contexts;
using TEMPLATES = Aruba.Interfaces.Notifications.ScriptGenerator.Templates;

namespace Aruba.Interfaces.Notifications.ScriptGenerator
{
    public sealed class ScriptGenerator
    {
        ILogger _logger;
        string _releaseName;
        ReleaseViewModel _releaseViewModel;
        ScriptBuilder _builder;
        ArubaNotificationsFullDAL _dal;

        public ScriptGenerator(string releaseName)
        {
            if (string.IsNullOrWhiteSpace(releaseName))
                throw new ArgumentNullException(nameof(releaseName));

            _releaseName = releaseName;
            _dal = new ArubaNotificationsFullDAL();
        }

        public ScriptGenerator(ReleaseViewModel releaseViewModel)
        {
            _releaseViewModel = releaseViewModel;
            _releaseName = releaseViewModel.Name;
            _dal = new ArubaNotificationsFullDAL();
        }

        private static void AddResources(ReleaseViewModel releaseViewModel, DAL.ArubaNotificationsEntities dal, IEnumerable<string> resNames)
        {
            foreach (var resInfo in resNames.Select(rn => new { Name = rn, Resource = dal.Resources.SingleOrDefault(r => r.ResourceName == rn) }))
            {
                if (resInfo.Resource == null)
                    throw new ViewModelCreationException($"Cannot find the Resource '{resInfo.Name}'");

                var resourceViewModel = resInfo.Resource.ToViewModel();
                releaseViewModel.AddResouceIfNotAlreadyAdded(resourceViewModel);
            }
        }

        private static void AddSnippets(ReleaseViewModel releaseViewModel, DAL.ArubaNotificationsEntities dal, IEnumerable<string> snpNames)
        {
            foreach (var snpInfo in snpNames.Select(sn => new { Name = sn, Snippet = dal.Snippets.SingleOrDefault(s => s.SnippetName == sn) }))
            {
                if (snpInfo.Snippet == null)
                    throw new ViewModelCreationException($"Cannot find the Snippet '{snpInfo.Name}'");
                if (snpInfo.Snippet.Deleted)
                    throw new ViewModelCreationException($"Snippet '{snpInfo.Name}' is deleted");

                var snippetViewModel = snpInfo.Snippet.ToViewModel();
                releaseViewModel.AddSnippetIfNotAlreadyAdded(snippetViewModel);
            }
        }

        private ReleaseViewModel CreateViewModel()
        {
            var release = _dal.Context.Releases.SingleOrDefault(r => r.ReleaseName == _releaseName);
            if (release == null)
                throw new ViewModelCreationException($"Cannot find the Release '{_releaseName}'");

            var releaseViewModel = release.ToViewModel();

            var releaseNotifications = release.ReleaseNotifications.GroupBy(n => n.ServiceTypeCode).ToList();

            foreach (var group in releaseNotifications)
            {
                var serviceType = _dal.Context.ServiceTypes.SingleOrDefault(s => s.ServiceTypeCode == group.Key);
                if (serviceType == null)
                    throw new ViewModelCreationException($"Cannot find the ServiceType '{group.Key}'");

                foreach (var releaseNotification in group)
                {
                    var notificationType = _dal.Context.NotificationTypes.SingleOrDefault(n => n.NotificationTypeCode == releaseNotification.NotificationTypeCode);
                    if (notificationType == null)
                        throw new ViewModelCreationException($"Cannot find the NotificationType '{releaseNotification.NotificationTypeCode}'");

                    var notification = _dal.Context.Notifications.SingleOrDefault(n => n.ServiceTypeID == serviceType.ServiceTypeID && n.NotificationTypeID == notificationType.NotificationTypeID);
                    if (notification == null)
                        throw new ViewModelCreationException($"Cannot find the Notification '{releaseNotification.ServiceTypeCode}' - '{releaseNotification.NotificationTypeCode}'");

                    var notificationViewModel = notification.ToViewModel(serviceType, notificationType);

                    foreach (var notificationTemplate in notification.NotificationTemplates.Where(t => t.StatusID != (int)Entities.TemplateStatuses.Deleted))
                    {
                        var notificationTemplateViewModel = notificationTemplate.ToViewModel();

                        //Controllo che il template non stia usando parametri inesistenti
                        foreach (var up in notificationTemplateViewModel.UsedParameters)
                        {
                            if (!notificationViewModel.Parameters.Contains(up))
                                throw new ViewModelCreationException($"Cannot find the Parameter '{up.Name}'. " +
                                    $"NotificationID: {notification.NotificationID} " +
                                    $"LanguageID: {notificationTemplate.LanguageID} " +
                                    $"ChannelID: {notificationTemplate.ChannelID}");
                        }

                        if (notificationTemplate.MasterTemplateID.HasValue)
                        {
                            var masterTemplate = notificationTemplate.MasterTemplate;
                            if (masterTemplate.StatusID == (int)Entities.TemplateStatuses.Deleted)
                                throw new ViewModelCreationException($"MasterTemplate '{masterTemplate.MasterTemplateName}' is in 'Deleted' status");

                            var masterTemplateViewModel = masterTemplate.ToViewModel();
                            notificationTemplateViewModel.MasterTemplate = masterTemplateViewModel;

                            AddResources(releaseViewModel, _dal.Context, masterTemplate.MasterTemplateUsedResources.Select(r => r.ResourceName));
                            AddSnippets(releaseViewModel, _dal.Context, masterTemplate.MasterTemplateUsedSnippets.Select(s => s.SnippetName));
                        }

                        //Get used resources and snippets
                        AddResources(releaseViewModel, _dal.Context, notificationTemplate.UsedResources.Select(r => r.ResourceName));
                        AddSnippets(releaseViewModel, _dal.Context, notificationTemplate.UsedSnippets.Select(s => s.SnippetName));

                        notificationViewModel.AddTemplate(notificationTemplateViewModel);
                    }

                    releaseViewModel.AddNotification(notificationViewModel);
                }
            }
            return releaseViewModel;
        }

        public CreateScriptsResult CreateScripts()
        {
            var result = new CreateScriptsResult();
            _logger = new ResultObjectLogger(result);

            if (_releaseViewModel == null)
            {
                try
                {
                    _releaseViewModel = CreateViewModel();
                }
                catch (ViewModelCreationException err)
                {
                    _logger.Error(err.Message);
                    result.SetResult(success: false);
                    return result;
                }
            }

            _builder = new ScriptBuilder(_releaseViewModel);

            _logger.Info("*********************************************");
            _logger.Info("*  ReleaseName: {0}", _releaseViewModel.Name);
            _logger.Info("*");
            _logger.Info("*  ScriptVersion: {0}", _releaseViewModel.ScriptVersion);
            _logger.Info("*");
            _logger.Info("*********************************************\n\n\n");



            //Use DB and begin transaction and try
            Initialize();

            //01 Declare Global Variables
            DeclareVariables();

            AppendResouces();
            AppendSnippets();

            //02 ServiceTypes
            AppendServiceTypes();

            //03 NotificationTypes
            AppendNotificationTypes();

            AppendMasterTemplatesWithResourcesAndSnippets();

            foreach (var notification in _releaseViewModel.EnumerateNotifications())
            {
                _logger.Info("*********************************************");
                _logger.Info("*  ServiceType: {0}", notification.ServiceType.Code);
                _logger.Info("*********************************************\n\n\n");

                AppendNotification();

                //05 NotificationSenders
                AppendNotificationSenders();

                //06 Parameters
                AppendParameters();

                AppendNotificationTemplates();

                _logger.Info("\n\n\n");
            }

            //09 Release
            AppendRelease();


            //Commit or rollback if catch exception
            Finalizing();

            //Update Release record
            var release = _dal.Context.Releases.SingleOrDefault(r => r.ReleaseName == _releaseName);
            if (release != null)
            {
                release.ScriptVersion = _releaseViewModel.ScriptVersion;
                _dal.Context.SaveChanges();
            }

            result.SetResult(success: true, generatedScript: _builder.ToString());
            return result;
        }

        private void Initialize()
        {
            _logger.Info("Initialize script");
            _builder.AppendTemplate<TEMPLATES.Initialize>();
        }

        private void Finalizing()
        {
            _logger.Info("Finalize script");
            _builder.AppendTemplate<TEMPLATES.Finalize>();
        }

        private void DeclareVariables()
        {
            _logger.Info("01 Declare Global Variables\nUsername: '{0}'\nScriptVersion: {1}",
            _releaseViewModel.UserName, _releaseViewModel.ScriptVersion);
            _builder.AppendTemplate<TEMPLATES.T01_Globals_DeclareVariables>();
        }

        private void AppendServiceTypes()
        {
            _logger.Info("#02_ServiceTypes# '{0}'", string.Join(", ", _releaseViewModel.GetUniqueServiceTypes().Select(s => s.Code)));
            _builder.AppendTemplate<TEMPLATES.T02_ServiceTypes>();
        }

        private void AppendNotificationTypes()
        {
            _logger.Info("#03_NotificationTypes# '{0}'", string.Join(", ", _releaseViewModel.GetUniqueNotificationTypes().Select(nt => nt.Code)));
            _builder.AppendTemplate<TEMPLATES.T03_NotificationTypes>();
        }

        private void AppendNotification()
        {
            _logger.Info("#04_Notification# ST: '{0}' - NT: '{1}'",
            _releaseViewModel.CurrentNotification.ServiceType.Code,
            _releaseViewModel.CurrentNotification.NotificationType.Code);
            _builder.AppendTemplate<TEMPLATES.T04_Notification>();
        }

        private void AppendNotificationSenders()
        {
            foreach (var sender in _releaseViewModel.CurrentNotification.Senders)
            {
                _logger.Info("#05_NotificationSender# ST: '{0}' - NT: '{1}' - ProviderType: {2}",
                _releaseViewModel.CurrentNotification.ServiceType.Code,
                _releaseViewModel.CurrentNotification.NotificationType.Code,
                sender.ProviderTypeID);
            }
            _builder.AppendTemplate<TEMPLATES.T05_NotificationSender>();
        }

        private void AppendParameters()
        {
            foreach (var p in _releaseViewModel.CurrentNotification.Parameters)
            {
                _logger.Info("#06_Parameter# ST: '{0}' - NT: '{1}' - Parameter: '{2}'",
                _releaseViewModel.CurrentNotification.ServiceType.Code,
                _releaseViewModel.CurrentNotification.NotificationType.Code,
                p.Name);
            }
            _builder.AppendTemplate<TEMPLATES.T06_Parameters>();
            _builder.AppendTemplate<TEMPLATES.T06b_DeleteUnusedParameters>();
        }

        private void AppendMasterTemplatesWithResourcesAndSnippets()
        {
            foreach (var masterTemplate in _releaseViewModel.GetUniqueMasterTemplates())
            {
                _logger.Info($"#10_MasterTemplate# '{masterTemplate.Name}'");

                _logger.Info("10b_DeleteMasterTemplateUsedResources");
                if (masterTemplate.Resources.Any())
                    _logger.Info("10c_InsertMasterTemplateUsedResource: {0}", string.Join(", ", masterTemplate.Resources.Select(r => r.Name)));

                _logger.Info("10d_DeleteMasterTemplateUsedSnippets");
                if (masterTemplate.Snippets.Any())
                    _logger.Info("10e_InsertMasterTemplateUsedSnippet: {0}", string.Join(", ", masterTemplate.Snippets.Select(s => $"{s.Name} Parameters: {s.Parameters}")));

            }
            _builder.AppendTemplate<TEMPLATES.T10_MasterTemplates>();
        }

        private void AppendNotificationTemplates()
        {
            foreach (var template in _releaseViewModel.CurrentNotification.EnumerateTemplates())
            {
                //Template
                _logger.Info("#07_NotificationTemplate# ST: '{0}' - NT: '{1}' - Language: {2} - Channel: {3}",
                    _releaseViewModel.CurrentNotification.ServiceType.Code,
                    _releaseViewModel.CurrentNotification.NotificationType.Code,
                    template.LanguageID,
                    template.ChannelID);
                _builder.AppendTemplate<TEMPLATES.T07_NotificationTemplate>();

                //Attachment: delete Attachments variable
                _logger.Info("07b_DeleteAttachmentsVariable");
                _builder.AppendTemplate<TEMPLATES.T07b_DeleteAttachmentsVariable>();

                //Add Attachments to variable
                _logger.Info("07c_AddAttachmentsToVariable: {0}",
                    string.Join(", ", _releaseViewModel.CurrentNotification.CurrentTemplate.Attachments.Select(a => a.Path)));
                _builder.AppendTemplate<TEMPLATES.T07c_AddAttachmentsToVariable>();

                //Apply Attachments from variable
                _logger.Info("07d_ApplyAttachments");
                _builder.AppendTemplate<TEMPLATES.T07d_ApplyAttachments>();

                //UsedParameters: delete
                _logger.Info("07e_DeleteUsedParameters");
                _builder.AppendTemplate<TEMPLATES.T07e_DeleteUsedParameters>();

                //UsedParameters: insert
                _logger.Info("07f_InsertUsedParameters: {0}",
                    string.Join(", ", _releaseViewModel.CurrentNotification.CurrentTemplate.UsedParameters.Select(up => up.Name)));
                _builder.AppendTemplate<TEMPLATES.T07f_InsertUsedParameters>();

                //UsedResources: delete
                _logger.Info("07g_DeleteUsedResources");
                _builder.AppendTemplate<TEMPLATES.T07g_DeleteUsedResources>();

                //UsedResources: insert
                _logger.Info("07h_InsertUsedResources: {0}",
                    string.Join(", ", _releaseViewModel.CurrentNotification.CurrentTemplate.UsedResources.Select(ur => ur.Name)));
                _builder.AppendTemplate<TEMPLATES.T07h_InsertUsedResources>();

                //UsedSnippets: delete
                _logger.Info("11_DeleteUsedSnippets");
                _builder.AppendTemplate<TEMPLATES.T11_DeleteUsedSnippets>();

                //UsedSnippets: insert
                _logger.Info("11b_InsertUsedSnippet: {0}",
                    string.Join(", ", _releaseViewModel.CurrentNotification.CurrentTemplate.UsedSnippets.Select(us => $"{us.Name} Parameters: {us.Parameters}")));
                _builder.AppendTemplate<TEMPLATES.T11b_InsertUsedSnippets>();

                //Insert Template in History
                _logger.Info("07i_HistoryInsert");
                _builder.AppendTemplate<TEMPLATES.T07i_HistoryInsert>();
            }
        }

        private void AppendResouces()
        {
            _logger.Info("#08_Resources# '{0}'", string.Join(", ", _releaseViewModel.Resources.Select(r => r.Name)));
            _builder.AppendTemplate<TEMPLATES.T08_Resources>();
        }

        private void AppendSnippets()
        {
            _logger.Info("#12_Snippets# '{0}'", string.Join(", ", _releaseViewModel.Snippets.Select(s => s.Name)));
            _builder.AppendTemplate<TEMPLATES.T12_Snippets>();
        }

        private void AppendRelease()
        {
            _logger.Info("#09_Release# '{0}'", _releaseViewModel.Name);
            _builder.AppendTemplate<TEMPLATES.T09_Release>();

            _logger.Info("09b_AddReleaseNotificationToVar# {0}", string.Join(", ", _releaseViewModel.EnumerateNotifications().Select(n => $"ST: '{n.ServiceType.Code}' - NT: '{n.NotificationType.Code}'")));
            _builder.AppendTemplate<TEMPLATES.T09b_AddReleaseNotificationToVar>();

            _logger.Info("09c_ApplyReleaseNotifications");
            _builder.AppendTemplate<TEMPLATES.T09c_ApplyReleaseNotifications>();
        }
    }
}
