using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DeleteExpiredRequestChangeDataNoAuthResult
    {
        public int NumRequestsFound { get; set; }
        public List<DeleteExpiredRequestChangeDataNoAuthResultDetail> Details { get; set; }
    }

    public class DeleteExpiredRequestChangeDataNoAuthResultDetail
    {
        public Guid RequestId { get; set; }
        public string PracticeId { get; set; }
        public bool Deleted { get; set; }
        public string Error { get; set; }

    }
}
