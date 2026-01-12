using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    /// <summary>
    /// Get Commitments Response
    /// </summary>
    public class CloudC4CGetCommitmentsResponse
    {
        /// <summary>
        /// Commitment Users List
        /// </summary>
        public List<C4CCommUser> Users { get; set; }

        public CloudC4CGetCommitmentsResponse()
        {
            Users = new List<C4CCommUser>();
        }
    }

    /// <summary>
    /// C4C Commitment User
    /// </summary>
    public class C4CCommUser
    {
        /// <summary>
        /// Reference Date
        /// </summary>
        public string ReferenceDate { get; set; }
        /// <summary>
        /// Username
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// Partitaiva
        /// </summary>
        public string PIVA { get; set; }
        /// <summary>
        /// Expected Commitment
        /// </summary>
        public decimal? ExpectedCommitment { get; set; }
        /// <summary>
        /// Monthly Projection
        /// </summary>
        public decimal? MonthlyProjection { get; set; }
    }
}
