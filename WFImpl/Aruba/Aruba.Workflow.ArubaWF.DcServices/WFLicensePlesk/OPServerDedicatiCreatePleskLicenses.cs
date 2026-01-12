

using System;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Transactions;
using System.Collections.Generic;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class OPServerDedicatiCreatePleskLicenses : OperationBase<DTO.ServerDedicatiCreateLicenzePlesk, ReadModel.PleskLicensesServerDedicatiRichiesteResult, NullWorkflowOperationValidator<DTO.ServerDedicatiCreateLicenzePlesk>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPServerDedicatiCreatePleskLicenses(DTO.ServerDedicatiCreateLicenzePlesk parameter) : base(parameter) { }

        private TECHNO_PLESK_ReadModelInterface readModelInterface;
        private TECHNO_PLESK_ModelInterface modelInterface;
        public override void Run()
        {
            DTO.ServerDedicatiCreateLicenzePlesk richiesta = Parameter;
            modelInterface = new TECHNO_PLESK_ModelInterface(UserContext);
            readModelInterface = new TECHNO_PLESK_ReadModelInterface(UserContext);
            var IDRichiesta = 0;
            var IDPleskLicense = 0;
            try
            {
                using (var transaction = new TransactionScope())
                {
                    //inserisce la richiesta
                    IDRichiesta = modelInterface.InsertServerDedicatiRichieste(richiesta.IDServizio, richiesta.TabServizio, null, richiesta.IDOrdine, richiesta.InvioEMail, richiesta.EmailCliente);

                    //trova le specifiche della licenza
                    DTO.RequestCreateKey newLicense = GetLicenseDetails();

                    //accoda il processo di creazione
                    DTO.CreaProcessoPlesk dataToAdd = new DTO.CreaProcessoPlesk()
                    {
                        IdMetodoPlesk = (int)ReadModel.Enums.PleskMethods.CreateKey,
                        ServizioChiamante = Parameter.TabServizio,
                        ProcessBrokerRequest = JsonSerializer.ObjectToString<DTO.RequestCreateKey>(newLicense)
                    };


                    IDPleskLicense = modelInterface.AddProcessPlesk(dataToAdd);
                    //aggiorna  la richiesta
                    modelInterface.UpdateServerDedicatiRichieste(IDRichiesta,richiesta.IDServizio, richiesta.TabServizio, IDPleskLicense, richiesta.IDOrdine);



                    

            Result = new ReadModel.PleskLicensesServerDedicatiRichiesteResult
                {
                    IDRichiesta = IDRichiesta
                };
                    transaction.Complete();
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesLicensePlesk.ERR_LICENSEPLESK_INSERTSERVERDEDICATIRICHIESTE_FAILED, e))
                {
                    SystemException = e
                };
            }
          
           
        }
        private DTO.RequestCreateKey GetLicenseDetails()
        {
         

            DTO.RequestCreateKey result = new DTO.RequestCreateKey();
            DTO.ServerDedicatiCreateLicenzePlesk data = Parameter;
            int IdTypeLicense = 0;
            List<int> IdTypeLicenseAddon = new List<int>();
            /* cerco il tipo licenza e gli ADDON */
            List<ReadModel.PleskLicensesComposizioneLicenza> licenzaMadreInfo = new List<ReadModel.PleskLicensesComposizioneLicenza>();
            List<ReadModel.PleskLicensesComposizioneLicenza> AddOnInfo = new List<ReadModel.PleskLicensesComposizioneLicenza>();
            licenzaMadreInfo = readModelInterface.GetComposizioneLicenzaLicenzePlesk(data.IDOrdine);
            if(licenzaMadreInfo!=null && licenzaMadreInfo.Count>0)
            {
                foreach (ReadModel.PleskLicensesComposizioneLicenza lic in licenzaMadreInfo.Where(l => l.IDTipoLicenza.HasValue))
                {
                    IdTypeLicense = lic.IDTipoLicenza.GetValueOrDefault(0);

                    if (IdTypeLicense > 0)
                    {
                        AddOnInfo = readModelInterface.GetComposizioneLicenzaLicenzePlesk(data.IDOrdine, IdTypeLicense);
                        if (AddOnInfo != null && AddOnInfo.Count > 0)
                        {
                            foreach (ReadModel.PleskLicensesComposizioneLicenza addOn in AddOnInfo.Where(a=> a.IDTipoLicenza.HasValue))
                            {
                                IdTypeLicenseAddon.Add(addOn.IDTipoLicenza.GetValueOrDefault(0));
                            }
                        }
                        result = new DTO.RequestCreateKey()
                        {
                            IdTypeLicense = IdTypeLicense,
                            IdTypeLicenseAddon = IdTypeLicenseAddon,
                            NameTabService = data.TabServizio,
                            OperatorAssignment = data.OperatorAssignment,
                            AssignedTo = data.AssignedTo,
                            IP = data.IP,
                            ServiceID = data.IDServizio
                        };

                    }
                    else
                        throw new WorkflowOperationException(MessageCodesLicensePlesk.ERR_LICENSEPLESK_GENERIC_PROCESSING_MESSAGE);

                    break; //gestisco solo il primo
                }
            }
           
            return result;
        }
    public override void Reverse()
     
        {

        }
    }
}

