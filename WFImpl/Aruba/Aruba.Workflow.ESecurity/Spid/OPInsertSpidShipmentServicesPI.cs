using System;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.DTO.ProcedureInterne;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPInsertSpidShipmentServicesPI : OperationBase<SpidShipmentPIRequest, SpidShipmentPIResponse, NullWorkflowOperationValidator<SpidShipmentPIRequest>>
    {

        private ProcedureInterne_ModelInterface _itf;
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPInsertSpidShipmentServicesPI(SpidShipmentPIRequest parameter) : base(parameter)
        {
            _itf = new ProcedureInterne_ModelInterface(UserContext);
        }

        public override void Reverse() { }

        public override void Run()
        {
            SpidShipmentPIResponse resultWork = null;
            try
            {
                DateTime exactlyNow = DateTime.Now;

                Spedizione spedizione = new Spedizione() {
                      Note = Parameter.Note
                    , Operatore = Parameter.OperatoreName                        
                    , DataElaborazione = exactlyNow
                    , DataGenerazione = exactlyNow 
                };

                // Mapping Object to insert
                Parameter.OrderToWork.ForEach(item =>
                {
                    spedizione.SpedizioniOrdini.Add(new SpedizioneOrdine()
                    {
                        Annullato = item.Canceled,
                        IDOrdine = item.IDOrdine,
                        IDMultiOrdine = item.IDMultiOrdine,
                        IDStato = Parameter.IDTechnorailState,
                        DataInserimento = exactlyNow,
                        DataAggiornamento = exactlyNow,                        
                        NumeroSpedizione = item.TrackingNumber
                    });
                });

                // Execute
                int idSpedizione = _itf.InserisciSpedizione(spedizione);

                if (idSpedizione > 0)
                    resultWork = new SpidShipmentPIResponse()
                    {
                        NumberOfInserted = Parameter.OrderToWork.Count(),
                        IDShipmentElaboration = idSpedizione,
                        DateShipmentWorked = exactlyNow,
                        OperatoreName = Parameter.OperatoreName
                    };
                else
                    throw new Exception(
                        string.Concat("An error occured on InserisciSpedizione! ErrorCode :  ", idSpedizione));
            }
            catch (Exception ex)
            {
                throw new Exception("OPInsertShipSpidServices - Error : " + ex.Message);
            }

            this.Result = resultWork;
        }

    }
}
