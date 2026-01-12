using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.ESecurity.SubConservation
{
    public class OPDocFlyImportRenewRemainder : OperationBase<Business.DTO.RemainderSetup, bool?, NullWorkflowOperationValidator<Business.DTO.RemainderSetup>>
    {
        const string ContextKey = "DAYS_FROM_EXPIRATION_IMPORT";

        public OPDocFlyImportRenewRemainder(Business.DTO.RemainderSetup parameter) : base(parameter)
        { }

        public override bool CanRetry => true;

        public override bool CanReverse => false;

        public override void Reverse()
        { }

        public override void Run()
        {
            DELIVERY_ReadModelInterface deliveryRm = new DELIVERY_ReadModelInterface(UserContext);
            TECHNO_PEC_ReadModelInterface technoRm = new TECHNO_PEC_ReadModelInterface(UserContext);
            List<Business.DTO.RemainderInterval> list = Parameter.Intervals.OrderBy(d => (d.IsExpired ? 1 : -1) * d.Days).ToList();

            for (int i = 0 ; i < list.Count; i++)
            {           
                int leftSide = list[i].IsExpired ? list[i].Days : list[i].Days * -1;
                // Get index of right Side of interval
                int rightSide = (i + 1) < list.Count ? i + 1 : i;
                // now get number of days based on target "isexpired"
                rightSide = list[rightSide].IsExpired ? list[rightSide].Days : list[rightSide].Days * -1;
                // if is last, then take a next day of end range 
                rightSide = (i == list.Count - 1) ? rightSide + 1 : rightSide;

                var expiringImports = deliveryRm.GetExpiringSubConservationImport(leftSide, rightSide);
                foreach (var imp in expiringImports)
                {
                    if (!imp.ExpireDate.HasValue) continue;

                    //verifico lo stato dell'ordine chiamando una USP su Techorail
                    if (imp.ServiceId != null)
                    {
                        var orders = technoRm.GetSubConservationOrders(imp.ServiceId.Value);
                        if (orders.Any()) continue;
                    }

                    NTF.NotificationTypes notificationTypes;

                    switch (leftSide)
                    {
                        case -60:
                        case -15:
                            notificationTypes = NTF.NotificationTypes.AvvisoScadenza1Migr;
                            break;
                        case -45:
                        case -7:
                            notificationTypes = NTF.NotificationTypes.AvvisoScadenza2Migr;
                            break;
                        case -30:
                        case -2:
                            notificationTypes = NTF.NotificationTypes.AvvisoScadenza3Migr;
                            break;
                        case 1:
                        case 7:
                        case 21:
                        case 42:
                        case 83:
                            notificationTypes = NTF.NotificationTypes.ServizioScadutoDisabilitatoMigr;
                            break;
                        default:
                            throw new NotSupportedException("Unmanaged interval");
                    }

                    var uniqueContextCode = string.Format("{0}:{1}:{2}", ContextKey, imp.IdDocFly, leftSide);

                    if (!NTF.NotificationsCaller.IsNotificationSent(NTF.ServiceTypes.Conservazione, notificationTypes, uniqueContextCode: uniqueContextCode))
                    {
                        NTF.NotificationsCaller.SendNotification(
                            NTF.ServiceTypes.Conservazione,
                            notificationTypes,
                            addresses: new List<string> { imp.Email },
                            parameters: new List<NTF.Parameter>
                            {
                                new NTF.Parameter("DATASCADENZA", imp.ExpireDate.Value.ToString("dd/MM/yyyy")),
                                new NTF.Parameter("USERNAME", imp.UserName)
                            },
                            languageIsoCode: "it",
                            additionalInfo: new NTF.AdditionalInfo
                            {
                                CustomerID = imp.CustomerId,
                                CompanyID = imp.CompanyId,
                                ServiceID = imp.ServiceId,
                                UniqueContextCode = uniqueContextCode
                            },
                            customInfo: new { IdDocFly = imp.IdDocFly }
                        );
                    }
                }
            }
            Result = true;
        }
    }
}
