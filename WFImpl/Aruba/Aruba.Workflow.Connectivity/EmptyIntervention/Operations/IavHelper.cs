using System;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.EmptyIntervention.Operations
{
    public class IavHelper
    {
        public const string RefusedPin = "NON_FORN";
        public const string SystemUser = "System";
        public const string CancelAfter14Reason = "Cancellazione ordine oltre le 14.00 del giorno lavorativo precedente.";
        public const string RescheduleAfter14Reason = "Richiesta modifica DAC oltre le 14.00 del giorno lavorativo precedente.";
        public const string PinIncongruentReason = "Pin incongruente.";

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly Random random;

        public IavHelper(DELIVERY_ReadModelInterface deliveryReadModelInterface, DELIVERY_ModelInterface deliveryModelInterface)
        {
            this.deliveryReadModelInterface = deliveryReadModelInterface;
            this.deliveryModelInterface = deliveryModelInterface;
            random = new Random();
        }

        public string GenerateUniquePin(string orderCodeOlo)
        {
            var pins = deliveryReadModelInterface.FiberServiceEmptyInterventionGetPins(orderCodeOLO: orderCodeOlo)
                .Select(p => p.Pin)
                .ToHashSet();

            string pin;
            do
            {
                pin = $"ARU{random.Next(10000):0000}";
            } while (pins.Contains(pin));

            return pin;
        }

        public bool IsReasonCodeForSuspension(string reasonCode)
        {
            switch (reasonCode.ToUpperInvariant())
            {
                case "C05":
                case "C10":
                case "C11":
                case "D04":
                case "D05":
                case "D08":
                case "D09":
                case "D10":
                case "D11":
                case "D27":
                    return true;
                default:
                    return false;
            }
        }

        public bool IsReasonCodeForSuspensionNotBillable(string reasonCode)
        {
            switch (reasonCode.ToUpperInvariant())
            {
                case "C05":
                case "C10":
                case "C11":
                case "D10":
                case "D11":
                case "D27":
                    return true;
                default:
                    return false;
            }
        }

        public string MapStatus(ReadModel.Enums.FiberServiceEmptyInterventionPinStatuses status)
        {
            switch (status)
            {
                case ReadModel.Enums.FiberServiceEmptyInterventionPinStatuses.Valid:
                    return "Valido";
                case ReadModel.Enums.FiberServiceEmptyInterventionPinStatuses.NotHandled:
                    return "Non gestito";
                case ReadModel.Enums.FiberServiceEmptyInterventionPinStatuses.WaitingNotification:
                    return "In attesa di notifica";
                case ReadModel.Enums.FiberServiceEmptyInterventionPinStatuses.ToBeVerified:
                    return "Da verificare";
                case ReadModel.Enums.FiberServiceEmptyInterventionPinStatuses.InDispute:
                    return "In contestazione";
                case ReadModel.Enums.FiberServiceEmptyInterventionPinStatuses.Disputed:
                    return "Contestato";
                case ReadModel.Enums.FiberServiceEmptyInterventionPinStatuses.NotBillable:
                    return "Non fatturabile";
                default:
                    throw new ArgumentException($"Pin status {(int)status} not valid", nameof(status));
            }
        }

        public string MapStatus(DTO.Enums.FiberServiceEmptyInterventionPinStatuses status)
        {
            return MapStatus((ReadModel.Enums.FiberServiceEmptyInterventionPinStatuses)status);
        }
    }
}