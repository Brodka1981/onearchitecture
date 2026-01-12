using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ProcessSDTuxCareELSResponse
    {
        public ProcessSDTuxCareELSResponse()
        {
            Details = new List<ProcessSDTuxCareELSDetail>();
        }

        public List<ProcessSDTuxCareELSDetail> Details { get; set; }

        public int NumOrdersCreated
        {
            get
            {
                return Details.Where(d => string.IsNullOrWhiteSpace(d.Error)).Count();
            }
        }

        public int NumRowsProcessed
        {
            get
            {
                return Details.Count();
            }
        }

        public int NumErrors
        {
            get
            {
                return Details.Where(d => !string.IsNullOrWhiteSpace(d.Error)).Count();
            }
        }
    }

    public class ProcessSDTuxCareELSDetail
    {
        public int idCoda { get; set; }
        public int ServiceID { get; set; }
        public int ArticleID { get; set; }
        public string Error { get; set; }
    }

}
