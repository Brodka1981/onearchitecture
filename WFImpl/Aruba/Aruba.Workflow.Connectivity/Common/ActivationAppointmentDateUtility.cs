using System;
using System.Configuration;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Common
{
    public static class ActivationAppointmentDateUtility
    {
        private static readonly int ActivationInitialOffsetDays = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Activation.Start.InitialDacOffsetDays").ToInt(0);
        private static readonly int MigrationInitialOffsetDays = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Activation.Migration.InitialDacOffsetDays").ToInt(7);

        public static bool IsFormallyValid(DateTime appointmentDate)
        {
            DateTime appointmentDay = appointmentDate.Date;

            return appointmentDay >= DateTime.Today
                && appointmentDay.IsWorkDay();
        }

        public static bool IsMigrationDayValid(DateTime appointmentDate)
        {
            DateTime appointmentDay = appointmentDate.Date;

            return appointmentDay >= DateTime.Today.AddWorkDays(2) && appointmentDay <= DateTime.Today.AddWorkDays(15);
        }

        public static bool IsMigrationHourValid(DateTime appointmentDate)
        {
            TimeSpan appointmentHour = appointmentDate.TimeOfDay;

            return appointmentHour >= new TimeSpan(8, 30, 0) && appointmentHour <= new TimeSpan(18, 0, 0)
                && (appointmentHour.Minutes == 0 || appointmentHour.Minutes == 30);
        }

        public static DateTime GetInitialDate(bool isMigration, ReadModel.ConnectivityAddressCoverageData installationAddressData)
        {
            int daysOffset;

            switch (installationAddressData.Provider)
            {
                case ReadModel.Enums.FiberServiceProvider.OpenFiber:
                    daysOffset = isMigration
                        ? MigrationInitialOffsetDays
                        : installationAddressData.NumDaysSla.Value + ActivationInitialOffsetDays;
                    break;

                default:
                    daysOffset = installationAddressData.NumDaysSla.Value;
                    break;
            }

            return DateTime.Today.AddWorkDays(daysOffset).Date;
        }

        public static DTO.Enums.FiberServiceActivationAppointmentStatus GetInitialStatus(bool isMigration)
        {
            return isMigration
                ? DTO.Enums.FiberServiceActivationAppointmentStatus.MigrationNotConfirmed
                : DTO.Enums.FiberServiceActivationAppointmentStatus.DeliveryNotConfirmed;
        }
    }
}