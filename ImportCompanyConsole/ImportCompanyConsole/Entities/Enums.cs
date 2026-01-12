using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportCompanyConsole.Entities
{
    public class Enums
    {
        public enum CostumerType
        {
            Individual = 1,
            Freelance = 2,
            Company_Business = 3,
            IndividualBusiness = 4
        }

        /// <summary>
        /// Excel Column Map
        /// </summary>
        public enum AnagraficaTip : int
        {
            CodCli = 1,
            RagSociale = 2,
            Nome = 3,
            Cognome = 4,
            Piva = 5,
            CF = 6,
            Indirizzo = 7,
            Cap = 8,
            Citta = 9,
            Provincia = 10,
            Nazione = 11,
            EmailAdmin = 12,
            EmailTech = 13,
            Telefono = 14,
            Telefono2 = 15,
            Cellulare = 16,
            Fax = 17,
            CodPagamento = 18,
            Banca = 19,
            Sconto = 20,
            Agente = 21,
            Tipo = 22,
            Privato = 23,
            Categoria = 24,
            Sottocategoria = 25,
            CountryCode = 26,
            Abilitato = 27,
            EvasioneAutomatica = 28,
            Attivazione = 29,
            EvasioneAutomaticaRinnovo = 30,
            Gruppo = 31,
            Sospeso = 32,
            DNS = 33,
            Note = 34,
            Listino = 35,
            EndColumn = 36
        }
    }
}
