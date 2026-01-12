
namespace Aruba.Workflow.Office365.Schedulers
{
    public partial class OPRenewOffice365Order
    {
        protected class Actions
        {
            public static string BlockedService = "Servizio Blocked";
            public static string CheckExpirationDate = "Check Data Scadenza Servizio";
            public static string ExistUnprovisionedOrder = "Check ordine pagato";
            public static string CBAValidation = "Validazione CBA";
            public static string AutoRenewCreation = "Creazione ordine rinnovo";
            public static string CalculateTotalAmount = "Calcolo totale ordine";
            public static string EnqueueAutoPay = "Accodamento pagamento";
            public static string SetBlocked = "Impostazione Blocked";
            public static string GenericError = "Errore Generico";
        }

        protected class Messages
        {
            public static string BlockedService = "Il servizio è in stato Blocked [IdOrdine:{0}, IdServizio:{1}]";
            public static string CheckExpirationDate = "Data scadenza del servizio invalida [IdOrdine:{0}, IdServizio:{1}]";
            public static string ExistUnprovisionedOrder = "Ordine di rinnovo già pagato presente [IdOrdine:{0}, IdServizio:{1}]";
            public static string CBAValidation = "Fallita la validazione CBA [IdOrdine:{0}, IdServizio:{1}, Errore:{2}]";
            public static string AutoRenewCreation = "Impossibile creare l'ordine di rinnovo [IdOrdine:{0}, IdServizio:{1}]";
            public static string CalculateTotalAmount = "Impossibile calcolare il costo totale dell'ordine [IdOrdine:{0}, IdServizio:{1}, Errore:{2}]";
            public static string EnqueueAutoPay = "Errore accodamento pagamento [IdOrdine:{0}, IdServizio:{1}, Errore:{2}]";
            public static string SetBlocked = "Errore durante il blocco del servizio [IdOrdine:{0}, IdServizio:{1}]";
            public static string GenericError = "Errore generico durante il rinnovo del servizio [IdOrdine:{0}, IdServizio:{1}, Errore:{2}]";
            public static string AutoRenewSuccess = "Rinnovo di Office365 eseguito [IdOrdine:{0}, Totale:f{1}, Automatic payment:{2}]";
            public static string ServiceNotes = "Creato ordine automatico di rinnovo {0}";
        }
    }
}
