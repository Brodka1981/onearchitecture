using Aruba.Interfaces.Common;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Model
{
    public partial class TECHNO_COMM_ModelInterface
    {
        public int SetDedicatedServerArticleScheda(int idServerScheda, int articleId)
        {
            return dal.ArubaTechnorailContext.USP_DedicatedServers_SetArticleServerScheda(idServerScheda, articleId);
        }

        public int SetDedicatedServerFirewallMode(int dedicatedServerId, string firewallMode)
        {
            return dal.ArubaTechnorailContext.USP_DedicatedServers_SetFirewallModeSetting(dedicatedServerId, firewallMode);
        }

        public bool SetMyDatacenterEnabledUser(int idLogin, DateTime? activationDate = null)
        {
            bool result = false; 
            if(!activationDate.HasValue)
            {
                activationDate = DateTime.Now;
            }

            var returnValue = new ObjectParameter("Return", typeof(bool));
            dal.ArubaTechnorailContext.USP_MyDatacenter_EnableLogin(idLogin, activationDate, returnValue);
            result = (bool)returnValue.Value;

            return result;
        }
    }
}
