using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ConnectivityOrderOperationResult
    {
        public ConnectivityType ConnectivityType { get; set; }
        public ServiceOrderToProcess ServiceOrdersToProcess { get; set; }        
    }
}
