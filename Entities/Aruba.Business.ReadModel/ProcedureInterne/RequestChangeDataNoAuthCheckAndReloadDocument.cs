using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class RequestChangeDataNoAuthCheckAndReloadDocument : RequestChangeDataNoAuthDetail 
    {        
        public string PdaId { get; set; }
        public string PdvId { get; set; }
      

    }
}
