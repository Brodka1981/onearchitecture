using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CustomerSpidOrder
    {
        public int IdOrdine { get; set; }
        public string IdMultiOrdine { get; set; }
        public decimal? IdArticolo_Ordine { get; set; }
        public int? IdArticoloItems { get; set; }
        public DateTime? DataOrdine { get; set; }
        public DateTime? DataScadenzaOrdine { get; set; }
        public bool? Annullato { get; set; }
        public int? ServiceId { get; set; }
        public decimal? Costo { get; set; }
        public int? MaxDurata { get; set; }
        public bool FlagEvaso { get; set; }
        public DateTime? DataEvasione { get; set; }
        public int Rinnovo { get; set; }
        public int? IdPagamento { get; set; }
        public int? IdTipoPagamenti { get; set; }
        public int? IdTipoConversione { get; set; }
        public int? IdTipoVendita { get; set; }
        public int IdAnagrafica { get; set; }
        public DateTime? DataScadenzaServizio { get; set; }
        public int? IdStatoServizio { get; set; }
        public string DescrizioneStato { get; set; }
        public string CodiceConvenzione { get; set; }
        public int? ConventionType { get; set; }
        public int? IdItems { get; set; }
    }

    public class SpidServiceData
    {
        public int ServiceID { get; set; }
        public int? ParentServiceId { get; set; }
        public int? IdServiceState { get; set; }
        public string ServiceStateDesc { get; set; }
        public int? IdentificationTypeId { get; set; }
        public string IdentificationTypeDesc { get; set; }
        public string SpidId { get; set; }
        public int? OTPServiceTypeId { get; set; }
        public string OTPServiceTypeDesc { get; set; }
        public int Duration { get; set; }
        public int? OTPExternalID { get; set; }
        public DateTime? ActivatedDate { get; set; }
        public DateTime? ExpireDate { get; set; }
        public List<CustomerSpidOrder> Orders { get; set; }
        public int? LoginID { get; set; }
        public string Login { get; set; }
        public string SpidIdentityTypes_Descr { get; set; }
        public int? SpidIdentityTypes_Id { get; set; }
        public int? L3ServiceTypeId { get; set; }
        public string L3ServiceTypeDescription { get; set; }
        public int? L3Duration { get; set; }
        public int? L3ExternalId { get; set; }
        public string Description
        {
            get
            {
                string desc = string.Empty;
                if (!String.IsNullOrEmpty(L3ServiceTypeDescription))
                { desc = L3ServiceTypeDescription; }
                if (!String.IsNullOrEmpty(OTPServiceTypeDesc))
                { desc = OTPServiceTypeDesc; }
                if (!String.IsNullOrEmpty(IdentificationTypeDesc))
                { desc = IdentificationTypeDesc; }
                return desc;
            }
        }
        public string EncryptedIdentityId { get; set; }
    }

    public class TipiStatiCredenziali
    {
        public int Id { get; set; }
        public string Codice { get; set; }
        public string Descrizione { get; set; }
        public int Livello { get; set; }
        public string serial { get; set; }
        public int idCredenziale { get; set; }
        public DateTime? DataScadenza { get; set; }
    }
}
