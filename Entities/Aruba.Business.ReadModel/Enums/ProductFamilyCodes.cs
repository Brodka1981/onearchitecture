namespace Aruba.Business.ReadModel.Enums
{
    /// <summary>
    /// Lookup from technorail.STD_FamigliaProdotti
    /// </summary>
    public enum ProductFamilyCodes
    {
        Unknown = 0, //Default enum type

        Hosting = 1,
        Pec = 2,
        Cloud = 3,
        ServerDedicati = 4,
        Office365 = 5, //TODO: 5 is not Office365 family, 5 is Other
        Connectivity = 6
    }

    //public enum DataCenterFamilyCodes
    //{
    //    DedicatedServer = 1,

    //    Housing = 2,

    //    ServerGroups = 3,

    //    VPS = 4,
    //}

    //public enum Office365FamilyCodes
    //{
    //    Office365 = 5
    //}

    //public enum CommercialContractFamilyCodes
    //{
    //    CommercialContract = 6
    //}

    //public enum CloudFamilyCodes
    //{
    //    Cloud = 7
    //}
}
