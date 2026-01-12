using System;
using System.Collections.Generic;
using System.Linq;
//using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.ReadModel.Enums;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Text.RegularExpressions;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class OPExecProcessPleskLicense : OperationBase<DTO.WFExecProcessPleskLicense_Request, ReadModel.WFExecProcessPleskLicense_Response, NullWorkflowOperationValidator<DTO.WFExecProcessPleskLicense_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPExecProcessPleskLicense(DTO.WFExecProcessPleskLicense_Request parameter) : base(parameter)
        {
        }

        private TECHNO_PLESK_ReadModelInterface technoPleskReadModelInterface;
        private TECHNO_PLESK_ModelInterface technoPleskModelInterface;

       
        public override void Run()
        {
            int? maxDataToProcess = Parameter.Limit;
            Result = new ReadModel.WFExecProcessPleskLicense_Response();
            technoPleskReadModelInterface = new TECHNO_PLESK_ReadModelInterface(UserContext);
            technoPleskModelInterface = new TECHNO_PLESK_ModelInterface(UserContext);
            
            MessageCode processingResult;
            try
            {
                
                List<ReadModel.ProcessiLicenzePleskData> dataToProcess = GetProcessiLicenzeToProcess(maxDataToProcess);
                processingResult = ProcessData(dataToProcess, maxDataToProcess);
            }
            catch (Exception ex)
            {
                processingResult = ExceptionHelper.FormatMessageCode(MessageCodesLicensePlesk.ERR_LICENSEPLESK_EXECPROCESSPLESKLICENSE_EXCEPTION, ex);
            }

            if (processingResult != null)
            {
                throw new WorkflowOperationException(processingResult);
            }
        }

        private MessageCode ProcessData(List<ReadModel.ProcessiLicenzePleskData> unprocessedData, int? maxDataToProcess)
        {
            int limitDatToCheck= maxDataToProcess.GetValueOrDefault(0) <= 0 ? unprocessedData.Count : maxDataToProcess.Value;
            
            foreach (ReadModel.ProcessiLicenzePleskData data in unprocessedData)
            {
                var dataProcessingResult = new ReadModel.WFExecProcessPleskLicense_Response_DataProcessed
                {
                    IDPleskLicense = data.IDPleskLicense,
                    MetodoPlesk = data.Metodo,
                    IDLicenza = data.IDLicenza,
                    CodiceLicenza = string.Empty,
                    ServizioChiamante = data.ServizioChiamante,
                    StatoProcesso = data.StatoProcesso,
                    NumeroFase = data.NumeroFase,
                    Success = false
                };

                try
                {
                    bool isDataProcessed = false;
                    
                    PleskMethods metodoPlesk = (PleskMethods)Enum.Parse(typeof(PleskMethods), data.Metodo);
                    // Verifico il Metodo e richiamo l'operation corrispondente
                    ReadModel.WFExecProcessPleskLicense_DataProcessed result = new ReadModel.WFExecProcessPleskLicense_DataProcessed();
                    switch (metodoPlesk)
                    {
                        case PleskMethods.CreateKey:
                        case PleskMethods.TerminateKey:
                            isDataProcessed = true;
                            result = TryDoOperationData(data, metodoPlesk);
                            break;
                        default:
                            // error
                            dataProcessingResult.Success = false;
                            dataProcessingResult.Error = MessageCodesLicensePlesk.ERR_LICENSEPLESK_PLESKMETHODDOESNOTEXIST.Message;
                            break;
                    }
                    if(isDataProcessed)
                        dataProcessingResult=setOperationResult(data, result);


                }
                catch (Exception ex)
                {
                    dataProcessingResult.Success = false;
                    dataProcessingResult.Error = ex.ToString();
                }

                Result.DataProcessed.Add(dataProcessingResult);
            }

            //return Result;

            if (Result.DataProcessed.Count == limitDatToCheck && Result.DataProcessed.All(processi => !processi.Success))
            {
                return MessageCodesLicensePlesk.ERR_LICENSEPLESK_EXECPROCESSPLESKLICENSE_BLOCKING;
            }

            if (Result.DataProcessed.Any(processi => !processi.Success))
            {
                return MessageCodesLicensePlesk.ERR_LICENSEPLESK_EXECPROCESSPLESKLICENSE_INCOMPLETE;
            }

            //return new MessageCode()
            //{
            //    Code = "-10",
            //    Message = Result.DataProcessed.FirstOrDefault().Error
            //};

            return null;
        }
        private ReadModel.WFExecProcessPleskLicense_DataProcessed TryDoOperationData(ReadModel.ProcessiLicenzePleskData dataToProcess,PleskMethods metodoPlesk)
        {
            DTO.ProcessiLicenzePleskData dataRequest = setDataRequest(dataToProcess);
            var operationResult = new ReadModel.WFExecProcessPleskLicense_DataProcessed();

            switch (metodoPlesk)
            {
                case PleskMethods.CreateKey:
                    EXCreateKeyPleskLicense eXCreateKeyPleskLicense = new EXCreateKeyPleskLicense(dataRequest, UserContext);
                    eXCreateKeyPleskLicense.Run();
                    operationResult = eXCreateKeyPleskLicense.Result;
                    break;
                case PleskMethods.TerminateKey:
                    EXTerminateKeyPleskLicense opTerminate = new EXTerminateKeyPleskLicense(dataRequest, UserContext);
                    opTerminate.Run();
                    operationResult = opTerminate.Result;

                    break;
            }

            return operationResult;            

        }


        private ReadModel.WFExecProcessPleskLicense_Response_DataProcessed setOperationResult(ReadModel.ProcessiLicenzePleskData data, ReadModel.WFExecProcessPleskLicense_DataProcessed operationResult)
        {
           
             
            var dataResult = new ReadModel.WFExecProcessPleskLicense_Response_DataProcessed
            {
                IDPleskLicense = data.IDPleskLicense,
                MetodoPlesk = data.Metodo,
                IDLicenza = data.IDLicenza,
                CodiceLicenza = string.Empty,
                ServizioChiamante = data.ServizioChiamante,
                StatoProcesso = operationResult.StatoProcesso,
                NumeroFase = operationResult.PhaseNumber,
                Success = operationResult.Success,
                Error= operationResult.ErrorDescription
            };


            return dataResult;
        }

        private DTO.ProcessiLicenzePleskData setDataRequest(ReadModel.ProcessiLicenzePleskData dataToProcess) 
        {
           return  new DTO.ProcessiLicenzePleskData
            {
                IDPleskLicense = dataToProcess.IDPleskLicense,
                IDMetodoPlesk = dataToProcess.IDMetodoPlesk,
                IDLicenza = dataToProcess.IDLicenza,
                ServizioChiamante = dataToProcess.ServizioChiamante,
                IDStatoProcesso = dataToProcess.IDStatoProcesso,
                ProcessBrokerRequest = dataToProcess.ProcessBrokerRequest,
                Metodo = dataToProcess.Metodo,
                TotaleFasi = dataToProcess.TotaleFasi,
                NumeroTentativi = dataToProcess.NumeroTentativi,
                StatoProcesso = dataToProcess.StatoProcesso,
                NumeroFase = dataToProcess.NumeroFase,
                DataInserimento = dataToProcess.DataInserimento,
                Evaso = dataToProcess.Evaso,
                DataElaborazione = dataToProcess.DataElaborazione,
                MessaggioElaborazione = dataToProcess.MessaggioElaborazione,
                NumeroTentativiEseguiti = dataToProcess.NumeroTentativiEseguiti,
                NumeroTentativiRestanti = dataToProcess.NumeroTentativiRestanti

            };
        }
        private List<ReadModel.ProcessiLicenzePleskData> GetProcessiLicenzeToProcess(int? maxDataToProcess)
        {
            int processoAperto = (int)ReadModel.Enums.PleskProcessStatus.Aperto;
            var dataToProcess = new List<ReadModel.ProcessiLicenzePleskData>();
            dataToProcess = technoPleskReadModelInterface.GetProcessiLicenzePlesk(IDStatiProcessoPlesk: processoAperto.ToString(), Limit: maxDataToProcess);
            if (maxDataToProcess.GetValueOrDefault(0)>0)
            {
                return dataToProcess.Take(maxDataToProcess.Value).ToList();
            }
            else
            {
                return dataToProcess;
            }
                
             
            
        }
       
        public override void Reverse()
        {
        }

        
    }
}