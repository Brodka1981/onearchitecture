using System;
using System.Collections.Generic;
using System.Web;
using Aruba.Business.DTO.ReverseDNS;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using System.Text.RegularExpressions;
using System.Linq;
using System.Reflection;
using Aruba.Interfaces.Cloud;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Type = System.Type;

namespace Aruba.WebApi.Cloud.Controllers.Abuse
{
    internal static class AbuseCloudValidatorsHelper
    {
        public static bool IsValidIP(string ip)
        {
            //Aggiunta seconda regex per gestire IPv6
            bool r = Regex.IsMatch(ip, @"^([0-9]{1,3}\.){3}[0-9]{1,3}$") || Regex.IsMatch(ip, @"^([0-9a-fA-F]{0,4}:){7}[0-9a-fA-F]{0,4}$");
            return r;
        }

        public static bool IsDateInTheFuture(DateTime? date)
        {
            return date.HasValue && date.Value > AbuseController.DateTimeNow;
        }

        internal static bool CheckDatesInTheFuture(object body, string fieldsToSkip = "")
        {
            bool r = true;
            foreach (PropertyInfo p in body.GetType().GetProperties())
            {
                if (string.IsNullOrEmpty(fieldsToSkip) || !fieldsToSkip.Split(char.Parse(",")).Where(x => string.Equals(x, p.Name, StringComparison.InvariantCultureIgnoreCase)).Any())
                    if (p.PropertyType == typeof(DateTime))
                    {
                        var tmp = (DateTime)p.GetValue(body);
                        if (tmp != null && IsDateInTheFuture(tmp))
                            r = false;
                    }
                    else if (p.PropertyType == typeof(DateTime?))
                    {
                        var tmp = (DateTime?)p.GetValue(body);
                        if (tmp != null && tmp.HasValue && IsDateInTheFuture(tmp.Value))
                            r = false;
                    }
            }
            return r;
        }

        public static AbuseCloudModel ValidateIDSegnalazione(int? iDSegnalazione, ApiControllerBase controller)
        {
            var readModel = new TECHNO_CLOUD_ReadModelInterface(controller.UserContext);
            return ValidateIDSegnalazione(iDSegnalazione, readModel);
        }

        public static AbuseCloudModel ValidateIDSegnalazione(int? iDSegnalazione, TECHNO_CLOUD_ReadModelInterface readModel)
        {
            if (!iDSegnalazione.HasValue || iDSegnalazione < 1)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_IDSEGNALAZIONE_NULL);

            var segnalazioni = readModel.GetAbuseCloud(new DTO.GetAbuseCloudRequest() { IDSegnalazione = iDSegnalazione.Value });
            if (segnalazioni.TotalItems != 1)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_SEND_MAIL_ID_SEGNALAZIONE_NOT_VALID);

