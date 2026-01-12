using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.WebApi.Client.Notifications;
using System;
using System.Collections.Generic;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class SubConservationRenewRemainder : ISendRemainder
    {
        private const string ContextKey = "DAYS_FROM_EXPIRATION";
        private readonly bool _performPec;
        private readonly List<int> _notImportingValidStatuses;
        private readonly RenewRemainderResult _data;
        private readonly GetSubConservationServiceResult _service;
        private readonly ISubConservationBL _bl;

        public SubConservationRenewRemainder(
            RenewRemainderResult data,
            ISubConservationBL bl,
            bool performPec
        )
        {
            if (bl == null)
                throw new ArgumentNullException("ISubConservationBL");

            _bl = bl;
            _performPec = performPec;
            _notImportingValidStatuses = new List<int>() { 2, 4 };
            _data = data;

            if (data == null || _data.ServiceId <= default(int))
                throw new Exception(string.Format("RenewRemainderResult does not provided or has invalid ServiceId [{0}]", _data.ServiceId));

            //Retrieve service information.              
            _service = _bl.GetSubConservationService(_data.ServiceId, true);

            if (_service == null)
                throw new Exception(string.Format("SubConservation service not found. ServiceID: {0}", _data.ServiceId));

        }

        public NotificationTypes GetNotificationType()
        {
            if (!_notImportingValidStatuses.Contains(_service.ServiceStatusID))
                throw new NotImplementedException("Status not managed.");

            if (_data.IsExpired)
                return _performPec ? NotificationTypes.ServizioScadutoDisabilitatoPec : NotificationTypes.ServizioScadutoDisabilitato;
            else
            {
                if (_performPec)
                {
                    switch (_data.Interval)
                    {
                        case 30:
                            return NotificationTypes.AvvisoScadenza1Pec;
                        case 20:
                            return NotificationTypes.AvvisoScadenza2Pec;
                        case 10:
                            return NotificationTypes.AvvisoScadenza3Pec;
                        default:
                            return NotificationTypes.AvvisoScadenza1Pec;
                    }
                }
                else
                {
                    switch (_data.Interval)
                    {
                        case 60:
                        case 15:
                            return NotificationTypes.AvvisoScadenza1;
                        case 7:
                            return NotificationTypes.AvvisoScadenza2;
                        case 30:
                        case 2:
                            return NotificationTypes.AvvisoScadenza3;
                        default:
                            return NotificationTypes.AvvisoScadenza1;
                    }
                }
            }

        }

        public AdditionalInfo GetAdditionalInfo()
        {
            return new AdditionalInfo()
            {
                CustomerID = _service.CustomerID,
                ServiceID = _service.ServiceID,
                CompanyID = _service.CompanyID,
                OrderID = _service.OrderID.ToString(),
                UniqueContextCode = string.Format("{0}:{1}:{2:dd/MM/yyyy}", ContextKey, _data.IsExpired ? _data.Interval : _data.Interval * -1, _service.ExpiresOnUtc.Value),
            };
        }

        public List<Parameter> GetParameters()
        {
            var lParameters = new List<Parameter>();

            GetNotificationType()
            .Switch(switchConfig =>
                    switchConfig.CaseWhen(NotificationTypes.AvvisoScadenza1,
                                          NotificationTypes.AvvisoScadenza2,
                                          NotificationTypes.AvvisoScadenza3,
                                          NotificationTypes.AvvisoScadenza1Pec,
                                          NotificationTypes.AvvisoScadenza2Pec,
                                          NotificationTypes.AvvisoScadenza3Pec,
                                          NotificationTypes.ServizioScadutoDisabilitato,
                                          NotificationTypes.ServizioScadutoDisabilitatoPec
                                         )
                                .Do(() =>
                                {
                                    lParameters.Add(new Parameter("DATASCADENZA", _service.ExpiresOnUtc.Value.ToString("dd/MM/yyyy")));
                                    lParameters.Add(new Parameter("USERNAME", _service.UserName));
                                })
            );

            return lParameters;
        }

        /// <summary>
        /// Use OPGetInfoAzienda and OPGetMigrationStatus
        /// for retrieve recipients
        /// </summary>
        /// <returns></returns>
        public List<Recipient> GetRecipient()
        {
            var recipient = new List<Recipient>();

            if (string.IsNullOrWhiteSpace(_service.UserName))
                 throw new Exception(string.Format("invalid username for ServiceId {0}", _data.ServiceId));

            var getEmailResp = new OPGetInfoAzienda(new GetInfoAziendaRequest()
            {
                username = _service.UserName
            });

            getEmailResp.Run();

            if (   getEmailResp.Result != null 
                && getEmailResp.Result.Success
            ) 
            { 

                if (_performPec
                  && !recipient.Exists(a => a.Address.ToLower().Equals(getEmailResp.Result.data.respProdPec.ToLower()))
                )
                    recipient.Add(new Recipient(getEmailResp.Result.data.respProdPec.ToLower(), AddressTypes.Mail));                
                else
                {
                    var anaData = _bl.GetAnagraficaDetails(_data.AnagraficId);
                    if (anaData != null)
                        recipient.Add(new Recipient(anaData.Email.ToLower(), AddressTypes.Mail));

                    if (   _notImportingValidStatuses.Contains(_service.ServiceStatusID)
                        && _data.Interval.Equals(2)
                        && !_data.IsExpired
                        && !recipient.Exists(a => a.Address.ToLower().Equals(getEmailResp.Result.data.respProdEmail.ToLower()))
                       )
                        recipient.Add(new Recipient(getEmailResp.Result.data.respProdEmail.ToLower(), AddressTypes.Mail));                    
                }
            }

            return recipient;
        }

    }
}

