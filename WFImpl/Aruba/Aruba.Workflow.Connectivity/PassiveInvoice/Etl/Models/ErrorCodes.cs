namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models
{
    public static class ErrorCodes
    {
        public static readonly ErrorCode R1_NoMatchFound = new ErrorCode(100, "Nessuna corrispondenza trovata per la riga");

        public static readonly ErrorCode R2_InvalidUnitPrice = new ErrorCode(200, "Il prezzo unitario presente in fattura non corrisponde al prezzo unitario presente nella voce spesa");
        public static readonly ErrorCode R2_PeriodDateMismatch = new ErrorCode(201, "Le date relative al periodo di competenza non sono valide o coincidono, impossibile calcolare il rateo");
        public static readonly ErrorCode R2_ValidityDateMismatch = new ErrorCode(202, "Le date relative al periodo di competenza non sono compatibili con quelle della voce di spesa");
        public static readonly ErrorCode R2_PeriodEndMissing = new ErrorCode(203, "Non è presente la data di fine nel canone");
        public static readonly ErrorCode R2_CurrencyMismatch = new ErrorCode(204, "La valuta della voce di spesa non coincide con la valuta della fattura");

        // 3xy; x = numero C0X, y = numero codice errore
        public static readonly ErrorCode R3_ServiceNotFound = new ErrorCode(310, "Risorsa non presente sui sistemi Aruba");
        public static readonly ErrorCode R3_ProvisioningTypeNotFound = new ErrorCode(320, "Tipologia di provisioning attesa e non individuata: {0}");
        public static readonly ErrorCode R3_AdditionalServiceNotFound = new ErrorCode(330, "Servizi aggiuntivi attesi e non individuati: {0}");
        public static readonly ErrorCode R3_WorkOrderNotCorrectType = new ErrorCode(340, "Work Order associato non trovato per la tipologia: {0}");
        public static readonly ErrorCode R3_WorkOrderNotCorrectStatus = new ErrorCode(341, "Work Order associato  non completato per la tipologia:{0}");

        public static readonly ErrorCode R4_EntryNotMatched = new ErrorCode(400, "Non tutte le voci di spesa del dettaglio sono state riconciliate");

        public static readonly ErrorCode R5_EntriesTotalPriceMismatch = new ErrorCode(500, "La somma delle voci non coincide con il totale");

        public static readonly ErrorCode R9_DbUpdateError = new ErrorCode(900, "Errore durante l'aggiornamento dei dati a db");

        public static readonly ErrorCode Success = new ErrorCode(0, "Esecuzione terminata con successo");
    }
}
