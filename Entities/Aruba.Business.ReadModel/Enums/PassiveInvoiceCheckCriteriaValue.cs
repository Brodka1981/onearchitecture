namespace Aruba.Business.ReadModel.Enums
{
    public enum PassiveInvoiceCheckCriteriaValue
    {
        Provisioning_NewLine = 1,
        Provisioning_MigrationIncoming = 2,

        AdditionalService_Upload500 = 3,
        AdditionalService_Profile2500_500 = 4,
        AdditionalService_Profile2500_500_AB = 5,
        AdditionalService_Upload1000 = 6,
        AdditionalService_Profile2500_1000 = 7,
        AdditionalService_RentModem = 8,
        AdditionalService_Voip = 9,
        
        Provisioning_MigrationKit = 10,
        Provisioning_Deactivating = 11,
    }
}