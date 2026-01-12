using Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Workflow.Office365.Provisioning;
using Aruba.Business.ReadModel;
using Notifications = Aruba.WebApi.Client.Notifications;
using System.Configuration;
using System.Runtime.InteropServices;
using System.Collections.Concurrent;

namespace Aruba.Workflow.Office365.Schedulers
{
    internal class OProcessQuadratureOffice365 : OperationBase<ProcessQuadraturaOffice365Request, ProcessQuadraturaOffice365Result, NullWorkflowOperationValidator<ProcessQuadraturaOffice365Request>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }
        public override void Reverse()
        {
        }

        public OProcessQuadratureOffice365(ProcessQuadraturaOffice365Request parameter) : base(parameter)
        {
        }


        public override void Run()
        {
            //TIPS: ConcurrentBag is thread safe, List is not Thread Safe
            this.Result = new ProcessQuadraturaOffice365Result();
            try
            {
                //SET
                DELIVERY_ReadModelInterface deliveryReadModel = new DELIVERY_ReadModelInterface(UserContext);
                TECHNO_CUST_ReadModelInterface technoCustRM = new TECHNO_CUST_ReadModelInterface(UserContext);
                CUST_ReadModelInterface custReadModelInterface = new CUST_ReadModelInterface(UserContext);
                QuadratureOffice365ArubaService arubaEstrazioniService = new QuadratureOffice365ArubaService(deliveryReadModel, technoCustRM, custReadModelInterface);
                ConcurrentBag<QuadraturaEstrazioneDatiOffice365> estrazioni365 = new ConcurrentBag<QuadraturaEstrazioneDatiOffice365>();
                ConcurrentBag<QuadraturaEstrazioneDatiAruba> estrazioniAruba = new ConcurrentBag<QuadraturaEstrazioneDatiAruba>();
                List<QuadraturaOffice365> quadrature = new List<QuadraturaOffice365>();
                byte[] attachmentByte = null;

                //Estraggo i dati Office e salvo le eccezionio generate
                Task Estrazione365Task = Task.Factory.StartNew(() =>
                {
                    ConcurrentBag<Exception> exceptions365 = new ConcurrentBag<Exception>();
                    using (var office365ProvisioningHelper = new Office365ProvisioningHelper(this.UserContext, this.ClientIP, this.ParentWorkflow.IsAsync))
                    {
                        estrazioni365 = office365ProvisioningHelper.GetEstrazioniQuadrature(exceptions: out exceptions365);
                    }
                    AddExceptions(exceptions365);
                });

                //Estraggo i dati Aruba e salvo le eccezioni generate
                Task EstrazioneArubaTask = Task.Factory.StartNew(() =>
                {
                    ConcurrentBag<Exception> exceptionsAruba = new ConcurrentBag<Exception>();
                    estrazioniAruba = arubaEstrazioniService.ExtractArubaOffice365(exceptions: out exceptionsAruba);
                    AddExceptions(exceptionsAruba);
                });

                //Attendo che i task di Aruba ed Office finiscano
                Task.WaitAll(Estrazione365Task,EstrazioneArubaTask);

                //Creo le quadrature
                quadrature = QuadraturaOffice365Service.CreateQuadratureFromEstrazioni(estrazioni365, estrazioniAruba);
                this.Result.Quadrature = quadrature;
                var numeroDiscrepanze = quadrature.Sum(x => x.NumDiscreapanze);
                this.Result.NumDiscrepanze = numeroDiscrepanze;
                var numeroQuadratureConDiscrepanze = quadrature.Where(x => x.HasDiscrepanze == true).Count();
                this.Result.NumQuadratureConDiscrepanze = numeroQuadratureConDiscrepanze;

                //Creo l'html
                attachmentByte = QuadraturaOffice365Service.CreateHtmlQuadrature(quadrature.OrderBy(x=>x.HasDiscrepanze ? 1 : 0).ToList());

                //Creo ed invio la mail
                Guid attachmentGuid = Notifications.NotificationsCaller.UploadTempAttachment(attachmentByte, $"Quadrature_{DateTime.Now.ToString("dd_MM_yyyy")}.zip");
                List<Guid> attachments = new List<Guid>
                {
                    attachmentGuid
                };

                var emailsString = ConfigurationManager.AppSettings["QuadratureOffice365Emails"];
                var emails = emailsString.Split(';');
                var recipients = new System.Collections.Generic.List<Notifications.Recipient>();
                foreach (var email in emails)
                {
                    recipients.Add(new Notifications.Recipient(email, Notifications.AddressTypes.Mail));
                }

                var notificationServiceType = Notifications.ServiceTypes.QuadraturaOffice365;
                var notificationType = Notifications.NotificationTypes.Quadrature_InvioAllegato;

                var notificationsParameters = new List<Notifications.Parameter>()
                    {
                    new Notifications.Parameter("DATAQUADRATURA",
                        DateTime.Now),

                    new Notifications.Parameter("NUMEROQUADRATURECONDISCREPANZE",
                        numeroQuadratureConDiscrepanze),

                    new Notifications.Parameter("NUMERODISCREPANZE",
                       numeroDiscrepanze)

                };

                Notifications.NotificationsCaller.SendNotification(
                    notificationServiceType, notificationType, recipients, notificationsParameters,
                    "IT", null, null, attachments);
                this.Result.EmailSent = true;


            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_QUADRATURE_OFFICE365_FAILED, e)
                {
                    SystemException = e
                };
            }
        }

        private void AddExceptions(ConcurrentBag<Exception> exceptions) 
        {
            foreach (var exception in exceptions) 
            {
                this.Result.exceptions.Add(exception);
            }
        }
    }
}
