using Aruba.Interfaces.Helpers.Classidra.Converters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.Classidra.RequestModels.BoxStorage
{
    public class CreateBoxStorage
    {
        [JsonProperty(PropertyName = "CUSTOMER.LOGIN_ARUBA")]
        public string Login { get; set; }

        [JsonProperty(PropertyName = "CUSTOMER.IdAnagrafica")]
        [JsonConverter(typeof(IntegerToStringConverter))]
        public int AnagraphicID { get; set; }

        [JsonProperty(PropertyName = "RETE.4livello.dominio.estensione")]
        public string Url { get; set; }

        [JsonProperty(PropertyName = "COMMERCIALE.ID_Ordine")]
        [JsonConverter(typeof(IntegerToStringConverter))]
        public int OrderID { get; set; }

        [JsonProperty(PropertyName = "COMMERCIALE.OrderDate")]
        [JsonConverter(typeof(DateTimeToStringConverter))]
        public DateTime OrderDateUTC { get; set; }

        [JsonProperty(PropertyName = "COMMERCIALE.CreationDate")]
        [JsonConverter(typeof(DateTimeToStringConverter))]
        public DateTime CreationDateUTC { get; set; }

        [JsonProperty(PropertyName = "COMMERCIALE.ProductDuration_yy")]
        [JsonConverter(typeof(IntegerToStringConverter))]
        public int Duration_yy { get; set; } = 0;

        [JsonProperty(PropertyName = "COMMERCIALE.ProductDuration_mm")]
        [JsonConverter(typeof(IntegerToStringConverter))]
        public int Duration_mm { get; set; } = 0;

        [JsonProperty(PropertyName = "COMMERCIALE.ProductDuration_dd")]
        [JsonConverter(typeof(IntegerToStringConverter))]
        public int Duration_dd { get; set; } = 0;

        [JsonProperty(PropertyName = "COMMERCIALE.ID_Servizio")]
        public string ServiceID { get; set; }

        [JsonProperty(PropertyName = "COMMERCIALE.ID_Articolo")]
        [JsonConverter(typeof(IntegerToStringConverter))]
        public int ArticleID { get; set; }

        [JsonProperty(PropertyName = "BOXSTORAGE.ID_Request")]
        [JsonConverter(typeof(IntegerToStringConverter))]
        public int RequestID { get; set; }

        [JsonProperty(PropertyName = "BOXSTORAGE.Size")]
        public string Size { get; set; }

        [JsonProperty(PropertyName = "BOXSTORAGE.SizeList")]
        [JsonConverter(typeof(IntListToStringConverter))]
        public List<int> SizeList { get; set; }

        //[JsonProperty(PropertyName = "BOXSTORAGE.IncludeReplica")]
        //public bool IncludeReplica { get; set; } = false;

        public CreateBoxStorage()
        {
            this.Duration_dd = 0;
            this.Duration_mm = 0;
            this.Duration_dd = 0;
        }

    }
}
