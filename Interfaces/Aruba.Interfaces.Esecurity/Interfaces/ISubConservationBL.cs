using Aruba.Business.ReadModel;
using System.Collections.Generic;
using Aruba.Business.DTO.ESecurity;
using System;

namespace Aruba.Interfaces.Esecurity.Interfaces
{
    public interface ISubConservationBL
    {
        IEnumerable<int> GetCancelledSubConservationServices(IEnumerable<int> serviceIds);
        IEnumerable<Business.ReadModel.TECHNORAIL.ESecurity.SubConservation.SuspendReminder> SuspendedReminderGet(int serviceID, int? idTypeComunication);
        bool SuspendedReminderRemove(int serviceID);
        IEnumerable<ServiceResult> GetServicesExpiringInDate(int expireDaysLeft, int expireDaysRight, string overrideStatuses);
        IEnumerable<CustomerSubConservationOrder> GetSubConservationOrders(int serviceId);
        Business.DTO.TECHNORAIL.ServizioAddebitoAutomatico GetServizioAddebitoAutomatico(int serviceID);
        GetSubConservationServiceResult GetSubConservationService(int serviceId, bool includeDeleted = false);
        CustomerInfoContactData GetAnagraficaDetails(int anagraficaID);
        Business.ReadModel.Enums.SubjectLegalType GetSubjectLegalTypeID(SubjectLegalTypeRequest request);
        Business.DTO.COMM.ServiziAddebitiAutomaticiConfig GetServiziAddebitiAutomaticiConfig();
        bool UpdateAutomaticConfig(DateTime date);
        Catalog GetCatalog();
        Dictionary<string, int> GetProductTechnorailMappingArticleIDs(List<string> productCodes);
        decimal AddVatToPrice(decimal price);
        List<LastOrderRenewOfServiceID> GetLastOrderProvisionedByIDServices(List<int> serviceIDs);
        IEnumerable<GetSubConservationServiceResult> GetSubConservationServicesForCustomer(int customerId, bool includeDeleted = false);
    }
}
