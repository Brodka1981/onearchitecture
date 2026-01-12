using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationsV2.DeviceMigrator.Utilities
{
    public class MigratorTool
    {
        public const string ANDROID = "android";
        public const string IOS = "ios";


        public DAL.ArubaPecMobileDevicesEntities SourceDAL { get; set; }
        public DAL.ArubaNotificationV2Entities TargetDAL { get; set; }
        public string OSType { get; set; }
        public int ServiceTypeID { get; set; }
        public int PageSize { get; set; }
        public string Username { get; set; }
        public bool OnlyNewDevice { get; set; }
        public DateTime? LastMigrationDate { get; set; }

        private bool cancelMigration;


        public MigratorTool()
        {
        }

        public void Cancel()
        {
            cancelMigration = true;
        }

        public void MigrateDevices()
        {
            Logger.Info($"Start Import {OSType}...");

            //Migrate one OSType at a time
            var query = SourceDAL.MobileDevices.Where(d => d.OsType == OSType);

            //Only connected device that wasn't migrated yet
            if (OnlyNewDevice)
                query = query.Where(d => d.Connected && !d.LastMigrationDateUtc.HasValue);
            else if (LastMigrationDate.HasValue)
            {
                var utcDate = LastMigrationDate.Value.ToUniversalTime();
                query = query.Where(d => d.LastMigrationDateUtc < utcDate);
            }

            var total = query.Count();

            Logger.Info($"{total} record found...");

            query = query.OrderBy(d => d.DeviceId)
                            .ThenBy(d => d.UserId)
                            .ThenByDescending(d => d.MobileDeviceId);

            //var pageIndex = 0;
            var i = 0;
            var imported = 0;
            var skipped = 0;

            List<DAL.MobileDevice> items;
            var progressReport = "";
            var lastDeviceID = "";
            var lastUserID = "";


            Logger.Progress("read data from source...");

            //Migrate X devices at a time
            //while ((items = query.Skip(PageSize * pageIndex).Take(PageSize).ToList()).Any())
            while ((items = query.Take(PageSize).ToList()).Any())
            {
                try
                {
                    if (cancelMigration) { break; }

                    //pageIndex++;

                    Entities.GoogleBacthImportResponse googleResponse = null;

                    if (OSType == IOS)
                    {
                        Logger.Progress(string.Format(progressReport, "call GoogleApi..."));

                        //If iOs call google batch import for convert DeviceIDs in fcm tokens
                        var apnsTokens = items.Select(d => d.DeviceId).Distinct().ToArray();
                        googleResponse = GoogleApis.BatchImport(apnsTokens);
                    }

                    //for each device
                    foreach (var item in items)
                    {
                        try
                        {
                            i++;

                            progressReport = $@"                                  
{i} su {total}                                
{{0}}                                
completato al {(i * 100) / total}%                                
                                    ";


                            var fcmToken = item.DeviceId;

                            //if iOs search for converted fcm token in last google batch import response
                            if (OSType == IOS)
                            {
                                Logger.Progress(string.Format(progressReport, "search for GoogleApi response..."));

                                if (googleResponse == null)
                                    throw new Exception("GoogleApi.BatchImport response is null");

                                var result = googleResponse.results.SingleOrDefault(t => t.apns_token == item.DeviceId);

                                if (result.status.ToUpper() != "OK")
                                    throw new Exception($"GoogleApi.BatchImport error: {result.ToString()}");

                                fcmToken = result.registration_token;
                            }


                            if (lastDeviceID == fcmToken && lastUserID == item.UserId)
                            {
                                //skip if duplicated record on source db
                                item.LastMigrationDateUtc = DateTime.UtcNow;
                                skipped++;
                                continue;
                            }

                            Logger.Progress(string.Format(progressReport, "read data from target..."));


                            var userDevice = TargetDAL.UserDevices.SingleOrDefault(d => d.DeviceID == fcmToken && d.User == item.UserId);
                            if (userDevice == null)
                            {
                                if (!item.Connected)
                                {
                                    //if not connected and does not exists in new db then skip
                                    //otherwise save as connected=0 in new db
                                    item.LastMigrationDateUtc = DateTime.UtcNow;
                                    skipped++;
                                    continue;
                                }
                                userDevice = new DAL.UserDevice();
                            }

                            lastDeviceID = fcmToken;
                            lastUserID = item.UserId;


                            Logger.Progress(string.Format(progressReport, "write data..."));

                            userDevice.ServiceTypeID = ServiceTypeID;
                            userDevice.User = item.UserId;
                            userDevice.DeviceID = fcmToken;
                            userDevice.OsType = item.OsType;
                            userDevice.OsVersion = item.OsVersion;
                            userDevice.LanguageID = (int)Convert.ToLanguage(item.Language);
                            userDevice.Connected = item.Connected;
                            userDevice.LastAccessDateUtc = item.LastAccessDate.ToUniversalTime();
                            userDevice.AppVersion = item.AppVersion;
                            userDevice.UserAgent = item.UserAgent;
                            userDevice.CreatedOnUtc = item.InsertDate.ToUniversalTime();
                            userDevice.CreatedBy = Username;

                            if (userDevice.UserDeviceID != 0)
                            {
                                userDevice.ModifiedOnUtc = DateTime.UtcNow;
                                userDevice.ModifiedBy = Username;
                            }
                            else
                                TargetDAL.UserDevices.Add(userDevice);

                            item.LastMigrationDateUtc = DateTime.UtcNow;

                            imported++;
                        }
                        catch (Exception ex)
                        {
                            Logger.Error(ex.ToString());
                            skipped++;
                        }
                    }


                    int commitCount;

                    Logger.Progress(string.Format(progressReport, "commit target..."));

                    // Optimizing speed saving with IsolationLevel.ReadUncommitted transaction
                    // reducing deadlock by multiple console instances
                    using (var trTarget = TargetDAL.Database.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted))
                    {
                        try
                        {
                            commitCount = TargetDAL.SaveChanges();
                            trTarget.Commit();
                        }
                        catch { trTarget.Rollback(); throw; }
                    }

                    Logger.Progress(string.Format(progressReport, $"committed {commitCount}!\ncommit source..."));

                    using (var trSource = SourceDAL.Database.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted))
                    {
                        try
                        {
                            commitCount = SourceDAL.SaveChanges();
                            trSource.Commit();
                        }
                        catch { trSource.Rollback(); throw; }
                    }

                    Logger.Progress(string.Format(progressReport, $"committed {commitCount}!\nread data from source..."));

                }
                catch (Exception ex)
                {
                    Logger.Error(ex.ToString());
                    Logger.Progress(string.Format(progressReport, $"read data from source..."));
                }

                if (cancelMigration) { break; }
            }

            Logger.Info($"...End Import {OSType}. Imported: {imported}, Skipped: {skipped}!");
        }
    }
}
