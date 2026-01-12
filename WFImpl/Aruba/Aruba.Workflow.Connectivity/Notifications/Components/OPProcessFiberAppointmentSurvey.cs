using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberAppointmentSurvey : OperationBase<DTO.ProcessFiberAppointmentSurveyParameter, ReadModel.ProcessFiberAppointmentSurveyResult, NullWorkflowOperationValidator<DTO.ProcessFiberAppointmentSurveyParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessFiberAppointmentSurvey(DTO.ProcessFiberAppointmentSurveyParameter parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private CUST_ReadModelInterface custReadModelInterface;
        private NotificationHelper notificationHelper;
        private static readonly TimeSpan? notificationMinTimeOfDay = DateTimeTimeOfDayUtility.TryParseTimeOfDay(ConfigurationManager.AppSettings.Get("Fiber.DefaultNotificationWindow.MinTimeOfDay"));
        private static readonly TimeSpan? notificationMaxTimeOfDay = DateTimeTimeOfDayUtility.TryParseTimeOfDay(ConfigurationManager.AppSettings.Get("Fiber.DefaultNotificationWindow.MaxTimeOfDay"));
        private static readonly DateTime appointmentSurveyMinDacDate = ConfigurationManager.AppSettings.Get("Fiber.AppointmentSurvey.MinDacDate").ToDateTime(new DateTime(2025, 4, 10));
        private static readonly int sendDelayDays = ConfigurationManager.AppSettings.Get("Fiber.AppointmentSurvey.SendDelayDays").ToInt(1);

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            notificationHelper = new NotificationHelper(custReadModelInterface);

            Result = new ReadModel.ProcessFiberAppointmentSurveyResult
            {
                ToProcess = 0,
                Sent = 0,
                Failed = 0,
                Details = new List<ReadModel.ProcessFiberAppointmentSurveyDetail>()
            };

            try
            {
                deliveryModelInterface.UpdateFiberServiceAppointmentSurveysToSend(appointmentSurveyMinDacDate, DateTime.Now);

                bool isInsideNotificationWindow = (!notificationMinTimeOfDay.HasValue || notificationMinTimeOfDay.Value <= DateTime.Now.TimeOfDay) && (!notificationMaxTimeOfDay.HasValue || notificationMaxTimeOfDay.Value >= DateTime.Now.TimeOfDay);
                
                if(isInsideNotificationWindow)
                {
                    var maxAppointmentDay = DateTime.Today.AddDays(-sendDelayDays);
                    var appointmentSurveysToSend = deliveryReadModelInterface.GetFiberServiceAppointmentSurveys(false, maxAppointmentDay);
                    Result.ToProcess = appointmentSurveysToSend.Count;

                    foreach (var survey in appointmentSurveysToSend)
                    {
                        ProcessAppointmentSurvey(survey);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_REMINDERS_COMMON_BATCHPROCESSINGFAILURE, ex);
            }

            if (Result.Failed > 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_REMINDERS_COMMON_PROCESSINGINCOMPLETE);
            }
        }

        private void ProcessAppointmentSurvey(ReadModel.FiberServiceAppointmentSurvey survey)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;

            try
            {
                SendNotification(survey);
                //set survey sent
                deliveryModelInterface.SetFiberServiceAppointmentSurveySent(survey.SurveyId, DateTime.UtcNow);
            }
            catch (WorkflowOperationException ex)
            {
                processingErrorCode = ex.MessageCode;
                processingException = ex.SystemException;
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_REMINDERS_COMMON_REMINDERPROCESSINGFAILURE;
                processingException = ex;
            }

            bool isProcessed = processingErrorCode == null;

            if (isProcessed)
            {
                Result.Sent++;
            }
            else
            {
                Result.Failed++;
            }

            Result.Details.Add(new ReadModel.ProcessFiberAppointmentSurveyDetail
            {
                SurveyId = survey.SurveyId,
                IsProcessed = isProcessed,
                ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException),
            });
        }

        private void SendNotification(ReadModel.FiberServiceAppointmentSurvey survey)
        {
            ReadModel.FiberService fiberService = deliveryReadModelInterface.GetFiberService(survey.FiberServiceId);
            ReadModel.Anagrafica customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(fiberService.CustomerID);

            var notificationData = new FiberCustomerNotification
            {
                Type = NTF.NotificationTypes.Provisioning_Survey,
                Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                            new NTF.Parameter("COGNOME", customer.CognomeRs),
                            new NTF.Parameter("DAC", survey.AppointmentDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture)),
                            new NTF.Parameter("DATA", survey.AppointmentDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                            new NTF.Parameter("ID_ORDINE", fiberService.OrderID),
                            new NTF.Parameter("LOGIN", fiberService.Login),
                            new NTF.Parameter("NOLEGGIO_ROUTER", fiberService.RouterTypeCode != null ? "SI" : "NO"),
                            new NTF.Parameter("NOME", customer.Nome),
                            new NTF.Parameter("PROVIDER", fiberService.ProviderCode),
                            new NTF.Parameter("PROVINCIA", fiberService.ActivationProvinceCode),
                            new NTF.Parameter("REMOTE_ID", fiberService.OFServiceId),
                            new NTF.Parameter("SERVIZIO", fiberService.FiberServiceTypeDescription),
                            new NTF.Parameter("TIPO_CONNESSIONE",fiberService.TechnologyCode),
                            new NTF.Parameter("ZONA", fiberService.AreaCode)
                        },
                SendEmailToCustomer = true,
                SendSmsToCustomer = false,
                SendSmsToContactPerson = false,
                SendOnce = true,
                ContextCode = $"DAC_{survey.AppointmentDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}"
            };

            notificationHelper.SendCustomerNotification(fiberService, fiberService.OrderID, notificationData);
        }

        public override void Reverse()
        {
        }
    }
}