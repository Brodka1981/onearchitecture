namespace Aruba.Business.ReadModel
{
    using System;
    public class CommercialContractDedicatedServerInfo
    {
        public Nullable<int> IDAnagrafica { get; set; }
        public Nullable<int> IDArticolo { get; set; }
        public int IDCollegamento { get; set; }
        public string NomeServer { get; set; }
        public Nullable<int> MaxIDOrdine { get; set; }
        public string ContractCode { get; set; }
        public Nullable<int> CommContractsID { get; set; }
        public Nullable<bool> IsDummyContract { get; set; }
        public string IPAddress { get; set; }
        public Nullable<System.DateTime> DataAttivazione { get; set; }
        public Nullable<System.DateTime> DataScadenza { get; set; }
        public int Renewable { get; set; }
        public Nullable<int> Status { get; set; }
        public bool FlagEvaso { get; set; }
        public Nullable<int> IDPagamento { get; set; }
        public Nullable<bool> ServerAttivo { get; set; }
        public Nullable<int> IdOfferta { get; set; }
        public Nullable<decimal> CostoUnitario { get; set; }
        public bool ServerSpianato { get; set; }
        public Nullable<System.DateTime> DataPrimoOrdine { get; set; }
        public Nullable<int> IdLogin { get; set; }
        public Nullable<bool> EnableAutoRinnovo { get; set; }
        public Nullable<int> FrequenzaAutoRinnovo { get; set; }
        public Nullable<int> DeviceID { get; set; }
        public Nullable<int> DeviceType { get; set; }
        public Nullable<System.DateTime> NextRenewDate { get; set; }
        public Nullable<decimal> LastOrderPrice { get; set; }
        public Nullable<int> DurataUltimoOrdine { get; set; }
        public Nullable<int> Offerta1MeseAttiva { get; set; }
        public string SwitchIp { get; set; }
        public Nullable<int> SwitchPort { get; set; }
    }
}