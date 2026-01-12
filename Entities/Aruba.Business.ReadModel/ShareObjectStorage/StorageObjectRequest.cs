using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class StorageObjectRequest
    {        
        public SecureBinary file { get; set; }
        public ObjectMetadata objectMetadata { get; set; }
        public  IList<CustomMetadata> customMetadata { get; set; } 


    }

}
