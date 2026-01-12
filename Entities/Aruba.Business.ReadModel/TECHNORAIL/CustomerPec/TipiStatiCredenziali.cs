using System;

namespace Aruba.Business.ReadModel
{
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
