using System;

namespace Aruba.Business.ReadModel
{
    public class SpidShipmentOrderDetails
    {
        #region ORDINE
        public int IDOrdine { get; set; }
        public string IdMultiOrdine { get; set; }
        public DateTime DataOrdine { get; set; }
        #endregion ORDINE

        #region ARTICOLO
        public int IDArticolo { get; set; }
        public string DescrizioneArt { get; set; }
        #endregion

        #region INTESTATARIO
        public int? IDTipoUtenteAnagrafica { get; set; }
        public int IDAnagrafica { get; set; }
        public string CodFisPi { get; set; }
        public string CodiceFiscale { get; set; }
        public string PartitaIva { get; set; }
        #endregion

        #region SPEDIZIONE
        public int IDSpedizione { get; set; }
        public int IDSpedizioneOrdine { get; set; }
        public int IDStatoSpedizione { get; set; }
        public string DescrizioneStatoSpedizione { get; set; }
        public bool? Annullato { get; set; }
        public string NumeroSpedizione { get; set; }
        public string Nome { get; set; }
        public string CognomeRs { get; set; }
        public string Email { get; set; }
        public string NominativoSped { get; set; }
        public string IndirizzoSped { get; set; }
        public string CapSped { get; set; }
        public string ComuneSped { get; set; }
        public string PrSped { get; set; }
        public string TelPuntoConsegna { get; set; }
        public string EmailPuntoConsegna { get; set; }
        public string Presso { get; set; }
        public int Quantita { get; set; }
        public int Peso { get; set; }
        public int NumeroColli { get; set; }
        public DateTime DataInserimento { get; set; }
        public DateTime? DataSpedizione { get; set; }
        public DateTime? DataElaborazione { get; set; }
        public DateTime? DataGenerazione { get; set; }
        #endregion
    }
}
