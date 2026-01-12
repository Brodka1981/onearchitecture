using System;
using System.Collections.Generic;
using Aruba.Interfaces.Model;
using Aruba.Business.DTO.ProcedureInterne;
using Aruba.Business.DTO.ESecurity;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPUpdateSpidShipmentPI : OperationBase<UpdateSpidShipmentOrderPIRequest, UpdateSpidShipmentOrderPIResponse, NullWorkflowOperationValidator<UpdateSpidShipmentOrderPIRequest>>
    {
        private ProcedureInterne_ModelInterface _itf;
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPUpdateSpidShipmentPI(UpdateSpidShipmentOrderPIRequest parameter) : base(parameter)
        {
            if (UserContext != null)
                _itf = new ProcedureInterne_ModelInterface(UserContext);
        }

        public override void Reverse(){}

        public override void Run()
        {
            UpdateSpidShipmentOrderPIResponse resultWork = null;
            List<SpedizioneOrdine> listToUpdate = new List<SpedizioneOrdine>();
            DateTime exactlyNow = DateTime.Now;
            try
            {
                Parameter.OrderToUpdate.ForEach(item => {
                    listToUpdate.Add(new SpedizioneOrdine() {
                    Annullato = item.Canceled,
                    DataAggiornamento = exactlyNow,
                    IDMultiOrdine = item.IDMultiOrder,
                    IDOrdine = item.IDOrder,
                    IDStato = item.IDTechnorailState,
                    NumeroSpedizione = item.TrackingNumber,
                    IDSpedizioneOrdine = item.IDShipOrder,
                    IDSpedizione = item.IDShip,
                    });
                });

                _itf.UpdateSpedizioni(listToUpdate);

                resultWork = new UpdateSpidShipmentOrderPIResponse() {
                    DateShipmentWorked = exactlyNow,
                    NumberOfInserted = listToUpdate.Count
                };
            }
            catch (Exception ex)
            {
                throw new Exception("OPInsertShipSpidServices - Error : " + ex.Message);
            }

            this.Result = resultWork;
        }

    }
}
