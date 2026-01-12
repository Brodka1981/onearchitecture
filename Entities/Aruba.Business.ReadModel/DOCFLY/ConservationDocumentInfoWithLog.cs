using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ConservationDocumentInfoWithLog
    {
        public List<ConservationDocumentInfo> listConservationDocumentInfo {  get; set; }
        public string LogError { get; set; }
    }
}
