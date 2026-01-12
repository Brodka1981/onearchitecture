using Aruba;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Office365;
using Aruba.Business.ReadModel.Enums;
using Aruba.MessageBrokerSystem;
using Aruba.Workflow.Office365.Management;
using Aruba.Workflow.Office365.Schedulers;
using Aruba.Business.ReadModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Collections.Generic;
using Aruba.Workflow.Office365;
using Notifications = Aruba.WebApi.Client.Notifications;
using System.Configuration;
using System.Linq;
using System.Text;
using Aruba.Workflow.Cloud.Common;
using Aruba.Interfaces.Office365;
using Aruba.Interfaces.Office365.Models;
using System.Threading.Tasks;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Newtonsoft.Json;
using Aruba.Workflow.ArubaWF.WFCustomer;
using System.Collections.Concurrent;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Shared;
using Aruba.Interfaces.Office365.MicrosoftGraph;
using Aruba.Interfaces.Office365.MicrosoftGraph.Models;
using System.Globalization;

namespace UnitTestWorkflow
{
    /// <summary>
    /// Summary description for UnitTest_WFCreateOffice365
    /// </summary>
    [TestClass]
    public class UnitTest_WFQuadratureOffice365 : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void testWF()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(new ProcessQuadraturaOffice365Request(), "Aruba", "admin-infrastructure@aruba.it");
            // Instantiate workflow 
            var workflow = new WFProcessQuadratureOffice365(messageBrokerRequest);

