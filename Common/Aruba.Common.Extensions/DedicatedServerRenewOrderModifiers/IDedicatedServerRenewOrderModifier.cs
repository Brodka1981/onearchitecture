using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Aruba.Common.Extensions.DTO;

namespace Aruba.Common.Extensions.DedicatedServerRenewOrderModifiers
{
    interface IDedicatedServerRenewOrderModifier
    {
        ServerRenewOrderModifierOutput ApplyModifier(DTO.ServerRenewOrderModifierInput input);
    }
}
