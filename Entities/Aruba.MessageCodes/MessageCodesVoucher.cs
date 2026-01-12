namespace Aruba
{
    public static class MessageCodesVoucher
    {
        public static MessageCode VLD_GENERATE_VOUCHER_DATA_REQUIRED = new MessageCode("VLD_GENERATE_VOUCHER_DATA_REQUIRED", "Valid data required to generate voucher: {0}", MessageCode.enMessageType.Error);

        public static MessageCode VLD_GENERATE_VOUCHER_NEVER_VALID_ALLOW_WITHOUT_RULES = new MessageCode("VLD_GENERATE_VOUCHER_NEVER_VALID_ALLOW_WITHOUT_RULES", "Voucher will be never valid without specific rules: {0}", MessageCode.enMessageType.Error);

        public static MessageCode VLD_DELETE_VOUCHER_DATA_REQUIRED = new MessageCode("VLD_DELETE_VOUCHER_DATA_REQUIRED", "Valid data required to delete voucher: {0}", MessageCode.enMessageType.Error);

        public static MessageCode VLD_DELETE_TEMPLATE_DATA_REQUIRED = new MessageCode("VLD_DELETE_TEMPLATE_DATA_REQUIRED", "Valid data required to delete template", MessageCode.enMessageType.Error);

        public static MessageCode VLD_DELETE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED = new MessageCode("VLD_DELETE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED", "Valid data required to delete voucher discount used: {0}", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CREATE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED = new MessageCode("VLD_CREATE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED", "Valid data required to create voucher discount used: {0}", MessageCode.enMessageType.Error);

        public static MessageCode VLD_CREATE_VOUCHER_DISCOUNT_USED_DUPLICATED_ITEM_CODEs = new MessageCode("VLD_CREATE_VOUCHER_DISCOUNT_USED_DUPLICATED_ITEM_CODEs", "Duplicated item Code.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_GET_VOUCHER_DISCOUNT_DATA_REQUIRED = new MessageCode("VLD_GET_VOUCHER_DISCOUNT_DATA_REQUIRED", "Valid data required to get voucher discount: {0}", MessageCode.enMessageType.Error);

        public static MessageCode VLD_GET_VOUCHER_DISCOUNT_DUPLICATED_ITEM_CODEs = new MessageCode("VLD_GET_VOUCHER_DISCOUNT_DUPLICATED_ITEM_CODEs", "Duplicated item Code.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_GET_VOUCHER_DISCOUNT_NOT_FOUND = new MessageCode("VLD_GET_VOUCHER_DISCOUNT_NOT_FOUND", "Valid data required to get voucher discount: {0}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CREATE_VOUCHER_DISCOUNT_USED = new MessageCode("ERR_CREATE_VOUCHER_DISCOUNT_USED", "Error encountered while trying to create voucher discount used.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_DELETE_VOUCHER_DISCOUNT_USED = new MessageCode("ERR_UNDO_USED_VOUCHER", "Error encountered while trying to delete voucher discount used.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GENERATE_VOUCHER = new MessageCode("ERR_GENERATE_VOUCHER", "Error encountered while trying to generate voucher.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GENERATE_TEMPLATEVOUCHER = new MessageCode("ERR_GENERATE_TEMPLATEVOUCHER", "Error encountered while trying to generate template voucher.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SAVE_TEMPLATE_OVERLAPPING = new MessageCode("ERR_SAVE_TEMPLATE_OVERLAPPING", "Error encountered while trying to save overlapping template. {0} FAILED", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GENERATE_VOUCHER_BULK = new MessageCode("ERR_GENERATE_VOUCHER_BULK", "Error encountered while trying to generate voucher bulk.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_MODIFY_VOUCHER = new MessageCode("ERR_MODIFY_VOUCHER", "Error encountered while trying to modify voucher.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_DELETE_VOUCHER = new MessageCode("ERR_DELETE_VOUCHER", "Error encountered while trying to delete voucher.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_DELETE_TEMPLATE = new MessageCode("ERR_DELETE_TEMPLATE", "Error encountered while trying to delete template voucher.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CREATE_USER_NOTIFICATION = new MessageCode("ERR_CREATE_USER_NOTIFICATION", "Error encountered while trying to add voucher user notification entry.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_UPDATE_USER_NOTIFICATION = new MessageCode("ERR_UPDATE_USER_NOTIFICATION", "Error encountered while trying to update voucher user notification entry.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CREATE_VOUCHER_CAMPAIGN = new MessageCode("ERR_CREATE_VOUCHER_CAMPAIGN", "Error encountered while trying to create voucher campaign.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_UPDATE_VOUCHER_CAMPAIGN = new MessageCode("ERR_UPDATE_VOUCHER_CAMPAIGN", "Error encountered while trying to update voucher campaign.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CREATE_VOUCHER_TEMPLATE = new MessageCode("ERR_CREATE_VOUCHER_TEMPLATE", "Error encountered while trying to create voucher template.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_UPDATE_VOUCHER_TEMPLATE = new MessageCode("ERR_UPDATE_VOUCHER_TEMPLATE", "Error encountered while trying to update voucher template.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GET_PROMOTIONAL_VOUCHERS_VALIDATION = new MessageCode("ERR_GET_PROMOTIONAL_VOUCHERS", "Error encountered while validating promotional vouchers request. [{0}]", MessageCode.enMessageType.Error);

        public static MessageCode VLD_GET_VOUCHER_DISCOUNTS_ERROR = new MessageCode("VLD_GET_VOUCHER_DISCOUNTS_ERROR", "Error during apply of Voucher", MessageCode.enMessageType.Error);
    }
}


