using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.SDN.Models.InternalModels.Requests
{
    internal class SDNFriendlyName
    {
        public string FriendlyName { get; set; }

        public SDNFriendlyName(string friendlyName)
        {
            this.FriendlyName = friendlyName;
        }
    }
}
