using System.Collections.Generic;

namespace Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo
{
    public class DedicatedServerToActivate
    {
        public int ServerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerCognomeRs { get; set; }
        public string DescrizioneArt { get; set; }
        public int IdOrdine { get; set; }
        public string IdMultiOrdine { get; set; }
        public List<ItemsOrdine> Items { get; set; }
    }

    public class ItemsOrdine
    {
        public int IdItems { get; set; }
        public int Articolo { get; set; }
        public string Descrizione { get; set; }
        public int IdOrdine { get; set; }
    }
}