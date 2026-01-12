using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerDocumentForConservationContainer
    {
        public CustomerDocumentForConservation CustomerDocument { get; set; }
        public List<ReadModel.CustomerDocumentFileInternal> Files { get; set; }
        public CustomerInfoContactData CustomerInfo { get; set; }

    }


}
