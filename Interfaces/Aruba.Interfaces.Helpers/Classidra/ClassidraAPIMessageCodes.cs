using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.Classidra
{
    internal class ClassidraAPIMessageCodes
    {
        public static MessageCode ERR_CLAAPI_NO_KEYCLOACK_ENDPOINT = new MessageCode("ERR_CLAAPI_NO_KEYCLOACK_ENDPOINT", "Cannot retrieve KeyCloack endpoint or client/secret from configuration", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLAAPI_NO_TOKEN = new MessageCode("ERR_CLAAPI_NO_TOKEN", "Cannot retrieve token from authentication provider", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLAAPI_NO_BASEURL = new MessageCode("ERR_CLAAPI_NO_BASEURL", "Cannot retrieve token from authentication provider", MessageCode.enMessageType.Error);

    }
}
