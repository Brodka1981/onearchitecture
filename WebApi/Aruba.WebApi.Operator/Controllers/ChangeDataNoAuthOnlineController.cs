using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web.Http;
using Aruba.Business.DTO;
using Aruba.Business.DTO.ProcedureInterne.ChangeDataNoAuthOnline.TransactionsOperation;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Transactions;
using System.Threading.Tasks;
using Aruba.Business.DTO.Enums;

namespace Aruba.WebApi.Operator.Controllers
{
    public class ChangeDataNoAuthOnlineController : ApiControllerBase
    {
        private static readonly List<ResponseChangeDataNoAuthOnline> DossierList = new List<ResponseChangeDataNoAuthOnline>();
        public ChangeDataNoAuthOnlineController()
        {
            //MockDataGenerator.GenerateMockResponse();
        }
        [HttpPost]
        public ApiResponse<ResponseChangeDataNoAuthOnline> CreateDossier(RequestChangeDataNoAuthOnline request)
        {
            var readModel = new ProcedureInterne_ReadModelInterface(UserContext);
            var dbResponse = Get_Dossiers_List(pec: request.Pec, returnFullList: true);
            var response = new ApiResponse<ResponseGetDossier>();
            if (praticaEsiste(dbResponse))
                return new ApiResponse<ResponseChangeDataNoAuthOnline> { ResultMessage = "già presente una pratica", ResultCode = "400", Success = false };

            return ExecuteWorkflow<RequestChangeDataNoAuthOnline, ResponseChangeDataNoAuthOnline>(request);
        }
        [HttpPost]
        public ApiResponse<ResponseChangeDataNoAuthOnline> CreateTransaction(CreateTransactionReq request)
        {
            //  1.  Need to precompile a pdf with provided rules
            //  2.  Before being send to IDS the compiled pdf form must be  saved in a new dedicated path within the network share
            //      \\<storage-root>\cb181571-8a48-4f7b-9401-770e57fd984a\ModuloRichiestaVariazioneDati.pdf
            //  3.  

            //If the generation and saving of the form were successful, the system must call the IDS POST CreateTransaction
            //request.Validate();

            return new ApiResponse<ResponseChangeDataNoAuthOnline>
            {
                Success = true,
                Body = null
            };
        }
        [HttpPost]
        public ApiResponse<bool> SetIdsTransactionStatus(string transactionId, string transactionStatus, string transactionType)
        {
            RequestIdsTransactionStatus request = new RequestIdsTransactionStatus
            {
                TransactionId = transactionId.Replace("#", "").ToInt(),
                TransactionStatus = transactionStatus.Replace("#", ""),
                TransactionType = transactionType.Replace("#", "")
            };
            return ExecuteWorkflow<RequestIdsTransactionStatus, bool>(request);
        }

