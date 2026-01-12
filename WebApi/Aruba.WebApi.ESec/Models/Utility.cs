using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.ServiceReferences.ExentricaSignUpService;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using Aruba.Business.DTO;

namespace Aruba.WebApi.ESecurity.Models
{
    public static class Utility
    {
        public static List<int> LoadListFomConfig(string key, char separator = ',')
        {
            List<int> result = null;
            string keyValue = ConfigurationManager.AppSettings[key];
            result = keyValue.SplitEx(',').Select(x => int.Parse(x)).ToList();

            return result;
        }

        /// <summary>
        /// Check locking condition on Spid renew order.
        /// </summary>
        /// <param name="ServiceID">ServiceID (parent or child to check)</param>
        /// <param name="ArticleID">Article to check if a renew order to be processed exist. If Null no check is done</param>
        internal static RenewLockingCondition CheckSpidRenewLockingConditions(int ServiceID, int? ArticleID, List<SpidProvisioningDetailResponse> provisioningDetails)
        {
            int SpidRenewDaysLimit = int.Parse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"]);

            RenewLockingCondition result = new RenewLockingCondition();

            TECHNO_PEC_ReadModelInterface technoReadOnly = new TECHNO_PEC_ReadModelInterface(null);
            DELIVERY_ReadModelInterface deliveryReadOnly = new DELIVERY_ReadModelInterface(null);
          
            //SPID can be renewed 90 days before expire
            //Get the service detail
            var service = deliveryReadOnly.GetSpidServiceDetail(ServiceID);
            if (service != null)
            {
                if (provisioningDetails == null)
                {
                    if (service.ServiceStatusID == 1)
                    {
                        result.StatusLock = true;
                        result.StatusLockDescription = "Il servizio è in stato 'In attesa di attivazione'";
                    }else if (service.ServiceStatusID == 10)
                    {
                        result.StatusLock = true;
                        result.StatusLockDescription = "Il servizio è in stato 'Cancellato'";
                    }
                    else
                    {
                        throw new Exception("Error reading provisioning detail.");
                    }
                }


                //Getting service expire date from spid provisioning data
                DateTime? serviceExpDate = null;
                if ((provisioningDetails != null) && (provisioningDetails.Any()))
                {
                    if ((service.OTPExternatID.HasValue) || (service.L3ExternalId.HasValue))
                    {
                        int credential = service.OTPExternatID.HasValue ? service.OTPExternatID.Value : service.L3ExternalId.Value;
                        SpidProvisioningDetailResponse pd = provisioningDetails.FirstOrDefault(x => x.idCredenziale == credential);
                        if ((pd != null) && (pd.tsScadenzaCredenziale != DateTime.MinValue))
                        {
                            serviceExpDate = pd.tsScadenzaCredenziale;
                        }
                    }
                    else
                    {   //if no OTPExternatID and no L3ExternalId is a identity
                        SpidProvisioningDetailResponse pdi = provisioningDetails.FirstOrDefault(x => x.tipoLivelloSpid.id.Equals(1));
                        if (pdi != null)
                        {
                            serviceExpDate = pdi.tsScadenzaCredenziale.Equals(DateTime.MinValue) ? default(DateTime?) : pdi.tsScadenzaCredenziale;
                        }
                    }
                }

                if (serviceExpDate == null || serviceExpDate > DateTime.Now.AddDays(SpidRenewDaysLimit))
                {
                    result.ExpireDateLock = true;
                    result.ExpireDateLockValue = serviceExpDate;
                }
            }

            //Check on service status
            if ((provisioningDetails != null) && (provisioningDetails.Any()))
            {
                if ((service.OTPExternatID.HasValue) || (service.L3ExternalId.HasValue))
                {
                    int credential = service.OTPExternatID.HasValue ? service.OTPExternatID.Value : service.L3ExternalId.Value;

                    SpidProvisioningDetailResponse provdet = provisioningDetails.FirstOrDefault(x => x.idCredenziale == credential);
                    if ((provdet != null) && (provdet.tipoStatoCredenziale != null))
                    {
                        //list state not allowed for renew
                        List<string> revCode = new List<string>()
                        {
                            "REVOCATA",
                            "CANCELLATA"
                        };

                        if (revCode.Contains(provdet.tipoStatoCredenziale.typeCode))
                        {
                            result.StatusLock = true;
                            result.StatusLockDescription = provdet.tipoStatoCredenziale.descrizione;
                        }
                    }
                }
                else
                {   //if no OTPExternatID and no L3ExternalId is a identity
                    SpidProvisioningDetailResponse pdi = provisioningDetails.FirstOrDefault(x => x.tipoLivelloSpid.id.Equals(1));
                    if (pdi == null)
                    {   // Non ho il dettaglio di provisioning: l'identitò non è ancora stata attivatas
                        result.StatusLock = true;
                        result.StatusLockDescription = "DA_ATTIVARE";
                    }
                    else
                    {
                        List<string> revCode = new List<string>()
                        {
                            "REVOCATA",
                            "CANCELLATA",
                            "DA_ATTIVARE"
                        };

                        if (revCode.Contains(pdi.tipoStatoCredenziale.typeCode))
                        {
                            result.StatusLock = true;
                            result.StatusLockDescription = pdi.tipoStatoCredenziale.descrizione;
                        }
                    }
                }
            }

            //Get all item to be processed related to serviceID (root services and child)
            var ois = technoReadOnly.GetSpidServiceToProcess(ServiceID);

            if ((ois != null) && (ois.Any()))
            {
                //Check for identity order to be processed
                List<int> identityArticles = Models.Utility.LoadListFomConfig("Spid.IdentityArticleId");
                if (ois.Any(x => identityArticles.Contains(x.IDArticolo_Items.Value)))
                {
                    result.IdentityOrderToProcessExist = true;
                    result.IdentityLockingOrder = ois.First(x => identityArticles.Contains(x.IDArticolo_Items.Value)).IDOrdine.ToString();
                }

                if (ArticleID.HasValue)
                {   //If article is passed, it must check if one is present in list
                    //Check same article order item to be processed
                    if (ois.Any(x => x.IDArticolo_Items == ArticleID))
                    {
                        result.ArticleOrderToProcessExist = true;
                        result.ArticleLockingOrder = ois.First(x => x.IDArticolo_Items == ArticleID).IDOrdine.ToString();
                    }
                }
            }

            return result;
        }

