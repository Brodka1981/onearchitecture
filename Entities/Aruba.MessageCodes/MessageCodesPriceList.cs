namespace Aruba
{
    public static class MessageCodesPriceList
    {
        public static MessageCode ERR_SALES_POSTPRICELISTELEMENT_FAILED = new MessageCode("ERR_SALES_POSTPRICELISTELEMENT_FAILED", "Error encountered while trying to create price list element.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SALES_POSTPRICELIST_FAILED = new MessageCode("ERR_SALES_POSTPRICELIST_FAILED", "Error encountered while trying to create price list.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SALES_PUTPRICELISTELEMENT_FAILED = new MessageCode("ERR_SALES_PUTPRICELISTELEMENT_FAILED", "Error encountered while trying to update price list.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SALES_PUTPRICELIST_FAILED = new MessageCode("ERR_SALES_PUTPRICELIST_FAILED", "Error encountered while trying to update price list.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SALES_GETPRICELISTS_FAILED = new MessageCode("ERR_SALES_GETPRICELISTS_FAILED", "Error encountered while trying to get price lists.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SALES_GETPRICELIST_FAILED = new MessageCode("ERR_SALES_GETPRICELIST_FAILED", "Error encountered while trying to get the specified price list.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SALES_GETPRICEMODIFIERRULES_FAILED = new MessageCode("ERR_SALES_GETPRICEMODIFIERRULES_FAILED", "Error encountered while trying to get the specified price modifier.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICEMODIFIERRULE_SIGNATURE_DATA_REQUIRED = new MessageCode("VLD_PRICEMODIFIERRULE_SIGNATURE_DATA_REQUIRED", "Price modifier rule data is required.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SALES_GETPERIODTYPES_FAILED = new MessageCode("ERR_SALES_GETPERIODTYPES_FAILED", "Error encountered while trying to get period types.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SALES_GETPRICINGTYPES_FAILED = new MessageCode("ERR_SALES_GETPRICINGTYPES_FAILED", "Error encountered while trying to get the specified pricing types.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SALES_GETPRICELISTDISCOUNTS_FAILED = new MessageCode("ERR_SALES_GETPRICELISTDISCOUNTS_FAILED", "Error encountered while trying to get price list discounts.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PRICELIST_SIGNATURE_DATA_REQUIRED = new MessageCode("VLD_PRICELIST_SIGNATURE_DATA_REQUIRED", "Price list data is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELIST_BRANDID_REQUIRED = new MessageCode("VLD_PRICELIST_BRANDID_REQUIRED", "Price list  BrandID data is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELIST_COMPANYID_REQUIRED = new MessageCode("VLD_PRICELIST_COMPANYID_REQUIRED", "Price list CompanyID data is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELIST_CURRENCYID_REQUIRED = new MessageCode("VLD_PRICELIST_CURRENCYID_REQUIRED", "Price list CurrencyID data is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELIST_NAME_REQUIRED = new MessageCode("VLD_PRICELIST_NAME_REQUIRED", "Price list Name data is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELIST_PRICELISTCODE_REQUIRED = new MessageCode("VLD_PRICELIST_PRICELISTCODE_REQUIRED", "Price list PriceListCode is required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELIST_WITH_SAME_BRAND_AND_PRICELISTCODE_ALREADY_EXISTS = new MessageCode("VLD_PRICELIST_WITH_SAME_BRAND_AND_PRICELISTCODE_ALREADY_EXISTS", "Price list with same Brand and PriceListCode already exists", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELIST_WITH_SAME_BRAND_AND_NAME_ALREADY_EXISTS = new MessageCode("VLD_PRICELIST_WITH_SAME_BRAND_AND_NAME_ALREADY_EXISTS", "Price list with same Brand and Name already exists", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PRICELISTELEMENT_WITH_SAME_PRODUCTCODE_AND_PRICINGTYPE_ALREADY_EXISTS = new MessageCode("VLD_PRICELISTELEMENT_WITH_SAME_PRODUCTCODE_AND_PRICINGTYPE_ALREADY_EXISTS", "Price list element with same ProductCode and PricingType already exists", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELISTELEMENT_SIGNATURE_DATA_REQUIRED = new MessageCode("VLD_PRICELISTELEMENT_SIGNATURE_DATA_REQUIRED", "Price list element data is required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELISTELEMENT_PRODUCTCODE_REQUIRED = new MessageCode("VLD_PRICELISTELEMENT_PRODUCTCODE_REQUIRED", "Price list element ProductCode is required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELISTELEMENT_PRICELISTCODE_REQUIRED = new MessageCode("VLD_PRICELISTELEMENT_PRICELISTCODE_REQUIRED", "Price list element PriceListCode is required", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PRICELISTELEMENT_PRODUCTPRICE_DURATIONPERIOD_REQUIRED = new MessageCode("VLD_PRICELISTELEMENT_PRODUCTPRICE_DURATIONPERIOD_REQUIRED", "Price list element DurationPeriod is required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELISTELEMENT_PRODUCTPRICE_DURATIONTYPEID_REQUIRED = new MessageCode("VLD_PRICELISTELEMENT_PRODUCTPRICE_DURATIONTYPEID_REQUIRED", "Price list element DurationTypeID is required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELISTELEMENT_PRODUCTPRICE_PERIODTYPEID_REQUIRED = new MessageCode("VLD_PRICELISTELEMENT_PRODUCTPRICE_PERIODTYPEID_REQUIRED", "Price list element PeriodTypeID is required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELISTELEMENT_PRODUCTPRICE_PRICE_REQUIRED = new MessageCode("VLD_PRICELISTELEMENT_PRODUCTPRICE_PRICE_REQUIRED", "Price list element Price is required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELISTELEMENT_PRODUCTPRICE_PRICINGTYPEID_REQUIRED = new MessageCode("VLD_PRICELISTELEMENT_PRODUCTPRICE_PRICINGTYPEID_REQUIRED", "Price list element PricingTypeID is required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELISTELEMENT_PRODUCTPRICE_QUANTITY_REQUIRED = new MessageCode("VLD_PRICELISTELEMENT_PRODUCTPRICE_QUANTITY_REQUIRED", "Price list element Quantity is required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELISTELEMENT_PRODUCTPRICE_STATUSID_REQUIRED = new MessageCode("VLD_PRICELISTELEMENT_PRODUCTPRICE_STATUSID_REQUIRED", "Price list element StatusID is required", MessageCode.enMessageType.Error);

        public static MessageCode VLD_PRICELIST_PRICELISTELEMENTID_REQUIRED = new MessageCode("VLD_PRICELIST_PRICELISTELEMENTID_REQUIRED", "Price list element PriceListElementID is required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELISTELEMENT_DURATIONPERIODS_GREATER_THAN_MAXDURATIONPERIODS = new MessageCode("VLD_PRICELISTELEMENT_DURATIONPERIODS_GREATER_THAN_MAXDURATIONPERIODS", "Price list element: duration period greater than max duration period", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELISTELEMENT_VALIDITYBEGIN_REQUIRED = new MessageCode("VLD_PRICELISTELEMENT_VALIDITYBEGIN_REQUIRED", "Price list element: validity begin date is required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELISTELEMENT_VALIDITYEND_REQUIRED = new MessageCode("VLD_PRICELISTELEMENT_VALIDITYEND_REQUIRED", "Price list element: validity end date is required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_PRICELISTELEMENT_VALIDITYBEGIN_GREATER_THAN_VALIDITYEND = new MessageCode("VLD_PRICELISTELEMENT_VALIDITYBEGIN_GREATER_THAN_VALIDITYEND", "Price list element: validity begin date is greater than validity end date", MessageCode.enMessageType.Error);
    }
}
