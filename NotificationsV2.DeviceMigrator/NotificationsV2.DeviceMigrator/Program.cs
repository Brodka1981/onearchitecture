using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationsV2.DeviceMigrator
{
    class Program
    {
        private static bool cancelMigration;

        private static Utilities.MigratorTool currentMigrator;


        static void Main(string[] args)
        {
            try
            {
                Console.CancelKeyPress += new ConsoleCancelEventHandler(Console_CancelKeyPress);

                Utilities.Logger.Info($"Execute with OnlyNewDevice: {Utilities.Configurations.OnlyNewDevice} LastMigrationDate: {Utilities.Configurations.LastMigrationDate}");

                
                if (args.Length > 2)
                    throw new NotSupportedException("Bad parameters!\nThe correct syntax is:\n NotificationsV2.DeviceMigrator.exe <ostype: androis/ios (optional)> <page size(optional)>");

                string osArg = null;
                int pageSize = 100;

                var intArgFound = false;
                var strArgFound = false;
                foreach (var arg in args)
                {
                    int intArg;
                    if (int.TryParse(arg, out intArg))
                    {
                        if (intArgFound)
                            throw new NotSupportedException("Bad parameters!\nThe correct syntax is:\n NotificationsV2.DeviceMigrator.exe <ostype: androis/ios (optional)> <page size(optional)>");
                        intArgFound = true;
                        pageSize = intArg;
                    }
                    else
                    {
                        if (strArgFound)
                            throw new NotSupportedException("Bad parameters!\nThe correct syntax is:\n NotificationsV2.DeviceMigrator.exe <ostype: androis/ios (optional)> <page size(optional)>");
                        strArgFound = true;
                        osArg = arg;
                    }
                }

                var osTypes = new[] { Utilities.MigratorTool.ANDROID, Utilities.MigratorTool.IOS };

                if (!string.IsNullOrEmpty(osArg))
                {
                    osTypes = osTypes.Where(s => s.ToUpper() == osArg.ToUpper()).ToArray();
                    if (!osTypes.Any())
                        throw new NotSupportedException("Unsupported OSType");
                }


                Console.WriteLine("For safe STOP press Ctrl + C\n");

                Utilities.Logger.Info("START MIGRATION...");

                var source = new DAL.ArubaPecMobileDevicesEntities();
                var target = new DAL.ArubaNotificationV2Entities();


                if (string.IsNullOrWhiteSpace(Utilities.Configurations.ServiceTypeCode))
                    throw new Exception("Missing ServiceTypeCode in configuration.");

                var serviceType = target.ServiceTypes.SingleOrDefault(s => s.ServiceTypeCode == Utilities.Configurations.ServiceTypeCode);

                if (serviceType == null)
                    throw new Exception("Unable to find ServiceType.");


                foreach (var os in osTypes)
                {
                    if (cancelMigration) { break; }

                    currentMigrator = new Utilities.MigratorTool
                    {
                        SourceDAL = source,
                        TargetDAL = target,
                        OSType = os,
                        ServiceTypeID = serviceType.ServiceTypeID,
                        PageSize = pageSize,
                        Username = Utilities.Configurations.DEVICE_MIGRATOR_USERNAME,
                        OnlyNewDevice = Utilities.Configurations.OnlyNewDevice,
                        LastMigrationDate = Utilities.Configurations.LastMigrationDate
                    };

                    currentMigrator.MigrateDevices();
                }

                Utilities.Logger.Info("...END MIGRATION.\t\t\t\t\n\t\t\t\t\n\t\t\t\t");
            }
            catch (Exception ex)
            {
                Utilities.Logger.Error(ex.ToString());
                Utilities.Logger.Info("...END MIGRATION with errors!\t\t\t\t\n\t\t\t\t\n\t\t\t\t");
            }
        }

        private static void Console_CancelKeyPress(object sender, ConsoleCancelEventArgs e)
        {
            e.Cancel = true;

            if (cancelMigration) { return; }

            cancelMigration = true;

            if (currentMigrator != null)
                currentMigrator.Cancel();

            Utilities.Logger.Warning("Operation canceled!");
        }
    }
}
