using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public static class MessageUserServiceNote
    {
        public static MessageCode ERR_GET_USERSERVICENOTEBYID = new MessageCode("ERR_GET_USERSERVICENOTEBYID", "Error while retrieving User Service Note id {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_USERSERVICENOTE = new MessageCode("ERR_GET_USERSERVICENOTE", "Error while retrieving User Service Note. Detail: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GET_USERSERVICENOTES = new MessageCode("ERR_GET_USERSERVICENOTES", "Error while retrieving User Service Notes. ServiceID: {0}, ServiceType: {1}, NoteType: {2}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CREATE_USERSERVICENOTE = new MessageCode("ERR_CREATE_USERSERVICENOTE", "Error while creating User Service Note. Detail: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_UPDATE_USERSERVICENOTE = new MessageCode("ERR_UPDATE_USERSERVICENOTE", "Error while updating User Service Note id {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DELETE_USERSERVICENOTE = new MessageCode("ERR_DELETE_USERSERVICENOTE", "Error while deleting User Service Note id {0}.", MessageCode.enMessageType.Error);
    }
}
