namespace Aruba.ImportTool.Importers.Excel.Enums
{
    public enum MainProduct
    {
        OldArticleId = 0,
        OldArticleIdManaged = 1,
        OldArticleIdWebMatrix = 2,
        CategoryCode = 3,
        ProductCode = 4,
        ProductName = 5,
        Prezzo = 6
    }

    public enum NonValueProduct
    {
        CategoryCode = 0,
        ProductCode = 1,
        Descrizione = 2,
        Prezzo = 3
    }

    public enum BaseConfiguration
    {
        MainProductCode = 0,
        ProductCode = 1,
        Qta = 2,
        BaseConfigurationName = 3,
        BaseConfigurationCategoryCode = 4,
        Mandatory = 5
    }

    public enum AddonProduct
    {
        OldArticleId = 0,
        CategoryCode = 1,
        ProductCode = 2,
        Description = 3,
        Prezzo = 4,
        PrezzoUT = 5,
        RenewPrezzo = 6
    }

    public enum CatalogRules
    {
        ProductCodeA = 0,
        ProductCodeB = 1,
        CategoryCodeA = 2,
        CategoryCodeB = 3,
        Tipo = 4,
        Min = 5,
        Max = 6,
        ApplicabilityVerifier =  7,
        Locked = 8
    }

    public enum ProductCategory
    {
        CategoryCode = 0,
        ParentCategoryCode = 1,
        Description = 2
    }

    public enum ProductFeature
    {
        ProductCode = 0,
        Name = 1,
        ProductFeatureCode = 2,
        UM = 3,
        Value = 4
    }

    public enum BundleMapping
    {
        ServerCode = 0,
        BandwidthCode = 1
    }

    public enum FirewallMapping
    {
        ServerCategoryCode = 0,
        FirewallProductCode = 1
    }

    public enum CustomPriceModifier
    {
        ProductCode = 0,
        Modifier = 1
    }
}