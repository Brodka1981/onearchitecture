namespace Aruba
{
    public static class MessageCodesSales
    {
        public static MessageCode ERR_CATALOG_GET_FAILED = new MessageCode("ERR_CATALOG_GET_FAILED", "Error during get catalog", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CATALOG_PRODUCTS_GET_FAILED = new MessageCode("ERR_CATALOG_PRODUCTS_GET_FAILED", "Error during get catalog products", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CATALOG_PRICELIST_NOTFOUND = new MessageCode("ERR_CATALOG_PRICELIST_NOTFOUND", "Error during get catalog, PriceList valid not found {0}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SALES_PUTPRICEMODIFIERRULE_DATA_NOT_VALID = new MessageCode("ERR_SALES_PUTPRICEMODIFIERRULE_DATA_NOT_VALID", "Error: price modifier rule data not valid", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GETARUBAPROMOTIONS = new MessageCode("ERR_GETARUBAPROMOTIONS", "Error encountered while trying to get aruba promotions.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SALES_POSTPRICEMODIFIERRULE_FAILED = new MessageCode("ERR_SALES_POSTPRICEMODIFIERRULE_FAILED", "Error encountered while trying to create price modifier rule.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SALES_PUTPRICEMODIFIERRULE_FAILED = new MessageCode("ERR_SALES_POSTPRICEMODIFIERRULE_FAILED", "Error encountered while trying to update price modifier rule.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SALES_PRICEMODIFIERRULE_DATA_REQUIRED = new MessageCode("VLD_SALES_PRICEMODIFIERRULE_DATA_REQUIRED", "Price modifier rule element data is required", MessageCode.enMessageType.Error);


        public static MessageCode VLD_PRICEMODIFIERRULE_BRANDID_REQUIRED = new MessageCode("VLD_PRICEMODIFIERRULE_BRANDID_REQUIRED", "Price modifier rule product brand is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICEMODIFIERRULE_PRODUCTCODE_REQUIRED = new MessageCode("VLD_PRICEMODIFIERRULE_PRODUCTCODE_REQUIRED", "Price modifier rule product code is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICEMODIFIERRULE_PRICINGTYPEIDID_REQUIRED = new MessageCode("VLD_PRICEMODIFIERRULE_PRICINGTYPEIDID_REQUIRED", "Price modifier rule pricing type is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICEMODIFIERRULE_PRICE_REQUIRED = new MessageCode("VLD_PRICEMODIFIERRULE_PRICE_REQUIRED", "Price modifier rule price is required.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_PROVISIONING_PARAMETERS_GET = new MessageCode("ERR_PROVISIONING_PARAMETERS_GET", "Error during get Provisioning Parameters", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PRICEMODIFIERRULE_PARENTPRODUCTCODE_INCOHERENT = new MessageCode("VLD_PRICEMODIFIERRULE_PARENTPRODUCTCODE_INCOHERENT", "Price modifier rule price is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICEMODIFIERRULE_PROVISIONINGPARAMETERVALUES_INCOHERENT = new MessageCode("VLD_PRICEMODIFIERRULE_PROVISIONINGPARAMETERVALUES_INCOHERENT", "Price modifier rule price is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICEMODIFIERRULE_UNIQUE_PRODUCTCODE = new MessageCode("VLD_PRICEMODIFIERRULE_UNIQUE_PRODUCTCODE", "Price modifier rule price is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICEMODIFIERRULE_UNIQUE_PRODUCTCODE_PRICINGTYPEID = new MessageCode("VLD_PRICEMODIFIERRULE_UNIQUE_PRODUCTCODE_PRICINGTYPEID", "Price modifier rule price is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICEMODIFIERRULE_UNIQUE_PRODUCTCODE_PARENTPRODUCTCODE = new MessageCode("VLD_PRICEMODIFIERRULE_UNIQUE_PRODUCTCODE_PARENTPRODUCTCODE", "Price modifier rule price is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICEMODIFIERRULE_UNIQUE_PRODUCTCODE_PARENTPRODUCTCATEGORY = new MessageCode("VLD_PRICEMODIFIERRULE_UNIQUE_PRODUCTCODE_PARENTPRODUCTCATEGORY", "Price modifier rule price is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICEMODIFIERRULE_UNIQUE_PRODUCTCODE_PARENTPRODUCTCODE_PARENTPRODUCTCATEGORY = new MessageCode("VLD_PRICEMODIFIERRULE_UNIQUE_PRODUCTCODE_PARENTPRODUCTCODE_PARENTPRODUCTCATEGORY", "Price modifier rule price is required.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GETPRODUCTPRICEMODIFIED = new MessageCode("ERR_GETPRODUCTPRICEMODIFIED", "Error during GetProductPriceModified", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GETVATRATE_FOR_CUSTOMER = new MessageCode("ERR_GETVATRATE", "Error during GetVatRateForCustomer", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GETVATRATE_CUSTOMERID_NOT_FOUND = new MessageCode("ERR_GETVATRATE_CUSTOMERID_NOT_FOUND", "CustomerId:{0} not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GETVATRATE_SERVICE_ERROR = new MessageCode("ERR_GETVATRATE_SERVICE_ERROR", "Service GetVatCustomer has ErrorId='{0}' with des:'{1}' -- Parameters=> CustomerId='{2}' CustomerTableName='{3}' CustomerType='{4}' NationIsoCode='{5}' TaxCode='{6}' VatNumber='{7}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_GETVATRATE_SERVICE_WRONG_RESULT = new MessageCode("ERR_GETVATRATE_SERVICE_WRONG_RESULT", "Service GetVatCustomer return VatCode='{0}' and VatRate='{1}' -- Parameters=> CustomerId='{2}' CustomerTableName='{3}' CustomerType='{4}' NationIsoCode='{5}' TaxCode='{6}' VatNumber='{7}'", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GETCUSTOMPRICELISTINFO_FAILED = new MessageCode("ERR_GETCUSTOMPRICELISTINFO_FAILED", "Error during get custom price list info", MessageCode.enMessageType.Error);
    }
}