using System;

namespace Aruba.Business.DTO
{
    public class WFCommContractsSAPFixContractDate_Request
    {
        public int? ContractId { get; set; } /* ID contratto da usare in alternativa al ContractCode da impostare solo per l'elaborazione puntuale */
        public string ContractCode { get; set; } /* Codice contratto da usare in alternativa al ContractID da impostare solo per l'elaborazione puntuale */
        public DateTime? NewContractExpirationDate { get; set; } /* nuova data di scadenza del contratto da impostare solo per l'elaborazione puntuale se vuota considera quella su DB */
        public bool FetchByKey { get; set; } /* Elabora solo il contratto richiesto da ContractID o ContractCode e prevale sulla ricerca */
        public bool FetchBySAPRequest { get; set; }/* elaborazione massiva dei contratti dalle richieste SAP o di tutti i contratti attivi */
        public int? MaxDataToProcess { get; set; } /* numero massimo di contratti da processare ad ogni ciclo nell'elaborazione massiva - per non impostare il limite lasciare il valore a null o 0 */
    }
}