        internal static SpidProvisioningDetailResponse ConvertExentricaUtentiCredenziali(ServiceReferences.ExentricaSignUpService.utentiCredenziali from)
        {
            SpidProvisioningDetailResponse to = null;

            if (from != null)
            {

                to = new SpidProvisioningDetailResponse()
                {
                    idCredenziale = from.idCredenziale,
                    tsScadenzaCredenziale = from.tsScadenzaCredenziale,
                    flagNotificaEmail = from.flagNotificaEmailSpecified && from.flagNotificaEmail == ServiceReferences.ExentricaSignUpService.trueFalseEnum.TRUE ? true : false,
                    flagNotificaSms = from.flagNotificaSmsSpecified && from.flagNotificaSms == ServiceReferences.ExentricaSignUpService.trueFalseEnum.TRUE ? true : false,
                    tsUltimoUtilizzo = from.tsUltimoUtilizzo,
                    tipoLivelloSpid = from.tipoLivelloSpid == null ? null : new Tipolivellospid()
                    {
                        id = from.tipoLivelloSpid.id,
                        codice = from.tipoLivelloSpid.codice,
                        descrizione = from.tipoLivelloSpid.descrizione,
                        typeCode = Enum.GetName(typeof(ServiceReferences.ExentricaSignUpService.tipoLivelloSpidEnum), from.tipoLivelloSpid.codiceEnum)

                    },
                    tipoCredenziale = from.tipoCredenziale == null ? null : new Tipocredenziale()
                    {
                        id = from.tipoCredenziale.id,
                        codice = from.tipoCredenziale.codice,
                        descrizione = from.tipoCredenziale.descrizione,
                        alwaysEnabled = from.tipoCredenziale.alwaysEnabledSpecified && from.tipoCredenziale.alwaysEnabled == ServiceReferences.ExentricaSignUpService.trueFalseEnum.TRUE ? true : false,
                        typeCode = Enum.GetName(typeof(ServiceReferences.ExentricaSignUpService.tipoCredenzialeEnum), from.tipoCredenziale.codiceEnum)
                    },
                    tipoStatoCredenziale = from.tipoStatoCredenziale == null ? null : new Tipostatocredenziale()
                    {
                        id = from.tipoStatoCredenziale.id,
                        codice = from.tipoStatoCredenziale.codice,
                        descrizione = from.tipoStatoCredenziale.descrizione,
                        typeCode = Enum.GetName(typeof(ServiceReferences.ExentricaSignUpService.tipoStatoCredenzialeEnum), from.tipoStatoCredenziale.codiceEnum),
                    },
                    tipoCausaStatoCredenziale = from.tipoCausaStatoCredenziale == null ? null : new Tipocausastatocredenziale()
                    {
                        id = from.tipoCausaStatoCredenziale.id,
                        codice = from.tipoCausaStatoCredenziale.codice,
                        descrizione = from.tipoCausaStatoCredenziale.descrizione,
                        typeCode = Enum.GetName(typeof(ServiceReferences.ExentricaSignUpService.tipoCausaStatoCredenzialeEnum), from.tipoCausaStatoCredenziale.codiceEnum)
                    },
                    dettaglioCredenzialeSpid2 = from.dettaglioCredenzialeSpid2 == null ? null : new Dettagliocredenzialespid2()
                    {
                        tokenType = from.dettaglioCredenzialeSpid2.tokenType == null ? null : new Tokentype()
                        {
                            id = from.dettaglioCredenzialeSpid2.tokenType.id,
                            codice = from.dettaglioCredenzialeSpid2.tokenType.codice,
                            descrizione = from.dettaglioCredenzialeSpid2.tokenType.descrizione,
                            label = from.dettaglioCredenzialeSpid2.tokenType.label,
                            totp = from.dettaglioCredenzialeSpid2.tokenType.totpSpecified && from.dettaglioCredenzialeSpid2.tokenType.totp == ServiceReferences.ExentricaSignUpService.trueFalseEnum.TRUE ? true : false,
                            typeCode = Enum.GetName(typeof(ServiceReferences.ExentricaSignUpService.tipoTokenEnum), from.dettaglioCredenzialeSpid2.tokenType.codiceEnum)
                        },
                        seriale = from.dettaglioCredenzialeSpid2.seriale,
                        tsScadenzaSupporto = from.dettaglioCredenzialeSpid2.tsScadenzaSupporto,
                        aidUsername = from.dettaglioCredenzialeSpid2.aidUsername,
                        aidDomain = from.dettaglioCredenzialeSpid2.aidDomain,
                        codiceAttivazione = from.dettaglioCredenzialeSpid2.codiceAttivazione
                    },
                    dettaglioCredenzialeSpid3 = from.dettaglioCredenzialeSpid3 == null ? null : new Dettagliocredenzialespid3()
                    {
                        tsScadenzaCertificato = from.dettaglioCredenzialeSpid3.tsScadenzaCertificato,
                        tipoCertificato = from.dettaglioCredenzialeSpid3.tipoCertificato == null ? null : new Tipocertificato()
                        {
                            id = from.dettaglioCredenzialeSpid3.tipoCertificato.id,
                            codice = from.dettaglioCredenzialeSpid3.tipoCertificato.codice,
                            descrizione = from.dettaglioCredenzialeSpid3.tipoCertificato.descrizione,
                            typeCode = Enum.GetName(typeof(ServiceReferences.ExentricaSignUpService.tipoCertificatoEnum), from.dettaglioCredenzialeSpid3.tipoCertificato.codiceEnum)

                        },
                        serialeSmartcard = from.dettaglioCredenzialeSpid3.serialeSmartcard
                    },
                };
            }

            return to;
        }
    }
}