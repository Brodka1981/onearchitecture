using System;
using System.Collections.Generic;

namespace Aruba.WebApi.ClientLegacy.ReadModel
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
        public int OTPServiceTypeId { get; set; }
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
    }

    public class TipiStatiCredenziali
    {
        public int Id { get; set; }
        public string Codice { get; set; }
        public string Descrizione { get; set; }
        public int Livello { get; set; }
        public string serial { get; set; }
    }
}
