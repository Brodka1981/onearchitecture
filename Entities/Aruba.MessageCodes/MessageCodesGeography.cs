using System;

namespace Aruba
{
    public static class MessageCodesGeography
    {
        public static MessageCode ERR_GEOGRAPHY_COUNTRIES_FETCH_FAILED = new MessageCode("ERR_GEOGRAPHY_COUNTRIES_FETCH_FAILED", "Error encountered while retrieving countries data.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_GEOGRAPHY_CITY_CADASTRAL_CODE_REQUIRED = new MessageCode("VLD_GEOGRAPHY_CITY_CADASTRAL_CODE_REQUIRED", "Cadastral code is required.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CITY_UPDATE_FAILED = new MessageCode("ERR_CITY_UPDATE_FAILED", "Error encountered while trying to update city.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_USP_INVALIDOPERATIONCITYCREATE = new MessageCode("ERR_USP_INVALIDOPERATIONCITYCREATE", "{0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_USP_INVALIDOPERATIONCITYUPDATE = new MessageCode("ERR_USP_INVALIDOPERATIONCITYUPDATE", "{0}", MessageCode.enMessageType.Error);
    }
}
