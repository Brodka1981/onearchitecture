using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public static class MessageCodesDummy
    {
        public static MessageCode ERR_DUMMY_TEST = new MessageCode("ERR_DUMMY_TEST", "Test Error for dummy", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DUMMY_TEST_ERROR = new MessageCode("ERR_DUMMY_TEST", "Test error.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DUMMY_TEST_RANDOM_ERROR = new MessageCode("ERR_DUMMY_TEST", "Test random error.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_DUMMY_REQUIRED = new MessageCode("VLD_DUMMY_REQUIRED", "Dummy required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_DUMMY_NAME_REQUIRED = new MessageCode("VLD_DUMMY_NAME_REQUIRED", "Dummy name required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_DUMMY_ID_REQUIRED = new MessageCode("VLD_DUMMY_ID_REQUIRED", "Dummy id required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_DUMMY_NAME_INVALID = new MessageCode("VLD_DUMMY_NAME_INVALID", "Dummy name {0} is invalid", MessageCode.enMessageType.Error);

    }
}