            return segnalazioni.Items.First();
        }

        internal static Business.ReadModel.CloudComputing ValidateUsername(string username, TECHNO_CLOUD_ReadModelInterface readModel)
        {
            var user = readModel.GetClodComputingByUserName(username);
            if (user == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_SEND_MAIL_USER_NOT_VALID);
            return user;
        }

        internal static Business.ReadModel.CloudComputing ValidateUserID(int userID, ApiControllerBase controller)
        {
            var readModel = new TECHNO_CLOUD_ReadModelInterface(controller.UserContext);
            return ValidateUserID(userID, readModel);
        }

        internal static Business.ReadModel.CloudComputing ValidateUserID(int userID, TECHNO_CLOUD_ReadModelInterface readModel)
        {
            var user = readModel.GetCloudComputingByUserID(userID);
            if (user == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_SEND_MAIL_USER_NOT_VALID);
            return user;
        }

        internal static CloudServiceOwner ValidateUserDetail(int iDCloudComputing, TECHNO_CLOUD_ReadModelInterface readModel)
        {
            var userdetail = readModel.GetCloudOwner(iDCloudComputing);
            if (userdetail == null)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CREDITNOTIFICATION_CUSTOMERDETAILS_NOTFOUND);
            return userdetail;
        }

        internal static CloudCompanySettings ValidateCompany(int companyID, TECHNO_CLOUD_ReadModelInterface readModel)
        {
            var company = readModel.GetCloudCompanySettings(companyID);
            if (company == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_SEND_MAIL_COMPANY_ID_NOT_VALID);
            return company;
        }

        internal static AbuseNotaModel ValidateIDNota(int? idNota, ApiControllerBase controller)
        {
            var readModel = new TECHNO_CLOUD_ReadModelInterface(controller.UserContext);
            return ValidateIDNota(idNota, readModel);
        }

        public static AbuseNotaModel ValidateIDNota(int? idNota, TECHNO_CLOUD_ReadModelInterface readModel)
        {
            if (!idNota.HasValue || idNota < 1)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_NOTA_ID_MISSING);
            var note = readModel.GetAbuseCloudNotes(idNota, null);
            if (note.TotalItems != 1)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_NOTA_ID_WRONG);

            return note.Items.First();
        }

        public static void ValidateAbuseIPAddress(DTO.AbuseIPAddress body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_IP_MISSING);

            if (!IsValidIP(body.IPAddress))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_IPADDRESS_WRONG_FORMAT);

            if (!CheckDatesInTheFuture(body))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_DATE_IN_FUTURE);

            if (body.DataCenter == 0)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_IP_DATACENTER_MISSING);
        }

        public static void ValidateAbuseNota(DTO.AbuseNota body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_NOTA_MISSING);

            if (string.IsNullOrEmpty(body.Nota))
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_NOTA_TEXT_MISSING);

            if (string.IsNullOrEmpty(body.Operatore))
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_NOTA_OPERATORE_MISSING);
        }

        public static void ValidateAbuseCloud(DTO.AbuseCloud body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_BODY_NULL);

            if (!CheckDatesInTheFuture(body))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_DATE_IN_FUTURE);
        }

        internal static AbuseIPAddressModel ValidateIDIP(int? iDIP, ApiControllerBase controller)
        {
            var readModel = new TECHNO_CLOUD_ReadModelInterface(controller.UserContext);
            return ValidateIDIP(iDIP, readModel);
        }

        public static AbuseIPAddressModel ValidateIDIP(int? iDIP, TECHNO_CLOUD_ReadModelInterface readModel)
        {
            if (!iDIP.HasValue || iDIP < 1)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_IP_ID_MISSING);
            var ips = readModel.GetAbuseCloudIps(iDIP, null);
            if (ips.TotalItems != 1)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_IP_ID_WRONG);

            return ips.Items.First();
        }

        internal static void DataCancellazioneMustBeNull(AbuseCloudModel a)
        {
            if (a.DataCancellazione.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_DELETED);
            }
        }

        internal static void DataInvioMailAbusoMustBeNull(AbuseCloudModel a)
        {
            if (a.DataInvioMailAbuso.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_SEND_MAIL_ALREADY_SENT);
            }
        }

        internal static void DataInvioMailAbusoMustNotBeNull(AbuseCloudModel a)
        {
            if (!a.DataInvioMailAbuso.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_MAIL_NOT_SENT);
            }
        }

        internal static void StatoUtenteMustNotBe(CloudUser user, CloudUserStatus unwantedStatus)
        {
            if (user.Status == unwantedStatus)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_SET_USER_STATUS_NOT_VALID);
            }
        }

        internal static void StatoSegnalazioneMustNotBe(AbuseCloudModel segnalazione, int unwanted)
        {
            if (segnalazione.IDStatoSegnalazione == unwanted)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_WRONG_STATE);
            }
        }

        internal static void StatoSegnalazioneMustBe(AbuseCloudModel segnalazione, int wanted)
        {
            if (segnalazione.IDStatoSegnalazione != wanted)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_WRONG_STATE);
            }
        }
    }

    public class GetAbuseCloudValidator : ApiControllerValidatorBase<DTO.GetAbuseCloudRequest>
    {
        public GetAbuseCloudValidator(ApiControllerBase controller) : base(controller)
        { }

        public override void Validate(DTO.GetAbuseCloudRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_BODY_NULL);
            if (body.IDSegnalazione.HasValue && body.IDSegnalazione.Value < 0)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_IDSEGNALAZIONE_LESS_ZERO);
            if (body.IPAddresses != null && body.IPAddresses.Any())
            {
                foreach (var ip in body.IPAddresses)
                {
                    if (!AbuseCloudValidatorsHelper.IsValidIP(ip))
                        throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_IPADDRESS_WRONG_FORMAT);
                }
            }
            //if (!AbuseCloudValidatorsHelper.CheckDatesInTheFuture(body))
            //    throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_DATE_IN_FUTURE);
            if (body.DataCreazione != null)
            {
                //if (!AbuseCloudValidatorsHelper.CheckDatesInTheFuture(body.DataCreazione))
                //    throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_DATE_IN_FUTURE);
                if (body.DataCreazione.From.HasValue && body.DataCreazione.To.HasValue)
                {
                    if (body.DataCreazione.From.Value > body.DataCreazione.To.Value)
                        throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_DATACREAZIONE_WRONG_RANGE);
                }
            }
            if (body.IDsStatoSegnalazione != null && body.IDsStatoSegnalazione.Any())
            {
                foreach (var idStato in body.IDsStatoSegnalazione)
                {
                    if (!Enum.IsDefined(typeof(CloudAbuseStatus), idStato))
                        throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_IDSTATOSEGNALAZIONE_ENUM_NOT_DEFINED.AddPar(idStato.ToString()));
                }
            }
            if (body.PageNum < 0 || body.PageSize < 0)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_PAGINATION_WRONG_OPT);


            if (!string.IsNullOrEmpty(body.Sorting))
            {
                Type t = typeof(AbuseCloudModel);

                IList<PropertyInfo> props = new List<PropertyInfo>(t.GetProperties());

                var sortingValues = body.Sorting.Replace("-", "").Replace("+", "").Split(',');

                var checkSorting = sortingValues.Except(props.Select(x => x.Name)).ToList();

                if (checkSorting.Any())
                {
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_PAGINATION_WRONG_OPT.AddPar(string.Join(", ", checkSorting.ToArray())));
                }
            }
        }
    }

    public class GetAbuseCloudHistoryRequestValidator : ApiControllerValidatorBase<DTO.GetAbuseCloudHistoryRequest>
    {
        public GetAbuseCloudHistoryRequestValidator(ApiControllerBase controller) : base(controller)
        { }

        public override void Validate(DTO.GetAbuseCloudHistoryRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_BODY_NULL);
            if (body.IdSegnalazione.HasValue && body.IdSegnalazione.Value < 0)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_IDSEGNALAZIONE_LESS_ZERO);
            if (body.PageNum < 0 || body.PageSize < 0)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_PAGINATION_WRONG_OPT);
        }
    }

    public class AbuseCloudInsertRequestValidator : ApiControllerValidatorBase<DTO.AbuseCloud>
    {
        public AbuseCloudInsertRequestValidator(ApiControllerBase controller) : base(controller)
        { }

        public override void Validate(DTO.AbuseCloud body)
        {
            AbuseCloudValidatorsHelper.ValidateAbuseCloud(body);

            // attack type 1 'none' doesn't require ips
            // may setting enums for IDTipoAttacco could be usefull
            if ( body.IDTipoSegnalazione != 1 && (body.Ips == null || body.Ips.Count == 0))
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_IP_MISSING);
            }

            // validatin each incoming ip dto
            body.Ips?.ForEach(AbuseCloudValidatorsHelper.ValidateAbuseIPAddress);

            if (body.Note != null && body.Note.Count > 0)
            {
                foreach (var n in body.Note)
                    AbuseCloudValidatorsHelper.ValidateAbuseNota(n);
            }
        }
    }

    public class AbuseCloudModifyRequestValidator : ApiControllerValidatorBase<DTO.AbuseCloud>
    {
        public AbuseCloudModifyRequestValidator(ApiControllerBase controller) : base(controller)
        { }

        public override void Validate(DTO.AbuseCloud body)
        {
            AbuseCloudValidatorsHelper.ValidateAbuseCloud(body);
            AbuseCloudValidatorsHelper.ValidateIDSegnalazione(body.IDSegnalazione, Controller);
        }
    }

    public class AbuseCloudIPModifyRequestValidator : ApiControllerValidatorBase<DTO.AbuseIPAddress>
    {
        public AbuseCloudIPModifyRequestValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.AbuseIPAddress body)
        {
            AbuseCloudValidatorsHelper.ValidateAbuseIPAddress(body);
            AbuseCloudValidatorsHelper.ValidateIDSegnalazione(body.IDSegnalazione, Controller);
            AbuseCloudValidatorsHelper.ValidateIDIP(body.IDIp, Controller);
        }
    }

    public class AbuseCloudNotaModifyRequestValidator : ApiControllerValidatorBase<DTO.AbuseNota>
    {
        public AbuseCloudNotaModifyRequestValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.AbuseNota body)
        {
            AbuseCloudValidatorsHelper.ValidateAbuseNota(body);
            AbuseCloudValidatorsHelper.ValidateIDSegnalazione(body.IDSegnalazione, Controller);
            AbuseCloudValidatorsHelper.ValidateAbuseNota(body);

            if (body.IDNota == 0)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_NOTA_ID_MISSING);

            if (!AbuseCloudValidatorsHelper.CheckDatesInTheFuture(body))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_DATE_IN_FUTURE);
        }
    }

    public class AbuseCloudIPAddRequestValidator : ApiControllerValidatorBase<DTO.AbuseIPAddress>
    {
        public AbuseCloudIPAddRequestValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.AbuseIPAddress body)
        {
            AbuseCloudValidatorsHelper.ValidateAbuseIPAddress(body);
            AbuseCloudValidatorsHelper.ValidateIDSegnalazione(body.IDSegnalazione, Controller);

            if (body.IDIp != 0)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_IP_ID_MISSING);
        }
    }

    public class AbuseCloudNotaAddRequestValidator : ApiControllerValidatorBase<DTO.AbuseNota>
    {
        public AbuseCloudNotaAddRequestValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.AbuseNota body)
        {
            AbuseCloudValidatorsHelper.ValidateAbuseNota(body);
            AbuseCloudValidatorsHelper.ValidateIDSegnalazione(body.IDSegnalazione, Controller);

            if (body.IDNota != 0)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_NOTA_ID_MISSING);
        }
    }

    public class AbuseCloudIPDelRequestValidator : ApiControllerValidatorBase<int>
    {
        public AbuseCloudIPDelRequestValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(int body)
        {
            var ip = AbuseCloudValidatorsHelper.ValidateIDIP(body, Controller);
            if (ip.DataCancellazione.HasValue)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_IP_ALREADY_DELETED);
        }
    }

    public class AbuseCloudNotaDelRequestValidator : ApiControllerValidatorBase<int>
    {
        public AbuseCloudNotaDelRequestValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(int body)
        {
            var n = AbuseCloudValidatorsHelper.ValidateIDNota(body, Controller);
            if (n.DataCancellazione.HasValue)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_NOTA_ALREADY_DELETED);
        }
    }

    public class AbuseCloudDelRequestValidator : ApiControllerValidatorBase<int>
    {
        public AbuseCloudDelRequestValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(int body)
        {
            AbuseCloudModel segnalazione = AbuseCloudValidatorsHelper.ValidateIDSegnalazione(body, Controller);
            if (segnalazione != null && segnalazione.DataCancellazione.HasValue)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_ALREADY_DELETED);


            //da AbuseVM / Check Ordine
            //a Cancellazione logica
            //Stato = “Aperta”
            /*
            IDStatoSegnalazione Descrizione
            1   Aperto
            2   Invio mail abuso
            3   Sospensione(utente + risorse)
            4   Sospensione Soft(disconnessione scheda)
            5   Chiusa Positivo(riattiva l'utente)
            6   Chiusa Negativo(cancellazione utente)
            7   Cancellazione(cancellazione logica)
            */
            AbuseCloudValidatorsHelper.StatoSegnalazioneMustBe(segnalazione, 1);
        }
    }

    public class SetUserSuspendedValidator : ApiControllerValidatorBase<DTO.SetUserSuspendedAbuseRequest>
    {
        public SetUserSuspendedValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.SetUserSuspendedAbuseRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_BODY_NULL);

            if (body.IDSegnalazione <= 0)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_IDSEGNALAZIONE_LESS_ZERO);
            
            var reader = new TECHNO_CLOUD_ReadModelInterface(this.Controller.UserContext);

            var segnalazione = AbuseCloudValidatorsHelper.ValidateIDSegnalazione(body.IDSegnalazione, reader);

            if (body.SoftSuspend)
            {
                if (segnalazione.IDStatoSegnalazione == 4 || segnalazione.DataCancellazione.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_INVALID_OPERATION.AddPar(segnalazione.IDStatoSegnalazione, segnalazione.IDSegnalazione));
                }
            }
            else
            {
                if (segnalazione.IDStatoSegnalazione == 3 || segnalazione.DataCancellazione.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_INVALID_OPERATION.AddPar(segnalazione.IDStatoSegnalazione, segnalazione.IDSegnalazione));
                }
            }

            //Check user
            if (segnalazione.UserID != null)
            {
                var cloudComputingService = reader.GetClodComputingByUserName(segnalazione.Username);
                if (cloudComputingService.ServiceState != CloudServiceState.Active)
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_SET_USER_SUSPENDED_SERVICE_STATUS_NOT_VALID);

                var wsAdminInterface = new WsAdminReadInterface();
                var user = wsAdminInterface.GetCloudUserByID(cloudComputingService.UserID.Value);
                if (user.Status != CloudUserStatus.Active)
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_SET_USER_STATUS_NOT_VALID);

                AbuseCloudValidatorsHelper.StatoUtenteMustNotBe(user, CloudUserStatus.Deleted);
           }



            //da AbuseVM / Check Ordine
            //a Sospensione
            //StatoUtente≠Cancellato e DataCancellazione Null e Stato ≠ Sospensione
            AbuseCloudValidatorsHelper.DataCancellazioneMustBeNull(segnalazione);
            if (body.SoftSuspend)
            {
                AbuseCloudValidatorsHelper.StatoSegnalazioneMustNotBe(segnalazione, 4);
            }
            else
            {
                /*
                IDStatoSegnalazione	Descrizione
                1	Aperto
                2	Invio mail abuso
                3	Sospensione (utente + risorse)
                4	Sospensione Soft (disconnessione scheda)
                5	Chiusa Positivo (riattiva l'utente)
                6	Chiusa Negativo (cancellazione utente)
                7	Cancellazione (cancellazione logica)
                 */
                AbuseCloudValidatorsHelper.StatoSegnalazioneMustNotBe(segnalazione, 3);
            }
                
        }
    }

    public class SetAbuseBlockVMRequestValidator : ApiControllerValidatorBase<DTO.SetAbuseBlockVMRequest>
    {
        public SetAbuseBlockVMRequestValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.SetAbuseBlockVMRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_BODY_NULL);

            if (body.IDSegnalazione <= 0)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_IDSEGNALAZIONE_LESS_ZERO);

            var reader = new TECHNO_CLOUD_ReadModelInterface(this.Controller.UserContext);

            var segnalazione = AbuseCloudValidatorsHelper.ValidateIDSegnalazione(body.IDSegnalazione, reader);

            if (segnalazione.DataCancellazione.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_INVALID_OPERATION.AddPar(segnalazione.IDStatoSegnalazione, segnalazione.IDSegnalazione));
            }

            //Check TipoSegnalazione
            if (segnalazione.Ips == null || !segnalazione.Ips.Any()) // IDTipoSegnalazione != 2)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_WRONG_TICKET_TYPE);
            }
        }
    }

    public class SetCloseGracefullyRequestValidator : ApiControllerValidatorBase<int>
    {
        public SetCloseGracefullyRequestValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(int body)
        {
            Business.ReadModel.CloudComputing u = null;
            var segnalazione = AbuseCloudValidatorsHelper.ValidateIDSegnalazione(body, Controller);
            if (segnalazione.UserID.HasValue)
            {
                u = AbuseCloudValidatorsHelper.ValidateUserID(segnalazione.UserID.Value, Controller);
            }

            //da AbuseVM
            //a Chiusura Positiva
            //StatoUtente≠Cancellato e DataCancellazione Null e DataInvioMailAbuso Not Null
            var reader = new TECHNO_CLOUD_ReadModelInterface(this.Controller.UserContext);
            var cloudComputingService = reader.GetClodComputingByUserName(segnalazione.Username);
            if (cloudComputingService.ServiceState != CloudServiceState.Active)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_SET_USER_SUSPENDED_SERVICE_STATUS_NOT_VALID);

            var wsAdminInterface = new WsAdminReadInterface();
            var user = wsAdminInterface.GetCloudUserByID(cloudComputingService.UserID.Value);
            AbuseCloudValidatorsHelper.StatoUtenteMustNotBe(user, CloudUserStatus.Deleted);
            AbuseCloudValidatorsHelper.DataCancellazioneMustBeNull(segnalazione);
            AbuseCloudValidatorsHelper.DataInvioMailAbusoMustNotBeNull(segnalazione);
        }
    }

    public class SetCloseNegativeRequestValidator : ApiControllerValidatorBase<int>
    {
        public SetCloseNegativeRequestValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(int body)
        {
            var segnalazione = AbuseCloudValidatorsHelper.ValidateIDSegnalazione(body, Controller);
            if (segnalazione.UserID.HasValue)
            {
                var cc = AbuseCloudValidatorsHelper.ValidateUserID(segnalazione.UserID.Value, Controller);
                var wsAdminInterface = new WsAdminReadInterface();
                CloudUser user = null;
                try
                {
                    user = wsAdminInterface.GetCloudUserByID(cc.UserID.Value);
                    if (user != null)
                    {
                        if (user.Status != CloudUserStatus.Suspended)
                        {
                            throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_USER_WRONG_STATE.AddPar($"UserID : {user.ID.ToString()}, Username : {user.Username}"));
                        }
                    }
                }
                catch
                {
                    //se l'utente non esiste
                }
            }

            //da Check Ordine
            //a Chiusura Negativa
            //DataCancellazione Null e DataInvioMailAbuso Not Null
            AbuseCloudValidatorsHelper.DataCancellazioneMustBeNull(segnalazione);
            AbuseCloudValidatorsHelper.DataInvioMailAbusoMustNotBeNull(segnalazione);
        }
    }

    public class PostAskmeRequestValidator : ApiControllerValidatorBase<int>
    {
        public PostAskmeRequestValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(int body)
        {
            var a = AbuseCloudValidatorsHelper.ValidateIDSegnalazione(body, Controller);
            //if (a.IDStatoSegnalazione != 1)
            //if (!((a.IDStatoSegnalazione == 1)
            //    ||
            //    (a.IDStatoSegnalazione == 3 && a.IDTipoSegnalazione == 1)
            //    ||
            //    (a.IDStatoSegnalazione == 3 && a.IDTipoSegnalazione == 2)
            //    ||
            //    (a.IDStatoSegnalazione == 4 && a.IDTipoSegnalazione == 2)
            //    ||
            //    (a.IDStatoSegnalazione == 8 && a.IDTipoSegnalazione == 2)
            //    ))
            //{
            //    throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_SEGNALAZIONE_NOT_OPEN);
            //}
            if (a.AskmeTicketID.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_ASKMETICKETID_ALREADY_PRESENT);
            }

            //da AbuseVM
            //a Invio Mail Abuso
            //condizioni DataCancellazione Null e DataInvioMailAbuso Null
            AbuseCloudValidatorsHelper.DataCancellazioneMustBeNull(a);
            AbuseCloudValidatorsHelper.DataInvioMailAbusoMustBeNull(a);
        }
    }

    public class PostAskmeCommentValidator : ApiControllerValidatorBase<DTO.AskmeCommentPostDTO>
    {
        public PostAskmeCommentValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.AskmeCommentPostDTO body)
        {
            //var a = AbuseCloudValidatorsHelper.ValidateIDSegnalazione(body.IDSegnalazione, Controller);
            //if (!a.AskmeTicketID.HasValue)
            //    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_ASKMETICKETID_NOT_PRESENT);
            //if (!a.DataInvioMailAbuso.HasValue)
            //    throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_INVALID_OPERATION.AddPar(a.IDTipoSegnalazione, a.IDSegnalazione));
            ////if (string.IsNullOrWhiteSpace(a.Dettaglio))
            ////    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_DETAIL_MISSING);
            //var _askmeReadModelInterface = new ASKME_ReadModelInterface(Controller.UserContext);
            //var sr = _askmeReadModelInterface.GetSupportRequest(a.AskmeTicketID.Value, false);
            //if (sr == null || sr.RequestId != a.AskmeTicketID.Value || a.AskmeTicketID.Value != body.AskmeTicketId)
            //    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_ASKMETICKETID_NOT_EXISTS);
        }
    }
}