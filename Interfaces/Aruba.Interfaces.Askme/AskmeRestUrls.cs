using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Askme
{
    internal class AskmeRestUrls
    {
        public const string ApiUrl_Authentication = "/authentication/token/";
        public const string ApiUrl_SearchContact = "/richieste/lista-contatti-azienda-cliente";
        public const string ApiUrl_AddContact = "/utenti/inserisci-contatto/";
        public const string ApiUrl_SearchService = "/domains/serviziCreazioneRichiestaCT/";
        public const string ApiUrl_SearchParrent = "/domains/assetPadre/";
        public const string ApiUrl_RequestType = "/domains/tipiRichiesta/";
        public const string ApiUrl_GetCompanies = "/domains/aziende/";
        public const string ApiUrl_AddRequest = "/richieste/creazione-richiesta-ct/";
        public const string ApiUrl_GetRequest = "/richieste/{requestId}";
        public const string ApiUrl_AddComment = "/richieste/{requestId}/commento-ct/";
        public const string ApiUrl_Reactivate = "/richieste/riattivazione";
        public const string ApiUrl_GetRequestList = "/richieste";
        public const string ApiUrl_GetRequestAttributes = "/richieste/attributi-aggiuntivi";
        public const string ApiUrl_UploadFile = "/upload";
        public const string ApiUrl_GetUploadId = "/upload/upload-id";
        public const string ApiUrl_GetAttachment = "/richieste/{requestId}/allegati/{fileId}/{filename}";

        public const string ApiUrl_PresaInCarico = "/richieste/presa-in-carico/";
        public const string ApiUrl_Assegnazione = "/richieste/assegnazione-richiesta/";
        public const string ApiUrl_Sospensione = "/richieste/sospensione/";
        public const string ApiUrl_SearchAdmin = "/utenti/lista-contatti-admin";
        public const string ApiUrl_ChiusuraRichiesta = "/richieste/chiusura/";
        public const string ApiUrl_CommentoFornitore = "/richieste/{requestId}/commento-fornitore/";
    }
}
