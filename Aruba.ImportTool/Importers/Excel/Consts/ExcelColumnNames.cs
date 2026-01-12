namespace Aruba.ImportTool.Importers.Excel.Enums
{
    public enum MainProduct
    {
        CategoryCode = 0,
        ProductCode = 1,
        TipoServer = 2,
        Prezzo = 3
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
        CategoryCode = 0,
        ProductCode = 1,
        Description = 2,
        Prezzo = 3,
        PrezzoUT = 4
    }

    public enum CatalogRules
    {
        ProductCodeA = 0,
        ProductCodeB = 1,
        CategoryCodeA = 2,
        CategoryCodeB = 3,
        Tipo = 4,
        Min = 5,
        Max = 6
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
}