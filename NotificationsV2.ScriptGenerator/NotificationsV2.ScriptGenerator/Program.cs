using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NotificationsV2.ScriptGenerator.Builders;
using System.IO;
using NotificationsV2.ScriptGenerator.Helpers;

namespace NotificationsV2.ScriptGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                var builder = new StringBuilder();
                var dal = new DAL.ArubaNotificationV2Entities();
                var usedResources = new List<string>();


                #region Arguments

                var releaseName = args.ElementAtOrDefault(0);
                var filePath = args.ElementAtOrDefault(1);

                #endregion


                Console.WriteLine("\n\n");

                if (string.IsNullOrWhiteSpace(releaseName))
                {
                    Logger.Info("Use with arguments <ReleaseName> <OutputFile>\n\n");
                    throw new ApplicationException("Argument ReleaseName expected");
                }

                var release = dal.Releases.SingleOrDefault(r => r.ReleaseName == releaseName);
                if (release == null) throw new ApplicationException(string.Format("Cannot find the Release '{0}'", releaseName));

                if (release.StatusID == 1 /* Developing */)
                    throw new ApplicationException(string.Format("The Release '{0}' is in 'Developing' status. Promote 'ToRelease' status.", releaseName));

                var userName = string.Format("Release: \"{0}\"", release.ReleaseName);

                if (string.IsNullOrWhiteSpace(filePath))
                    filePath = Path.Combine(Directory.GetCurrentDirectory(), "ScriptGenerator.sql");




                Logger.Info("*********************************************");
                Logger.Info("*  ReleaseName: {0}", release.ReleaseName);
                Logger.Info("*");
                Logger.Info("*  Output File: {0}", filePath);
                Logger.Info("*");
                Logger.Info("*********************************************\n\n\n");



                //Use DB and begin transaction and try
                Globals.Initialize(builder);



                //01 Declare Global Variables
                Globals.DeclareVariables(builder, userName);


                var releaseNotifications = release.ReleaseNotifications.GroupBy(n => n.ServiceTypeCode).ToList();

                foreach (var group in releaseNotifications)
                {
                    Logger.Info("*********************************************");
                    Logger.Info("*  ServiceType: {0}", group.Key);
                    Logger.Info("*********************************************\n\n\n");


                    var serviceType = dal.ServiceTypes.SingleOrDefault(s => s.ServiceTypeCode == group.Key);
                    if (serviceType == null) throw new ApplicationException(string.Format("Cannot find the ServiceType '{0}'", group.Key));


                    //02 ServiceTypes
                    serviceType.InsertOrUpdate(builder);

                    foreach (var releaseNotification in group)
                    {
                        var notificationType = dal.NotificationTypes.SingleOrDefault(n => n.NotificationTypeCode == releaseNotification.NotificationTypeCode);
                        if (notificationType == null) throw new ApplicationException(string.Format("Cannot find the NotificationType '{0}'", releaseNotification.NotificationTypeCode));

                        //03 NotificationTypes
                        notificationType.InsertOrUpdate(builder);


                        var notification = dal.Notifications.SingleOrDefault(n => n.ServiceTypeID == serviceType.ServiceTypeID && n.NotificationTypeID == notificationType.NotificationTypeID);
                        if (notification == null) throw new ApplicationException(string.Format("Cannot find the Notification '{0}' - '{1}'", releaseNotification.ServiceTypeCode, releaseNotification.NotificationTypeCode));

                        //04 Notification
                        notification.InsertOrUpdate(builder);


                        foreach (var sender in notification.NotificationSenders)
                        {
                            //05 NotificationSenders
                            sender.InsertOrUpdate(builder);
                        }

                        foreach (var parameter in notification.Parameters)
                        {
                            //06 Parameters
                            parameter.InsertOrUpdate(builder);
                        }


                        foreach (var notificationTemplate in notification.NotificationTemplates.Where(t => t.StatusID != 4 /* Deleted */))
                        {

                            //07 NotificationTemplates
                            notificationTemplate.InsertOrUpdate(builder);

                            //Get used resources
                            usedResources.AddRange(notificationTemplate.UsedResources.Select(r => r.ResourceName).ToList());
                        }
                    }

                    Logger.Info("\n\n\n");
                }


                usedResources = usedResources.Distinct().ToList();

                foreach (var usedRes in usedResources)
                {
                    var resource = dal.Resources.SingleOrDefault(r => r.ResourceName == usedRes);
                    if (resource == null) throw new ApplicationException(string.Format("Cannot find the Resource '{0}'", usedRes));

                    //08 Resources
                    resource.InsertOrUpdate(builder);
                }


                //09 Release
                release.InsertOrUpdate(builder);


                //Commit or rollback if catch exception
                Globals.Finalize(builder);



                Logger.Info("\n\n\n*********************************************");
                Logger.Info("Write to file '{0}'", filePath);

                if (File.Exists(filePath))
                    File.Delete(filePath);
                File.AppendAllText(filePath, builder.ToString());
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
                Environment.Exit(100);
            }
        }
    }
}