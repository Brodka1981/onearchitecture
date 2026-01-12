using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyBuildingCoverageToCustomer : OperationBase<DTO.BuildingCoverageNotification, ReadModel.BuildingCoverageReminderResult, NullWorkflowOperationValidator<DTO.BuildingCoverageNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPNotifyBuildingCoverageToCustomer(DTO.BuildingCoverageNotification parameter) : base(parameter)
        {
        }

        private const string ANONYMIZED = "ANONYMIZED";
        private const string SENT_BUILDING_COVERAGE_NOTIFICATION = "SENT_BUILDING_COVERAGE_NOTIFICATION";

        private TECHNO_COMM_ReadModelInterface technoReadModelInterface;
        private TECHNO_COMM_ModelInterface technoModelInterface;
        private CONNECTIVITY_ReadModelInterface connectivityReadModelInterface;

        private List<ReadModel.FiberNotificationContact> contactsToAnonymize = new List<ReadModel.FiberNotificationContact>();
        private List<ReadModel.FiberNotificationContact> contactsToNotify = new List<ReadModel.FiberNotificationContact>();
        private List<ReadModel.Enums.FiberServiceConnectionType> connectionTypesToNotify;

        public override void Run()
        {
            technoReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            connectivityReadModelInterface = new CONNECTIVITY_ReadModelInterface(UserContext);

            connectionTypesToNotify = connectivityReadModelInterface.GetCoverageTypes()
                .Where(coverageType => coverageType.CoverageNotificationEnabled)
                .Select(coverageType => coverageType.ConnectionType)
                .ToList();

            Result = new ReadModel.BuildingCoverageReminderResult
            {
                NotificationDetails = new ReadModel.BuildingCoverageReminderResultNotificationDetail(),
                AnonymizedDetails = new ReadModel.BuildingCoverageReminderResultAnonymizedDetail()
            };

            try
            {
                PrepareData();

                foreach (ReadModel.FiberNotificationContact contact in contactsToAnonymize)
                {
                    try
                    {
                        ProcessAnonymized(contact);
                    }
                    catch
                    {
                        Result.AnonymizedDetails.Failed++;
                    }
                }

                foreach (ReadModel.FiberNotificationContact contact in contactsToNotify)
                {
                    try
                    {
                        ProcessReminder(contact);
                    }
                    catch
                    {
                        Result.NotificationDetails.Failed++;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_REMINDERS_COMMON_BATCHPROCESSINGFAILURE, ex);
            }
        }

        private void PrepareData()
        {
            var minCreatedDate = DateTime.UtcNow.AddMonths(-Parameter.AnonymizedAfterMonths).Date;
            List<ReadModel.FiberNotificationContact> fiberContacts = technoReadModelInterface.GetFiberNotificationContacts();
            // this is not optimal - there should be two separate SPs:
            // one for taking unprocessed contact requests (and checking if address is covered)
            // and second for taking the contact requests to anonymize (returning only the old ones)

            foreach (ReadModel.FiberNotificationContact contact in fiberContacts)
            {
                if (contact.CreatedDate.Date < minCreatedDate)
                {
                    contactsToAnonymize.Add(contact);
                    Result.AnonymizedDetails.ToProcess++;
                }
                else if (contact.IsNotificationSent)
                {
                    Result.AnonymizedDetails.Waiting++;
                }
                else
                {
                    contactsToNotify.Add(contact);
                    Result.NotificationDetails.ToProcess++;
                }
            }
        }

        private static NotificationData GetNotificationData(ReadModel.FiberNotificationContact contactData)
        {
            NotificationData data = null;

            ContactExtraData extraData = null;
            try
            {
                extraData = Newtonsoft.Json.JsonConvert.DeserializeObject<ContactExtraData>(contactData.ExtraData);
            }
            catch { }

            if (extraData?.EGONAddressNumberId != null && !string.IsNullOrWhiteSpace(extraData?.City) && !string.IsNullOrWhiteSpace(extraData?.Address))
            {
                data = new NotificationData
                {
                    ContactRequestId = contactData.ContactId,
                    EgonAddressNumberId = extraData.EGONAddressNumberId.Value,
                    CityName = extraData.City,
                    AddressName = extraData.Address,
                    HouseNumber = extraData.HouseNumber,
                    Email = contactData.Email,
                    PhoneNumber = extraData.MobilePhoneNumber
                };

                if (extraData.NotifyFtthCoverageOnly == true)
                {
                    data.PreferredTechnology = ReadModel.Enums.FiberServiceTechnology.Ftth;
                }
            }

            return data;
        }

        private void ProcessAnonymized(ReadModel.FiberNotificationContact contactData)
        {
            try
            {
                technoModelInterface.BeginTransaction();

                technoModelInterface.AnonimizeContactForm(contactData.ContactId);
                technoModelInterface.InsertContactFormLog(contactData.ContactId, ANONYMIZED);

                technoModelInterface.CommitTransaction();

                Result.AnonymizedDetails.Anonymized++;
            }
            catch
            {
                technoModelInterface.RollbackTransaction();
                throw;
            }
        }

        private void ProcessReminder(ReadModel.FiberNotificationContact contactData)
        {
            NotificationData notificationData = GetNotificationData(contactData);
            if (notificationData == null)
            {
                Result.NotificationDetails.IncompleteContactData++;
                return;
            }

            ReadModel.GetAddressNumberAvailabilityResult coverageData = connectivityReadModelInterface.GetAddressNumberAvailability(
                egonAddressNumberId: notificationData.EgonAddressNumberId,
                technology: (DTO.Enums.FiberServiceTechnology?)notificationData.PreferredTechnology
            ).FirstOrDefault();

            if (coverageData == null || !coverageData.IsAvailable || !connectionTypesToNotify.Contains(coverageData.ConnectionType))
            {
                Result.NotificationDetails.NoCoverage++;
                return;
            }

            SendReminder(notificationData, coverageData);

            technoModelInterface.InsertContactFormLog(contactData.ContactId, SENT_BUILDING_COVERAGE_NOTIFICATION);

            Result.NotificationDetails.Sent++;
        }

        private void SendReminder(NotificationData notificationData, ReadModel.GetAddressNumberAvailabilityResult coverageData)
        {
            var recipientList = new List<NTF.Recipient>() { new NTF.Recipient(notificationData.Email, NTF.AddressTypes.Mail) };

            if (!string.IsNullOrEmpty(notificationData.PhoneNumber))
            {
                recipientList.Add(new NTF.Recipient(notificationData.PhoneNumber, NTF.AddressTypes.Phone));
            }

            var notification = new FiberNotification
            {
                ServiceType = NTF.ServiceTypes.Fibra,
                Type = coverageData.Technology == ReadModel.Enums.FiberServiceTechnology.Fttc ? NTF.NotificationTypes.Nuova_Copertura_FTTC : NTF.NotificationTypes.NuovaCopertura,
                Recipients = recipientList,
                Parameters = new List<NTF.Parameter>()
                {
                    new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Today.Year.ToString()),
                    new NTF.Parameter("CIVICO", notificationData.HouseNumber ?? string.Empty),
                    new NTF.Parameter("COMUNE", notificationData.CityName ?? string.Empty),
                    new NTF.Parameter("INDIRIZZO", notificationData.AddressName ?? string.Empty)
                },
                ContextCode = $"contactId:{notificationData.ContactRequestId}",
                SendOnce = true
            };

            NotificationHelper.SendNotification(notification);
        }

        public override void Reverse()
        {
        }

        class NotificationData
        {
            public int ContactRequestId { get; set; }
            public long EgonAddressNumberId { get; set; }
            public string CityName { get; set; }
            public string AddressName { get; set; }
            public string HouseNumber { get; set; }
            public ReadModel.Enums.FiberServiceTechnology? PreferredTechnology { get; set; }
            public string Email { get; set; }
            public string PhoneNumber { get; set; }
        }

        class ContactExtraData
        {
            public long? EGONAddressNumberId { get; set; }
            public string City { get; set; }
            public string Address { get; set; }
            public string HouseNumber { get; set; }
            public string MobilePhoneNumber { get; set; }
            public bool? NotifyFtthCoverageOnly { get; set; }
        }
    }
}