            // Run workflow
            workflow.Run();
        }
        [TestMethod]
        public void TestEstrazioneOffice365()
        {
            try
            {
                var estrazioni365 = GetOffice365Quadrature();
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        [TestMethod]
        public void TestEstrazioneAruba()
        {
            try
            {
                //var estrazioniAruba = ExtractArubaOffice365();
                var estrazioniAruba = ExtractArubaOffice365();
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        [TestMethod]
        public void TestCreazioneQuadrature()
        {
            try
            {
                var estrazioni365 = GetOffice365Quadrature();
                var estrazioniAruba = ExtractArubaOffice365();
                var numeroDoppioni365 = estrazioni365.GroupBy(x => x.IdSottoscrizione).Where(x => x.Count() > 1).ToList();
                var numeroDoppioniAruba = estrazioniAruba.GroupBy(x => x.IdSottoscrizione).Where(x => x.Count() > 1).ToList();
                var quadrature = QuadraturaOffice365Service.CreateQuadratureFromEstrazioni(estrazioni365, estrazioniAruba);
                var numeroDiscrepanze = quadrature.Sum(x => x.NumDiscreapanze);
                var numeroQuadratureConDiscrepanze = quadrature.Where(x => x.HasDiscrepanze == true).Count();
                var attachmentByte = QuadraturaOffice365Service.CreateHtmlQuadrature(quadrature);
                string filePath = $@"C:\Users\Samuele Di Patti\Downloads\test\Quadrature_{DateTime.Now.ToString("dd_MM_yyyy")}.zip";
                File.WriteAllBytes(filePath, attachmentByte);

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
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        [TestMethod]
        public ConcurrentBag<QuadraturaEstrazioneDatiAruba> ExtractArubaOffice365()
        {
            try
            {
                ConcurrentBag<Exception> exceptions = new ConcurrentBag<Exception>();
                string DefaultCompanyCode = ConfigurationManager.AppSettings.Get("DefaultCompanyCode");
                string DefaultLogin = ConfigurationManager.AppSettings.Get("DefaultLogin");
                var UserContext = GetUserContext(DefaultCompanyCode, DefaultLogin);
                DELIVERY_ReadModelInterface deliveryReadModel = new DELIVERY_ReadModelInterface(UserContext);
                TECHNO_CUST_ReadModelInterface technoCustRM = new TECHNO_CUST_ReadModelInterface(UserContext);
                CUST_ReadModelInterface custReadModelInterface = new CUST_ReadModelInterface(UserContext);
                QuadratureOffice365ArubaService arubaEstrazioniService = new QuadratureOffice365ArubaService(deliveryReadModel, technoCustRM, custReadModelInterface);
                var estrazioni = arubaEstrazioniService.ExtractArubaOffice365(out exceptions);
                //var estrazioniJson = JsonConvert.SerializeObject(estrazioni);
                //var exceptionsJson = JsonConvert.SerializeObject(exceptions);
                //string filePath = @"C:\Users\Samuele Di Patti\Downloads\test\EstrazioniJson.json";
                //string filePathExceptions = @"C:\Users\Samuele Di Patti\Downloads\test\ExceptionsJson.json";
                //File.WriteAllText(filePath, estrazioniJson);
                //File.WriteAllText(filePathExceptions, exceptionsJson);
                return estrazioni;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        [TestMethod]
        public void TestGroup()
        {
            try
            {

                var graph = new GraphApiService(/*accessToken*/"eyJ0eXAiOiJKV1QiLCJub25jZSI6InVDWFdGczFQZHRHR1ZvZHhsVGhNdUdQcTk5Qmp6dFdZMUtWWWRKdmRzS2MiLCJhbGciOiJSUzI1NiIsIng1dCI6IkwxS2ZLRklfam5YYndXYzIyeFp4dzFzVUhIMCIsImtpZCI6IkwxS2ZLRklfam5YYndXYzIyeFp4dzFzVUhIMCJ9.eyJhdWQiOiIwMDAwMDAwMy0wMDAwLTAwMDAtYzAwMC0wMDAwMDAwMDAwMDAiLCJpc3MiOiJodHRwczovL3N0cy53aW5kb3dzLm5ldC8wN2UxZDY3ZC1mM2ViLTRhNjAtYjc1MS03YTAyMzJjM2UxZmEvIiwiaWF0IjoxNzE2ODIzNTc0LCJuYmYiOjE3MTY4MjM1NzQsImV4cCI6MTcxNjkxMDI3NCwiYWNjdCI6MCwiYWNyIjoiMSIsImFpbyI6IkFUUUF5LzhXQUFBQXlRTmFlN3FDaWJYeEN4UjlEUTRQazRUc0R4RkdCSTJkYWt1SXNwTVNoUEVVcVhOWUdxQXpoSm56VHYvNkFRcGoiLCJhbXIiOlsicHdkIl0sImFwcF9kaXNwbGF5bmFtZSI6IkdyYXBoIEV4cGxvcmVyIiwiYXBwaWQiOiJkZThiYzhiNS1kOWY5LTQ4YjEtYThhZC1iNzQ4ZGE3MjUwNjQiLCJhcHBpZGFjciI6IjAiLCJmYW1pbHlfbmFtZSI6IlRpbGx1bHUgcy5hLnMuIiwiaWR0eXAiOiJ1c2VyIiwiaXBhZGRyIjoiMmEwMTplMTE6NjAwMDpjZjcwOjg1NTY6ODA2Yjo0N2E1Ojc5OTQiLCJuYW1lIjoiQW1taW5pc3RyYXRvcmUiLCJvaWQiOiJkNTkyZmZiOS1hMWU2LTQ3MzAtOWVlMC0zOWI5MDFhYzU1NTUiLCJwbGF0ZiI6IjMiLCJwdWlkIjoiMTAwMzIwMDM4NzY4QjA0QiIsInJoIjoiMC5BYTRBZmRiaEItdnpZRXEzVVhvQ01zUGgtZ01BQUFBQUFBQUF3QUFBQUFBQUFBQ3RBSzQuIiwic2NwIjoib3BlbmlkIHByb2ZpbGUgVXNlci5SZWFkIGVtYWlsIERvbWFpbi5SZWFkV3JpdGUuQWxsIiwic3ViIjoiNEFZV2hFVzlLYzNhLWRSajJpUWsxR0YyN0R5WWk3RG1pU2xSV3RIUWxfYyIsInRlbmFudF9yZWdpb25fc2NvcGUiOiJFVSIsInRpZCI6IjA3ZTFkNjdkLWYzZWItNGE2MC1iNzUxLTdhMDIzMmMzZTFmYSIsInVuaXF1ZV9uYW1lIjoidWNhdGFsYW5vQFRFU1QxMzM5NTIyOWFydWJhaXQwMDgub25taWNyb3NvZnQuY29tIiwidXBuIjoidWNhdGFsYW5vQFRFU1QxMzM5NTIyOWFydWJhaXQwMDgub25taWNyb3NvZnQuY29tIiwidXRpIjoidlhyb3NydFg1azZkN0xpLWVsQzFBQSIsInZlciI6IjEuMCIsIndpZHMiOlsiNjJlOTAzOTQtNjlmNS00MjM3LTkxOTAtMDEyMTc3MTQ1ZTEwIiwiYjc5ZmJmNGQtM2VmOS00Njg5LTgxNDMtNzZiMTk0ZTg1NTA5Il0sInhtc19jYyI6WyJDUDEiXSwieG1zX3NzbSI6IjEiLCJ4bXNfc3QiOnsic3ViIjoiMVhNbnFITlAySU9TTFMwSm1CQUN5cDVBX1hnRXlDOWpCMnd5ci1RU0FZUSJ9LCJ4bXNfdGNkdCI6MTcxNjgxMjYyMiwieG1zX3RkYnIiOiJFVSJ9.Ju-jEhwlgfYSvYACLPEjHGvNE683Tu0ToNHQHCa9a20bDkLd-R--Yaa9xHnTgrMcWYFITXAgTt8ps-asrwQkeNSOIIeyTA8a6G41EzEzmt3d77zw2I6DnW8_PBIYbgQs97NBJMbdLWrMFup9ccvwPsTFFGpZMosHfVmGAvHfK-8p6Vh_kna_hisjViaI0jtR_VMssq93YzYCvpO8CMDKa_cGZobqH9RWDYX4NkzKyuA9kQOXD8wiKqMp8-4Xy_jBXTUSwKelYb3HRg8CkhBDxUpd0MJNYmuO1EFfsFCj-Snh3dTBLidTdoxeTahuBuGuZbgYY6jQ8YQw2NTHsE3qqw");
                //string delegatedAdminRelationship = "f589e758-da03-4b55-a821-6f81cbfd5c81-a864042c-892c-4667-afd9-b8a2231f0d68";
                //string groupId = /*Ex AdminAgent*/"1b2e1450-746e-4f7b-a541-549e1f2d9c9d";
                ResultWithException<bool> test = graph.VerifyDomainAsync("afbmulti-testurb01.aruba365.it").Result;
            }
            catch (Exception e)
            {
                throw e;
            }

        }
        [TestMethod]
        public void test1()
        {
            try
            {
                var item = new Aruba.Managment.DAL.Contexts.USP_Office365RefreshTokens_Get_Valid_Result { CreatedOnUtc = DateTime.Now, ID = 25, Value = "g7do3g/U8Bjmw/x5mZOkoefHBNPilaFoXdHSXKZErnK5/I7Ah8RmdC2Qk8noMbP/RBeOiOG5eXWmCb1A+OoNs6x14FDPY+bjpxYWk5lMXJ68CiOAIaN78kXtuNZr3TsGXAld56HZwHGpLVyMZTfl0wjt6nxIdpHurUsRvtT58xKwBdeRaOMNRdYHQlvZM/YqYaA96GvKm0FezhZduOLww1Nng1yvuttJcRnMcBwccH+uACRWVjkoflqYjUKhyjclfW5zLv2hMAVxcqnvmh6gUhlLJSZhPQ70mkPt+vLNYcuZz01TWee9ngEDAgBwZbnqmKSaQcpQwIos/gGHSym5/QS4fKCHd3cN1az1k6L4M/wLnbEa2ZhVTPUxpBV8XoKB2eYnB4rPRBeVKoII/F+29eX1GWTCpyELRqGIElxJCWodR21Rp52u1rcOW5xGx1TRqCXUiP9WvkMseW0XpphZ4yj2RfR868pveeo3ChWff2A+EKIHk7l5GJN70q9PAFoBcKlt09ZYO94mSVAyLqzAC1eoJarrTKUcc8EpM6WlazCaLLDdbkuXkQhUlWrKt3/8NThpA5GYZPJr1BbsCWvCKEoRc3P1hpwj8KZmGpOPGcg3zAIvkESvOz7gOvEYkqnagCm1lj9HJ+T+Lv6wPUkfDLDeWzGIf/kwL23lrTndisYCunffRupBc3nxsVsL8R0xDOhUu2f9xmnWzblMKYKymehXhWKm/IJ4tRhs6bR37cchyBTURlzFvTK/K5od/b4PyaGQGXiq80Kq3O9ZgIutdTsSGm0IOgDOJDIPRZo3tc5/+b5KgsYeFf8dIDbwiuMf1OvKHHAXOnnYTzeUJ8sPDj4nVSIKnx+eEcpZSVr52HTlDLe4YZoceXWnxJlPj0OF9ut0i0u2zKs5emkX4vSJSWbOXkkDrvFQRuFeov6dE7ulZe6OFxYlPQK/guNewoBNJ1OjKWO04A2rsMGU25N6kEcdFjJZl/sN0KYMbLdJSXvUBy3arZDFDG4qax+sepM+DpGCEal8jQLE4M8gxyrbOhmVNS+SdYnlMIPxZqoyZpyGWvRRXHcRkeVW+3T7aXxeIh2dIqQ313DRqYTqRMj9PwFmCg0mwbzq/4qpI4ejffvd4yY/LKkbdZt3A5cpLoYtOenpB/NhZrg7lISJ0WmMITc2Fg7DKIpN0dAvzW5XsuqAfe9GaK+q95PALJmpMq2Ufjigv+CAa+bpUHPucdojkg==" };
                if (item != null)
                {
                    var secureData = new SecureString()
                    {
                        IsCrypted = true,
                        SecureData = item.Value
                    };

                    var testo = new Office365RefreshToken()
                    {
                        ID = item.ID,
                        Value = secureData.GetClearTextValue(),
                        CreatedOnUtc = item.CreatedOnUtc
                    };
                }

                var provisioningConfig = new ProvisioningConfig
                {
                    Office365DomainNameTemplate = ConfigurationManager.AppSettings["Office365DomainNameTemplate"], // timestamp, testtimestamp, arubaloginid
                    Office365PartnerCountry = ConfigurationManager.AppSettings["Office365PartnerCountry"],
                    AssignLicenseToCustomerAdminUser = bool.Parse(ConfigurationManager.AppSettings["AssignLicenseToCustomerAdminUser"]),
                    CustomerAdminUserRoles = new[] {
                    Office365DirectoryRoles.ServiceAdministrator,
                    Office365DirectoryRoles.ExchangeAdministrator,
                    Office365DirectoryRoles.SkypeAdministrator,
                    Office365DirectoryRoles.SharePointAdministrator,
                    Office365DirectoryRoles.UserAccountAdministrator,
                },
                    MaxSafeRetrieveTries = 1,
                    SleepDelay = 2000
                };

                var credentials = new PartnerAppAndUserCredentials
                {
                    PartnerTenantId = "a864042c-892c-4667-afd9-b8a2231f0d68",
                    ApplicationId = "97979926-e053-433c-b47a-cfe0893faf70",
                    ApplicationSecret = "~TPTBs2.K42-78X57FISlUs2rEdQEu.~a2",
                    RefreshToken = "0.ARAALARkqCyJZ0av2biiIx8NaCaZl5dT4DxDtHrP4Ik_r3AQAPY.AgABAAEAAAAmoFfGtYxvRrNriQdPKIZ-AgDs_wUA9P9AEfAz2GJrUome34yY-k4wjLNaOZi-Smg3rNV2bN4aEDILL3Om8_gSxtMn3ScQW6t3hHgppPVyYp2HX9gypbyvCCQ2-4456Q3a2ZcFlNx69MVK4-oUfUBEb9TmZpX6ggRyOw_Jd9O2nSRN7wBq-LmM-IaEh9Tfr4vjCv6wJmnp7sSljBgSD2AkyfMX5AM9lsPtjjTwwXjmFFhwgQDUV0OF6ckkTj2s6wc86jqtXG672KBLV1MmXYRxWAjxc4qtzv7JohgaVEmmbA5xdh5gK9vjPJwCOUEYfEwv-iPXkcZbbSZP7yYlSkEffaSyAOx20Jqr_Y-5Zp0zUBMEjLfWuhdlWPi6ymNnXjf-O3xKLc2vCQDbtS8DbLT1j1DZRrZZV7JpQ9kXyjJszMV_gxF47xg2JSzXcg3TGQqiQycxc9XdoGfQD47TOh29X8CZnnlgcwlD8PEHFnoofkmsAhIIIwZHIDKNatnO-IY6f4KA_J8st2akpzmLiXTq1YB75_WUqTtxumne1HQBWgFuux-ymID5OI83JpOgPAgYn8AufNQ_wAHbpiH--bM55kdLFSeTdQdqGwI86_mLdFo21Stj0FcKC0Ti7i_jSaUkwW95ErI89utJsa__mzINqlEjv12q7ph6kX6vcGlwhubozrujkI0M--OizD0LQuwqaXYgYaRoOB-Fe6DA81RlYfWdCZAuB2FFBAwscNxjIdTOZJkgZ-amNgNWKAs6vHiLml5CExXzilhAJx1haQhq1I_7HY6UNSIBjV4LPtNrmbcV_vnuw8H25gQ6ByObSZGB4mngEiDX"
                };
                //var accessToken = PartnerCenterUtil.LoginToNewGraph(credentials).Result.Item1;
                var graph = new GraphApiService(/*accessToken*/"eyJ0eXAiOiJKV1QiLCJub25jZSI6IlpnMDNua08tWTRYb1MwbjlmVGlPYUlqMm11blh6clg1ZFdUYUlZTVJ0cDQiLCJhbGciOiJSUzI1NiIsIng1dCI6IjVCM25SeHRRN2ppOGVORGMzRnkwNUtmOTdaRSIsImtpZCI6IjVCM25SeHRRN2ppOGVORGMzRnkwNUtmOTdaRSJ9.eyJhdWQiOiJodHRwczovL2dyYXBoLm1pY3Jvc29mdC5jb20iLCJpc3MiOiJodHRwczovL3N0cy53aW5kb3dzLm5ldC9hODY0MDQyYy04OTJjLTQ2NjctYWZkOS1iOGEyMjMxZjBkNjgvIiwiaWF0IjoxNzA1NDE2MzE3LCJuYmYiOjE3MDU0MTYzMTcsImV4cCI6MTcwNTQyMDIxNywiYWlvIjoiRTJWZ1lFZzhPamsvOWVQRW16TmI1OTJmZGVSWUFBQT0iLCJhcHBfZGlzcGxheW5hbWUiOiJQYXJ0bmVyIENlbnRlciBOYXRpdmUgQVBQIiwiYXBwaWQiOiI5Nzk3OTkyNi1lMDUzLTQzM2MtYjQ3YS1jZmUwODkzZmFmNzAiLCJhcHBpZGFjciI6IjEiLCJpZHAiOiJodHRwczovL3N0cy53aW5kb3dzLm5ldC9hODY0MDQyYy04OTJjLTQ2NjctYWZkOS1iOGEyMjMxZjBkNjgvIiwiaWR0eXAiOiJhcHAiLCJvaWQiOiI0YTYzNWIzMS05ZGQxLTRkNTgtYmIzZS0zYzIyYWM1YmIyN2MiLCJyaCI6IjAuQVJBQUxBUmtxQ3lKWjBhdjJiaWlJeDhOYUFNQUFBQUFBQUFBd0FBQUFBQUFBQUFRQUFBLiIsInJvbGVzIjpbIkRvbWFpbi5SZWFkV3JpdGUuQWxsIiwiU2l0ZXMuUmVhZC5BbGwiLCJVc2VyLlJlYWQuQWxsIiwiQXBwbGljYXRpb24uUmVhZC5BbGwiLCJEZWxlZ2F0ZWRBZG1pblJlbGF0aW9uc2hpcC5SZWFkLkFsbCIsIlJvbGVNYW5hZ2VtZW50LlJlYWQuRGlyZWN0b3J5IiwiQXBwbGljYXRpb24uUmVhZFdyaXRlLkFsbCIsIkdyb3VwLlJlYWQuQWxsIiwiRGlyZWN0b3J5LlJlYWRXcml0ZS5BbGwiLCJHcm91cC5SZWFkV3JpdGUuQWxsIiwiRGlyZWN0b3J5LlJlYWQuQWxsIiwiR3JvdXBNZW1iZXIuUmVhZC5BbGwiLCJEZWxlZ2F0ZWRBZG1pblJlbGF0aW9uc2hpcC5SZWFkV3JpdGUuQWxsIiwiUm9sZU1hbmFnZW1lbnQuUmVhZFdyaXRlLkRpcmVjdG9yeSJdLCJzdWIiOiI0YTYzNWIzMS05ZGQxLTRkNTgtYmIzZS0zYzIyYWM1YmIyN2MiLCJ0ZW5hbnRfcmVnaW9uX3Njb3BlIjoiRVUiLCJ0aWQiOiJhODY0MDQyYy04OTJjLTQ2NjctYWZkOS1iOGEyMjMxZjBkNjgiLCJ1dGkiOiI1aDBlX3kxSkYwdWNRSTltUDFVaUFBIiwidmVyIjoiMS4wIiwid2lkcyI6WyIwOTk3YTFkMC0wZDFkLTRhY2ItYjQwOC1kNWNhNzMxMjFlOTAiXSwieG1zX3RjZHQiOjE0NDM2OTAzMDcsInhtc190ZGJyIjoiRVUifQ.NhTNXJaWfw15hcMgJ9dO_Vw6GQ9YRLDIPb9W0slAcplfj605Ez4k8d6hHgVg7e4b2gv-UR9bF_o9Jr30eN4bRbfoxmS6FgsZ7su8Ef_j6z0Nt4rajOeva2wNzntive2Q1XGnC1SnU_wMo4oiDr8KaQtQCDh7wU5fs7E0AsJDRf7A4pHHW-kbirahuCMUaOX_dbgrhR6cfBrky8z00uBFC8hNmTFJYybkNGWkLOTxJ_eXCUmMa38BgOqNlYRPl1rtviQy_t2pe2iXIwndpMlac58ciNMNNAJf8CxCJ5UL3ufqWyppLWwOtct0jvBdsIKJz5NehHBZRIzZmYNt3NqpOQ");
                //graph.Test().Wait();
                //var test = new List<string>() {"62e90394-69f5-4237-9190-012177145e10" };
                //graph.SetUserRoles(test, "e0b8ff23-879d-4ec8-b2be-96a47cfc6e3f").Wait();
                //var test2 = graph.GetUsersAsync().Result;
                //var test2 = graph.GetUserByUserPrincipalNameAsync("resamenre@testinoooooo.onmicrosoft.com").Result;
                //var test = graph.GetVerificationDnsRecordsAsync("ArubaTestSetDefault2.com").Result;
                var office365 = new Office365Provisioning(credentials, provisioningConfig);
                var test = graph.GetAllDelegatedAdminRelationshipsAsync().Result;
                graph.AddUserToDirectoryRoleAsync("02e26bb4-989f-40ad-b27c-4ddcb613c017", "37059b39-9bd1-493f-bfce-6ef59e629581").Wait();
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        //[TestMethod]
        //public ConcurrentBag<QuadraturaEstrazioneDatiAruba> ExtractArubaOffice365FromXls()
        //{
        //    try
        //    {
        //        //ConcurrentBag<Exception> exceptions = new ConcurrentBag<Exception>();
        //        //string DefaultCompanyCode = ConfigurationManager.AppSettings.Get("DefaultCompanyCode");
        //        //string DefaultLogin = ConfigurationManager.AppSettings.Get("DefaultLogin");
        //        //var UserContext = GetUserContext(DefaultCompanyCode, DefaultLogin);
        //        //DELIVERY_ReadModelInterface deliveryReadModel = new DELIVERY_ReadModelInterface(UserContext);
        //        //TECHNO_CUST_ReadModelInterface technoCustRM = new TECHNO_CUST_ReadModelInterface(UserContext);
        //        //CUST_ReadModelInterface custReadModelInterface = new CUST_ReadModelInterface(UserContext);
        //        //QuadratureOffice365ArubaService arubaEstrazioniService = new QuadratureOffice365ArubaService(deliveryReadModel, technoCustRM, custReadModelInterface);

        //        ConcurrentBag<QuadraturaEstrazioneDatiAruba> estrazioni = new ConcurrentBag<QuadraturaEstrazioneDatiAruba>();
        //        List<string> AllColumns = new List<string>
        //        {
        //            "LoginID",
        //            "UsernameAruba",
        //            "TenantId",
        //            "IdSottoscrizione",
        //            "PacchettoAcquistato",
        //            "DataAttivazione",
        //            "DataScadenza",
        //            "DominioPrimario",
        //            "IdUtenteAmministratore",
        //            "NumeroLicenzeAcquistate",
        //            "StatoSottoscrizione",
        //            "ServiceStatusID",
        //            "IDTipoUtenteAnagrafica",
        //            "Nome",
        //            "CognomeRS",
        //            "Cognome"
        //        };
        //        var path = Path.Combine("C:\\Users\\Samuele Di Patti\\Downloads\\test", "Cartel1.xlsx");
        //        byte[] xlsByte = File.ReadAllBytes(path);
        //        var excelReader = new ExcelReader(xlsByte, AllColumns);
        //        excelReader.PrepareReader();
        //        var result = excelReader.getAll<ExtractXlsAruba>();

        //        foreach (var estrazioneOfficeSQL in result)
        //        {
        //            QuadraturaEstrazioneDatiAruba estrazione = new QuadraturaEstrazioneDatiAruba();
        //            estrazione.TenantId = estrazioneOfficeSQL.TenantId?.Replace(" ", "").ToLower()?.Trim();
        //            estrazione.IdSottoscrizione = estrazioneOfficeSQL.IdSottoscrizione?.Replace(" ", "").ToLower()?.Trim();
        //            estrazione.PacchettoAcquistato = estrazioneOfficeSQL.PacchettoAcquistato?.Replace(" ", "").Replace("_", "").ToLower()?.Trim();
        //            try { if (estrazioneOfficeSQL.DataAttivazione != null) estrazione.DataAttivazione = DateTime.Parse(estrazioneOfficeSQL.DataAttivazione.Trim()); } catch { }
        //            try { if (estrazioneOfficeSQL.DataScadenza != null) estrazione.DataScadenza = DateTime.Parse(estrazioneOfficeSQL.DataScadenza.Trim()); } catch { }
        //            try { if (estrazioneOfficeSQL.NumeroLicenzeAcquistate != null) estrazione.NumeroLicenzeAcquistate = int.Parse(estrazioneOfficeSQL.NumeroLicenzeAcquistate.Trim()); } catch { }
        //            //estrazione.DataAttivazione = DateTime.Parse(estrazioneOfficeSQL.DataAttivazione);
        //            //estrazione.DataScadenza = DateTime.Parse(estrazioneOfficeSQL.DataScadenza);
        //            //estrazione.NumeroLicenzeAcquistate = int.Parse(estrazioneOfficeSQL.NumeroLicenzeAcquistate);
        //            estrazione.DominioPrimario = estrazioneOfficeSQL.DominioPrimario?.Trim();
        //            estrazione.IdUtenteAmministratore = estrazioneOfficeSQL.IdUtenteAmministratore?.Replace(" ", "").ToLower()?.Trim();
        //            estrazione.StatoSottoscrizione = estrazioneOfficeSQL.StatoSottoscrizione?.Trim();
        //            estrazione.UsernameAruba = estrazioneOfficeSQL.UsernameAruba?.Trim();
        //            estrazione.ServiceStatusID = (Office365Statuses?)estrazioneOfficeSQL.ServiceStatusID.ToIntNull();
        //            estrazione.DominioMnemonico = null;

        //            estrazioneOfficeSQL.IDTipoUtenteAnagrafica = String.IsNullOrWhiteSpace(estrazioneOfficeSQL.IDTipoUtenteAnagrafica) ? null : estrazioneOfficeSQL.IDTipoUtenteAnagrafica;

        //            bool doesntHasRagioneSociale = estrazioneOfficeSQL.IDTipoUtenteAnagrafica?.ToIntNull() == (int)Aruba.Business.DTO.Enums.SubjectLegalType.Individual || estrazioneOfficeSQL.IDTipoUtenteAnagrafica?.ToIntNull() == (int)Aruba.Business.DTO.Enums.SubjectLegalType.Freelance;
        //            estrazione.Nome = estrazioneOfficeSQL.Nome?.Trim();
        //            estrazione.RagioneSociale = doesntHasRagioneSociale && estrazioneOfficeSQL.IDTipoUtenteAnagrafica != null ? "" : estrazioneOfficeSQL.CognomeRS;
        //            estrazione.CognomeRS = estrazioneOfficeSQL.CognomeRS?.Trim();
        //            if (estrazioneOfficeSQL.Cognome != null)
        //                estrazione.Cognome = estrazioneOfficeSQL.Cognome?.Trim();
        //            if (doesntHasRagioneSociale)
        //                estrazione.Cognome = estrazioneOfficeSQL.CognomeRS?.Trim();

        //            estrazioni.Add(estrazione);
        //        }

        //        //var estrazioni = arubaEstrazioniService.ExtractArubaOffice365(out exceptions);

        //        //return estrazioni;
        //        return estrazioni;
        //    }
        //    catch (Exception e)
        //    {
        //        throw e;
        //    }
        //}

        [TestMethod]
        public ConcurrentBag<QuadraturaEstrazioneDatiOffice365> GetOffice365Quadrature()
        {
            try
            {
                ConcurrentBag<Exception> exceptionList = new ConcurrentBag<Exception>();
                var provisioningConfig = new ProvisioningConfig
                {
                    Office365DomainNameTemplate = ConfigurationManager.AppSettings["Office365DomainNameTemplate"], // timestamp, testtimestamp, arubaloginid
                    Office365PartnerCountry = ConfigurationManager.AppSettings["Office365PartnerCountry"],
                    AssignLicenseToCustomerAdminUser = bool.Parse(ConfigurationManager.AppSettings["AssignLicenseToCustomerAdminUser"]),
                    CustomerAdminUserRoles = new[] {
                    Office365DirectoryRoles.ServiceAdministrator,
                    Office365DirectoryRoles.ExchangeAdministrator,
                    Office365DirectoryRoles.SkypeAdministrator,
                    Office365DirectoryRoles.SharePointAdministrator,
                    Office365DirectoryRoles.UserAccountAdministrator,
                },
                    MaxSafeRetrieveTries = 1,
                    SleepDelay = 2000
                };

                var credentials = new PartnerAppAndUserCredentials
                {
                    PartnerTenantId = "a864042c-892c-4667-afd9-b8a2231f0d68",
                    ApplicationId = "97979926-e053-433c-b47a-cfe0893faf70",
                    ApplicationSecret = "~TPTBs2.K42-78X57FISlUs2rEdQEu.~a2",
                    RefreshToken = "0.ARAALARkqCyJZ0av2biiIx8NaCaZl5dT4DxDtHrP4Ik_r3DfACw.AgABAwEAAADW6jl31mB3T7ugrWTT8pFeAwDs_wUA9P81Rj8L2VLdDkxVIjlscSEndh55ktyzMz0A8gbtI0pQdXZwn6X-TS3NTyVqyyJDBOCbWTDowYxU_B3OQTuoo9OiUWQYJTwGKA-rM7JOSYUOKlM9x07XdGtbN_-QtU9HxvU9aqr6qrUfoY7tt7e3ine5oj7rjENOeyx1z8JxskWvxOIYkLssf4wnVvLEDbbJKgcqdmangIb7fCVQDqP5pSqJHWQV4xhNUTOSL0O---rXD6T6mdLhjsCREBnbZTEHBcc2juSJ5fdMgpamMQI37h36xa01ytXZLYFL95kSThVPVEgbTNyV0Xg75ah7kAtXNkMxxHrtNsUQ0E4Oy_zia1KrwN2rfFLPIW4B1RNKLD61S-bblzIwlySBawZEc5CkgMxKELcwmKPKZTg5yArpiT7VNClcKwihIcpkHwO3-YEfJSFDVwmLuLXlicyGXVUBCKiaTPxp1gtZyJvaGfH_nktRZjLc76q92Xly-ebGtnd-L6A-DwIt9KyHJA16JcnhMUQ_4bdlIuJneUv2XZ-YTumle-ZYvvVkulvcvFQZBQW82BhqtkXtlwRYrwXxM4ZmCWB4EbRpVveOowMR62W3kt-_pApRvCdK9i1j1N3IEkI4aVMF1ydvlYivRb14-rzdQ8yLMUA4T-8trg1_0Tj8dMWIynSxP63esHFX_VWMr6uu60708de27HnvCIHWJEHXYhsY5mbbLGmcEqTlUoXUzjHVSVQKSugUFGaCiz_aAjlk3ZeFQuVnbUdVQANtnThRZNzOtzDUloRm_ywni2-OyA"
                };

                /*
                 * | ATTENTION!!!!! |
                 * Put a breakpoint on the set of the variable "tokenResult" in the costructor of Office365Provisioning, run and, when VS go to the breakpoint, go to the bottom of the costructor.
                 * 
                 * If you dont' do this the code will throw an Exception
                 */

                var office365 = new Office365Provisioning(credentials, provisioningConfig);
                var estrazioni = office365.GetEstrazioniQuadrature(out exceptionList);
                //Assert.IsTrue(true, $"Estratti Office365 con {exceptionList.Count} errori");
                return estrazioni;
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        [TestMethod]
        public void DeleteAllCustomers()
        {
            var credentials = new PartnerAppAndUserCredentials
            {
                PartnerTenantId = "a864042c-892c-4667-afd9-b8a2231f0d68",
                ApplicationId = "97979926-e053-433c-b47a-cfe0893faf70",
                ApplicationSecret = "~TPTBs2.K42-78X57FISlUs2rEdQEu.~a2",
                RefreshToken = "0.ARAALARkqCyJZ0av2biiIx8NaCaZl5dT4DxDtHrP4Ik_r3DfACw.AgABAwEAAADW6jl31mB3T7ugrWTT8pFeAwDs_wUA9P81Rj8L2VLdDkxVIjlscSEndh55ktyzMz0A8gbtI0pQdXZwn6X-TS3NTyVqyyJDBOCbWTDowYxU_B3OQTuoo9OiUWQYJTwGKA-rM7JOSYUOKlM9x07XdGtbN_-QtU9HxvU9aqr6qrUfoY7tt7e3ine5oj7rjENOeyx1z8JxskWvxOIYkLssf4wnVvLEDbbJKgcqdmangIb7fCVQDqP5pSqJHWQV4xhNUTOSL0O---rXD6T6mdLhjsCREBnbZTEHBcc2juSJ5fdMgpamMQI37h36xa01ytXZLYFL95kSThVPVEgbTNyV0Xg75ah7kAtXNkMxxHrtNsUQ0E4Oy_zia1KrwN2rfFLPIW4B1RNKLD61S-bblzIwlySBawZEc5CkgMxKELcwmKPKZTg5yArpiT7VNClcKwihIcpkHwO3-YEfJSFDVwmLuLXlicyGXVUBCKiaTPxp1gtZyJvaGfH_nktRZjLc76q92Xly-ebGtnd-L6A-DwIt9KyHJA16JcnhMUQ_4bdlIuJneUv2XZ-YTumle-ZYvvVkulvcvFQZBQW82BhqtkXtlwRYrwXxM4ZmCWB4EbRpVveOowMR62W3kt-_pApRvCdK9i1j1N3IEkI4aVMF1ydvlYivRb14-rzdQ8yLMUA4T-8trg1_0Tj8dMWIynSxP63esHFX_VWMr6uu60708de27HnvCIHWJEHXYhsY5mbbLGmcEqTlUoXUzjHVSVQKSugUFGaCiz_aAjlk3ZeFQuVnbUdVQANtnThRZNzOtzDUloRm_ywni2-OyA"
            };
            var provisioningConfig = new ProvisioningConfig
            {
                Office365DomainNameTemplate = ConfigurationManager.AppSettings["Office365DomainNameTemplate"], // timestamp, testtimestamp, arubaloginid
                Office365PartnerCountry = ConfigurationManager.AppSettings["Office365PartnerCountry"],
                AssignLicenseToCustomerAdminUser = bool.Parse(ConfigurationManager.AppSettings["AssignLicenseToCustomerAdminUser"]),
                CustomerAdminUserRoles = new[] {
                    Office365DirectoryRoles.ServiceAdministrator,
                    Office365DirectoryRoles.ExchangeAdministrator,
                    Office365DirectoryRoles.SkypeAdministrator,
                    Office365DirectoryRoles.SharePointAdministrator,
                    Office365DirectoryRoles.UserAccountAdministrator,
                },
                MaxSafeRetrieveTries = 1,
                SleepDelay = 2000
            };
            var office365 = new Office365Provisioning(credentials, provisioningConfig);
            //office365.AddRuleGlobalAdmin("6935e0b4-8865-49e4-b99e-8492bc192f8c", "08272662-54ec-43d8-9322-fc312c382dc8");
            office365.DeleteAllCustomer();
        }

        [TestMethod]
        public void CreateHtmlFromQuadrature()
        {
            try
            {
                List<QuadraturaOffice365> quadrature = GetMokQuadrature();
                //Chiamo il servizio
                byte[] data = QuadraturaOffice365Service.CreateHtmlQuadrature(quadrature);
                string filePath = @"C:\Users\Samuele Di Patti\Downloads\test\quadraturaaa.zip";
                File.WriteAllBytes(filePath, data);
                Console.WriteLine("File salvato correttamente come .zip: " + filePath);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        [TestMethod]
        public void InviaAllegato()
        {
            try
            {

                List<QuadraturaOffice365> quadrature = GetMokQuadrature();
                var attachmentByte = QuadraturaOffice365Service.CreateHtmlQuadrature(quadrature);

                //Creo ed invio la mail
                Guid attachmentGuid = Notifications.NotificationsCaller.UploadTempAttachment(attachmentByte, $"Quadrature_{DateTime.Now.ToString("dd_MM_yyyy")}.ip");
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
                        1),

                    new Notifications.Parameter("NUMERODISCREPANZE",
                       3)

                };

                Notifications.NotificationsCaller.SendNotification(
                    notificationServiceType, notificationType, recipients, notificationsParameters,
                    "IT", null, null, attachments);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private List<QuadraturaOffice365> GetMokQuadrature()
        {
            //MOCK
            QuadraturaOffice365 instance1 = new QuadraturaOffice365
            {
                exception365 = new Exception("Ciao , sono un errore presente solo il test, sono lungo così puoi testarmi meglio"),
                IdAnagrafica = new Quadratura<string> { Value = "ABC123" },
                UsernameAruba = new Quadratura<string> { Value = "user123" },
                Nome = new Quadratura<string> { Value = "John" },
                Cognome = new Quadratura<string> { Value = "Doe" },
                RagioneSociale = new Quadratura<string> { Value = "ACME Corp" },
                IdTenantAruba = new Quadratura<string> { Value = "tenant123" },
                IdTenantMS365 = new Quadratura<string> { Value = "tenant456" },
                SubscriptionIdAruba = new Quadratura<string> { Value = "servizio1" },
                SubscriptionIdMS365 = new Quadratura<string> { Value = "servizio2" },
                IdUtenteAmministratoreAruba = new Quadratura<string> { Value = "admin123" },
                IdUtenteAmministratore365 = new Quadratura<string> { Value = "admin456" },
                StatoServizioAruba = new Quadratura<string> { Value = "Attivo" },
                StatoServizioMS365 = new Quadratura<string> { Value = "Attivo" },
                PacchettoAcquistatoAruba = new Quadratura<string> { Value = "Basic" },
                PacchettoAcquistatoMS365 = new Quadratura<string> { Value = "Business Premium" },
                NumeroLicenzeAruba = new Quadratura<int?> { Value = 10 },
                NumeroLicenzeMS365 = new Quadratura<int?> { Value = 20 },
                DataAttivazioneAruba = new Quadratura<DateTime?> { Value = DateTime.Now.AddDays(-7) },
                DataAttivazioneMS365 = new Quadratura<DateTime?> { Value = DateTime.Now.AddDays(-7) },
                DataScadenzaAruba = new Quadratura<DateTime?> { Value = DateTime.Now.AddYears(1) },
                DataScadenzaMS365 = new Quadratura<DateTime?> { Value = DateTime.Now.AddYears(1) },
                DominioPrimarioAruba = new Quadratura<string> { Value = "dominio1.com" },
                DominioPrimarioMS365 = new Quadratura<string> { Value = "dominio2.com" },
                DominioClienteAruba = new Quadratura<string> { Value = "dominio1" },
                DominioClienteMS365 = new Quadratura<string> { Value = "dominio2", HasDiscrepanza = true },
                NomeClienteMS365 = new Quadratura<string> { Value = "ACME Client" },

                DurataRinnovoAutomaticoAruba = new Quadratura<int?> { Value = 1 },
                DurataTermineMS365 = new Quadratura<string> { Value = "123" },
                FrequenzaFatturazioneMS365 = new Quadratura<string> { Value = "123" },
                RinnovoAutomaticoAruba = new Quadratura<bool?> { Value = true },
                RinnovoAutomaticoMS365 = new Quadratura<bool?> { Value = false },

            };

            var test = instance1.HasDiscrepanze;

            QuadraturaOffice365 instance2 = new QuadraturaOffice365
            {
                IdAnagrafica = new Quadratura<string> { Value = "ABC123" },
                UsernameAruba = new Quadratura<string> { Value = "user123" },
                Nome = new Quadratura<string> { Value = "John" },
                Cognome = new Quadratura<string> { Value = "Doe" },
                RagioneSociale = new Quadratura<string> { Value = "ACME Corp" },
                IdTenantAruba = new Quadratura<string> { Value = "tenant123" },
                IdTenantMS365 = new Quadratura<string> { Value = "tenant456" },
                SubscriptionIdAruba = new Quadratura<string> { Value = "servizio1", HasDiscrepanza = true },
                SubscriptionIdMS365 = new Quadratura<string> { Value = "servizio2" },
                IdUtenteAmministratoreAruba = new Quadratura<string> { Value = "admin123", HasDiscrepanza = true },
                IdUtenteAmministratore365 = new Quadratura<string> { Value = "admin456" },
                StatoServizioAruba = new Quadratura<string> { Value = "Attivo" },
                StatoServizioMS365 = new Quadratura<string> { Value = "Attivo" },
                PacchettoAcquistatoAruba = new Quadratura<string> { Value = "Basic" },
                PacchettoAcquistatoMS365 = new Quadratura<string> { Value = "Business Premium" },
                NumeroLicenzeAruba = new Quadratura<int?> { Value = 10 },
                NumeroLicenzeMS365 = new Quadratura<int?> { Value = 20 },
                DataAttivazioneAruba = new Quadratura<DateTime?> { Value = DateTime.Now.AddDays(-7) },
                DataAttivazioneMS365 = new Quadratura<DateTime?> { Value = DateTime.Now.AddDays(-7) },
                DataScadenzaAruba = new Quadratura<DateTime?> { Value = DateTime.Now.AddYears(1) },
                DataScadenzaMS365 = new Quadratura<DateTime?> { Value = DateTime.Now.AddYears(1) },
                DominioPrimarioAruba = new Quadratura<string> { Value = "dominio1.com" },
                DominioPrimarioMS365 = new Quadratura<string> { Value = "dominio2.com" },
                DominioClienteAruba = new Quadratura<string> { Value = "dominio1" },
                DominioClienteMS365 = new Quadratura<string> { Value = "dominio2" },
                NomeClienteMS365 = new Quadratura<string> { Value = "ACME Client" },
                DurataRinnovoAutomaticoAruba = new Quadratura<int?> { Value = 1 },
                DurataTermineMS365 = new Quadratura<string> { Value = "123" },
                FrequenzaFatturazioneMS365 = new Quadratura<string> { Value = "123" },
                RinnovoAutomaticoAruba = new Quadratura<bool?> { Value = true },
                RinnovoAutomaticoMS365 = new Quadratura<bool?> { Value = false },
            };
            QuadraturaOffice365 instance3 = new QuadraturaOffice365
            {
                exception365 = new Exception("ginopippo"),
                IdAnagrafica = new Quadratura<string> { Value = "ABC123" },
                UsernameAruba = new Quadratura<string> { Value = "user123" },
                Nome = new Quadratura<string> { Value = "John" },
                Cognome = new Quadratura<string> { Value = "Doe" },
                RagioneSociale = new Quadratura<string> { Value = "ACME Corp" },
                IdTenantAruba = new Quadratura<string> { Value = "tenant123" },
                IdTenantMS365 = new Quadratura<string> { Value = "tenant456" },
                SubscriptionIdAruba = new Quadratura<string> { Value = "servizio1" },
                SubscriptionIdMS365 = new Quadratura<string> { Value = "servizio2" },
                IdUtenteAmministratoreAruba = new Quadratura<string> { Value = "admin123", HasDiscrepanza = true },
                IdUtenteAmministratore365 = new Quadratura<string> { Value = "admin456", HasDiscrepanza = true },
                StatoServizioAruba = new Quadratura<string> { Value = "Attivo" },
                StatoServizioMS365 = new Quadratura<string> { Value = "Attivo" },
                PacchettoAcquistatoAruba = new Quadratura<string> { Value = "Basic" },
                PacchettoAcquistatoMS365 = new Quadratura<string> { Value = "Business Premium" },
                NumeroLicenzeAruba = new Quadratura<int?> { Value = 10 },
                NumeroLicenzeMS365 = new Quadratura<int?> { Value = 20 },
                DataAttivazioneAruba = new Quadratura<DateTime?> { Value = DateTime.Now.AddDays(-7) },
                DataAttivazioneMS365 = new Quadratura<DateTime?> { Value = DateTime.Now.AddDays(-7) },
                DataScadenzaAruba = new Quadratura<DateTime?> { Value = DateTime.Now.AddYears(1) },
                DataScadenzaMS365 = new Quadratura<DateTime?> { Value = DateTime.Now.AddYears(1) },
                DominioPrimarioAruba = new Quadratura<string> { Value = "dominio1.com" },
                DominioPrimarioMS365 = new Quadratura<string> { Value = "dominio2.com" },
                DominioClienteAruba = new Quadratura<string> { Value = "dominio1" },
                DominioClienteMS365 = new Quadratura<string> { Value = "dominio2" },
                NomeClienteMS365 = new Quadratura<string> { Value = "ACME Client" },
                DurataRinnovoAutomaticoAruba = new Quadratura<int?> { Value = 1 },
                DurataTermineMS365 = new Quadratura<string> { Value = "123" },
                FrequenzaFatturazioneMS365 = new Quadratura<string> { Value = "123" },
                RinnovoAutomaticoAruba = new Quadratura<bool?> { Value = true },
                RinnovoAutomaticoMS365 = new Quadratura<bool?> { Value = false },
            };
            QuadraturaOffice365 instance4 = new QuadraturaOffice365
            {
                exception365 = new Exception(),
                IdAnagrafica = new Quadratura<string> { Value = "ABC123" },
                UsernameAruba = new Quadratura<string> { Value = "user123" },
                Nome = new Quadratura<string> { Value = "John" },
                Cognome = new Quadratura<string> { Value = "Doe" },
                RagioneSociale = new Quadratura<string> { Value = "ACME Corp" },
                IdTenantAruba = new Quadratura<string> { Value = "tenant123" },
                IdTenantMS365 = new Quadratura<string> { Value = "tenant456" },
                SubscriptionIdAruba = new Quadratura<string> { Value = "servizio1" },
                SubscriptionIdMS365 = new Quadratura<string> { Value = "servizio2" },
                IdUtenteAmministratoreAruba = new Quadratura<string> { Value = "gino" },
                IdUtenteAmministratore365 = new Quadratura<string> { Value = "pino" },
                StatoServizioAruba = new Quadratura<string> { Value = "Attivo" },
                StatoServizioMS365 = new Quadratura<string> { Value = "Attivo" },
                PacchettoAcquistatoAruba = new Quadratura<string> { Value = "Basic" },
                PacchettoAcquistatoMS365 = new Quadratura<string> { Value = "Business Premium" },
                NumeroLicenzeAruba = new Quadratura<int?> { Value = 10 },
                NumeroLicenzeMS365 = new Quadratura<int?> { Value = 20 },
                DataAttivazioneAruba = new Quadratura<DateTime?> { Value = DateTime.Now.AddDays(-7) },
                DataAttivazioneMS365 = new Quadratura<DateTime?> { Value = DateTime.Now.AddDays(-7) },
                DataScadenzaAruba = new Quadratura<DateTime?> { Value = DateTime.Now.AddYears(1) },
                DataScadenzaMS365 = new Quadratura<DateTime?> { Value = DateTime.Now.AddYears(1) },
                DominioPrimarioAruba = new Quadratura<string> { Value = null },
                DominioPrimarioMS365 = new Quadratura<string> { Value = "dominio2.com" },
                DominioClienteAruba = new Quadratura<string> { Value = "dominio1" },
                DominioClienteMS365 = new Quadratura<string> { Value = "dominio2" },
                NomeClienteMS365 = new Quadratura<string> { Value = "ACME Client" },
                DurataRinnovoAutomaticoAruba = new Quadratura<int?> { Value = 1 },
                DurataTermineMS365 = new Quadratura<string> { Value = "123" },
                FrequenzaFatturazioneMS365 = new Quadratura<string> { Value = "123" },
                RinnovoAutomaticoAruba = new Quadratura<bool?> { Value = true },
                RinnovoAutomaticoMS365 = new Quadratura<bool?> { Value = false },
            };

            List<QuadraturaOffice365> quadrature = new List<QuadraturaOffice365>();
            quadrature.Add(instance1);
            quadrature.Add(instance2);
            quadrature.Add(instance3);
            quadrature.Add(instance4);
            return quadrature;
        }

        [TestMethod]
        public void TestSUM()
        {

            try
            {
                List<QuadraturaOffice365> quadrature = GetMokQuadrature();
                var test = quadrature.AsParallel().Sum(x => x.NumDiscreapanze);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        //[TestMethod]
        //public void Test()
        //{
        //    var gini = new List<Exception>();
        //    Task ginoTask = Task.Factory.StartNew(() =>
        //    {
        //        Task.Run(() => Parallel.ForEach(GetMokQuadrature(), s =>
        //        {
        //            Exception exception = new Exception();
        //            TestOut2(ex: out exception);
        //            gini.Add(exception);
        //        })).Wait();


        //        List<Exception> gino = new List<Exception>();
        //        TestOut(ex: out gino);
        //        gini.AddRange(gino);
        //    });
        //    Task.WaitAll(ginoTask);
        //    Console.Write("Lo sapevi?");
        //}
        ////public void TestOut(out List<Exception> ex)
        ////{
        ////    var gino = new List<Exception>();
        ////    gino.Add(new Exception("Sono gino"));
        ////    ex = gino;
        ////}
        //public void TestOut(out List<Exception> ex)
        //{
        //    var gino = new List<Exception>();
        //    var ginos = new Exception();
        //    TestOut2(ex: out ginos);
        //    gino.Add(ginos);
        //    ex = gino;
        //}
        //public void TestOut2(out Exception ex)
        //{
        //    ex = new Exception("Sono gino");
        //}
    }
    internal class ExtractXlsAruba
    {
        public string LoginID { get; set; }
        public string UsernameAruba { get; set; }
        public string TenantId { get; set; }
        public string IdSottoscrizione { get; set; }
        public string PacchettoAcquistato { get; set; }
        public string DataAttivazione { get; set; }
        public string DataScadenza { get; set; }
        public string DominioPrimario { get; set; }
        public string IdUtenteAmministratore { get; set; }
        public string NumeroLicenzeAcquistate { get; set; }
        public string StatoSottoscrizione { get; set; }
        public string ServiceStatusID { get; set; }
        public string IDTipoUtenteAnagrafica { get; set; }
        public string Nome { get; set; }
        public string CognomeRS { get; set; }
        public string Cognome { get; set; }
    }
}
