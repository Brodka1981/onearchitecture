using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.BoxStorage.Models.InternalModels.Responses
{
    internal class GetBoxStorageInfo
    {
        public int id { get; set; }
        //username
        public string name { get; set; }
        public string status { get; set; }
        public int size { get; set; }
        //created_datecreated_timestamp
        public DateTime created_date { get; set; }
        //updated_datemodify_timestamp
        public DateTime updated_date { get; set; }
        public List<int> size_list { get; set; }
        //public bool public_ip_enabled { get; set; }

        public GetBoxStorageInfo() { }
    }
}