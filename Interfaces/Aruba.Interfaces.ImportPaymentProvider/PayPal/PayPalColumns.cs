using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.ImportPaymentProvider.PayPal
{
    public enum PayPalColumns
    {
        Data = 0,
        Ora = 1,
        Fuso_orario = 2,
        Nome = 3,
        Tipo = 4,
        Stato = 5,
        Valuta = 6,
        Lordo = 7,
        Tariffa = 8,
        Netto = 9,
        Indirizzo_email_mittente = 10,
        Indirizzo_email_destinatario = 11,
        Codice_transazione = 12,
        Stato_della_controparte = 13,
        Stato_indirizzo = 14,
        Titolo_oggetto = 15,
        Codice_oggetto = 16,
        Importo_spedizione_e_imballaggio = 17,
        Importo_assicurazione = 18,
        Imposta_sulle_vendite = 19,
        Nome_opzione_1 = 20,
        Valore_opzione_1 = 21,
        Nome_opzione_2 = 22,
        Valore_opzione_2 = 23,
        Sito_di_aste_online = 24,
        ID_acquirente = 25,
        URL_oggetto = 26,
        Data_divchiusura = 27,
        ID_deposito_a_garanzia = 28,
        N_fattura_commerciale = 29,
        Codice_transazione_di_riferimento = 30,
        Numero_fattura_commerciale = 31,
        Numero_personalizzato = 32,
        N_ricevuta = 33,
        Saldo = 34,
        Indirizzo = 35,
        Indirizzo_continua_Distretto_Quartiere = 36,
        Città = 37,
        Stato_Provincia_Regione_Contea_Territorio_Prefettura_Repubblica = 38,
        CAP_Codice_postale = 39,
        Paese = 40,
        Numero_di_telefono_del_contatto = 41,
        _NULL_COLUMN = 42
    }
}
