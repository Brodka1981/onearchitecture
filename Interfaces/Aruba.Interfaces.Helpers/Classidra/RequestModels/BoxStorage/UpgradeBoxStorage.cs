using Aruba.Interfaces.Helpers.Classidra.Converters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.Classidra.RequestModels.BoxStorage
{
    public class UpgradeBoxStorage
    {

        [JsonProperty(PropertyName = "CUSTOMER.LOGIN_ARUBA")]
        public string Login { get; set; }

        [JsonProperty(PropertyName = "CUSTOMER.IdAnagrafica")]
        [JsonConverter(typeof(IntegerToStringConverter))]
        public int AnagraphicID { get; set; }

        [JsonProperty(PropertyName = "COMMERCIALE.ID_Ordine")]
        [JsonConverter(typeof(IntegerToStringConverter))]
        public int OrderID { get; set; }

        [JsonProperty(PropertyName = "COMMERCIALE.OrderDate")]
        [JsonConverter(typeof(DateTimeToStringConverter))]
        public DateTime OrderDateUTC { get; set; }

        [JsonProperty(PropertyName = "COMMERCIALE.CreationDate")]
        [JsonConverter(typeof(DateTimeToStringConverter))]
        public DateTime CreationDateUTC { get; set; }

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

        public UpgradeBoxStorage() 
        {
        }
    }
}