        [HttpPost]
        public void TEST_SetIdsTransactionStatus()
        {
            string url = "https://api.aruba.it/Operator/api/ChangeDataNoAuthOnline/SetIdsTransactionStatus/2713584/Active/CIE";
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    // Send the POST request
                    var response = client.PostAsync(url, null);

                }
                catch (HttpRequestException e)
                {
                    // Output any errors
                    Console.WriteLine($"Request error: {e.Message}");
                }
            }
        }
        [HttpGet]
        public ApiResponse<ResponseGetDossier> GetDossier(string DossierGuid = null, string Pec = null, int IdsTransactionId = 0)
        {
            Validate(DossierGuid, Pec, IdsTransactionId);
            var response = new ApiResponse<ResponseGetDossier>();
            try
            {
                RequestGetDossier reqGetDossier = new RequestGetDossier();
                Guid? _dossierGuid = null;
                reqGetDossier.DossierGuid = string.IsNullOrEmpty(DossierGuid) ? _dossierGuid : Guid.Parse(DossierGuid);
                var readModel = new ProcedureInterne_ReadModelInterface(UserContext);
                var dbResponse = readModel.RequestChangeDataNoAuthOnline_GetDossier(new RequestGetDossier { DossierGuid = reqGetDossier.DossierGuid, Pec = Pec, IdsTransactionId = IdsTransactionId });
                response.Body = dbResponse;
                if (dbResponse.Dossiers.Count == 0)
                {
                    response.ResultMessage = "No Record Found";
                    response.ResultCode = "404";
                }
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesRequestChangeDataNoAuth.ERR_GET_REQUEST_DETAILS);
                response.ExceptionMessage = e.ToString();
            }
            return response;
        }
        [HttpPut]
        public ApiResponse<ResponseChangeDataNoAuthOnline> UpdateDossier(RequestChangeDataNoAuthOnlineUpdate request)
        {
            if (request.SubmitDossier)
            {
                var dbResponse = Get_Dossiers_List(request.DossierGuid);

                if (!dbResponse.Dossiers.Any())
                    return new ApiResponse<ResponseChangeDataNoAuthOnline> { ResultMessage = "dossier not found", ResultCode = "404", Success = true };
                var lastDossier = dbResponse.Dossiers.FirstOrDefault();

                //faccio dei controlli su dati che mi arrivano nel caso del submit

                //se la NewEmail mi arriva vuota e ce l'ho sul db, vado a sovrascrivela
                if (string.IsNullOrEmpty(request.NewEmail))
                {
                    request.NewEmail = lastDossier.NewEmail;
                }
                //se la NewEmailValidationUtcDate mi arriva vuota e ce l'ho sul db, vado a sovrascrivela
                if (!request.NewEmailValidationUtcDate.HasValue)
                {
                    request.NewEmailValidationUtcDate = lastDossier.NewEmailValidationUtcDate;
                }
                //se la maNewMobilePhoneil mi arriva vuota e ce l'ho sul db, vado a sovrascrivela
                if (string.IsNullOrEmpty(request.NewMobilePhone))
                {
                    request.NewMobilePhone = lastDossier.NewMobilePhone;
                }
                //se la NewMobilePhoneValidationUtcDate mi arriva vuota e ce l'ho sul db, vado a sovrascrivela
                if (!request.NewMobilePhoneValidationUtcDate.HasValue)
                {
                    request.NewMobilePhoneValidationUtcDate = lastDossier.NewMobilePhoneValidationUtcDate;
                }
                //se la NewOtpSerialNumber mi arriva vuota e ce l'ho sul db, vado a sovrascrivela
                if (string.IsNullOrEmpty(request.NewOtpSerialNumber))
                {
                    request.NewOtpSerialNumber = lastDossier.NewOtpSerialNumber;
                }
                //se la NewOtpValidationUtcDate mi arriva vuota e ce l'ho sul db, vado a sovrascrivela
                if (!request.NewOtpValidationUtcDate.HasValue)
                {
                    request.NewOtpValidationUtcDate = lastDossier.NewOtpValidationUtcDate;
                }

                if (string.IsNullOrEmpty(request.NewEmail) && string.IsNullOrEmpty(request.NewMobilePhone) && string.IsNullOrEmpty(request.NewOtpSerialNumber))
                    return new ApiResponse<ResponseChangeDataNoAuthOnline> { ResultMessage = "Bad Request", ResultCode = "400", Success = false };

                if (!string.IsNullOrEmpty(request.NewEmail) && request.NewEmailValidationUtcDate == null)
                    return new ApiResponse<ResponseChangeDataNoAuthOnline> { ResultMessage = "Bad Request", ResultCode = "400", Success = false };

                if (!string.IsNullOrEmpty(request.NewMobilePhone) && request.NewMobilePhoneValidationUtcDate == null)
                    return new ApiResponse<ResponseChangeDataNoAuthOnline> { ResultMessage = "Bad Request", ResultCode = "400", Success = false };

                if (!string.IsNullOrEmpty(request.NewOtpSerialNumber) && request.NewOtpValidationUtcDate == null)
                    return new ApiResponse<ResponseChangeDataNoAuthOnline> { ResultMessage = "Bad Request", ResultCode = "400", Success = false };

                var praticaEsiste = IsProcessing_Or_IdentificationPending(lastDossier.Status);
                if (praticaEsiste)
                    return new ApiResponse<ResponseChangeDataNoAuthOnline> { ResultMessage = "già presente una pratica", ResultCode = "400", Success = false };

            }

            return ExecuteWorkflow<RequestChangeDataNoAuthOnlineUpdate, ResponseChangeDataNoAuthOnline>(request);
        }

        public ApiResponse<bool> DeleteDossier(string dossierGuid)
        {
            return ExecuteWorkflow<RequestChangeDataNoAuthOnlineDelete, bool>(new RequestChangeDataNoAuthOnlineDelete { DossierGuid = dossierGuid });
        }
        #region PrivateMethods
        private void Validate(string DossierGuid, string Pec = null, int? IdsTransactionId = 0)
        {
            if (!string.IsNullOrEmpty(Pec) && !Utils.ValidationHelper.IsValidEmailAddress(Pec))
                throw new ArgumentException("Invalid email address", nameof(DossierGuid));

            if (string.IsNullOrEmpty(Pec) && IdsTransactionId == 0 && !Utils.ValidationHelper.IsValidGuid(null, DossierGuid))
                throw new ArgumentException("Invalid guid format", nameof(DossierGuid));

            if (!Utils.ValidationHelper.IsValidGuid(null, DossierGuid) && string.IsNullOrEmpty(Pec) && IdsTransactionId == 0)
                throw new ArgumentException("Make sure at least one parameter must has a value, all parameters cannot be null", nameof(DossierGuid));
        }

        private ResponseGetDossier Get_Dossiers_List(string dossierId = null, string pec = null, bool returnFullList = false)
        {
            var readModel = new ProcedureInterne_ReadModelInterface(UserContext);
            var requestGetDossier = new RequestGetDossier();
            Guid? dossierGuid = null;
            requestGetDossier.DossierGuid = string.IsNullOrEmpty(dossierId) ? dossierGuid : Guid.Parse(dossierId);
            requestGetDossier.Pec = string.IsNullOrEmpty(pec) ? null : pec;
            return readModel.RequestChangeDataNoAuthOnline_GetDossier(requestGetDossier);
        }

        private bool praticaEsiste(ResponseGetDossier dbResponse)
        {
            if (dbResponse.Dossiers.Any())
            {
                var praticaEsiste = dbResponse.Dossiers.Where(x => x.DossierType.ToUpper() == "REM" && IsProcessing_Or_IdentificationPending(x.Status)).FirstOrDefault();
                return (praticaEsiste != null);
            }
            return false;
        }

        private bool IsProcessing_Or_IdentificationPending(string status)
        {
            return Extender.Equals_IgnoreCase(status, ChangeDataNoAuthOnlineDossierStatus.Processing) ||
                    Extender.Equals_IgnoreCase(status, ChangeDataNoAuthOnlineDossierStatus.Identification_pending);
        }
        #endregion


    }




}
