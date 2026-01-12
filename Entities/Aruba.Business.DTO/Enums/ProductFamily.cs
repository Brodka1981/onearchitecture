
namespace Aruba.Business.DTO.Enums
{
    /// <summary>
    /// Lookup from technorail.STD_FamigliaProdotti
    /// </summary>
    public enum ProductFamily
    {
        Unknown = 0, //Default enum type

        Hosting = 1,
        Pec = 2,
        Cloud = 3,
        ServerDedicati = 4,
        Other = 5, //TODO: 5 is not Office365 family, 5 is Other
        Connectivity = 6
    }
}
