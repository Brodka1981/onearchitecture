using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;
using System.Linq;

namespace Aruba.WebApi.Cloud.Controllers.Abuse
{
    public class AbuseController : ApiControllerBase
    {
        public static DateTime DateTimeNow
        {
            get
            {
                DateTime dt = DateTime.Now;
                return new DateTime(dt.Year, dt.Month, dt.Day, 
                    dt.Hour, dt.Minute, dt.Second, 
                    dt.Millisecond,
                    DateTimeKind.Unspecified);
            }
        }

        [HttpPost]
        public ApiResponse<PaginatedResult<AbuseCloudModel>> GetAbuseCloud([FromBody]DTO.GetAbuseCloudRequest request)
        {
            ApiResponse<PaginatedResult<AbuseCloudModel>> response = new ApiResponse<PaginatedResult<AbuseCloudModel>>();

            try
            {
                var validator = new GetAbuseCloudValidator(this);
                validator.Validate(request);

                var readModel = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
                response.Body = readModel.GetAbuseCloud(request);
                response.Success = true;
            }
            catch(WorkflowOperationException woex)
            {
                response = new ApiResponse<PaginatedResult<AbuseCloudModel>>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<PaginatedResult<AbuseCloudModel>>(MessageCodesCloud.ERR_CLOUD_ABUSE_GENERIC);
                response.ExceptionMessage = e.Message;
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<PaginatedResult<AbuseCloudHistoryModel>> GetAbuseCloudHistories([FromBody]DTO.GetAbuseCloudHistoryRequest request)
        {
            var response = new ApiResponse<PaginatedResult<AbuseCloudHistoryModel>>();

            try
            {
                var validator = new GetAbuseCloudHistoryRequestValidator(this);
                validator.Validate(request);

                var readModel = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
                response.Body = readModel.GetAbuseCloudHistories(request);
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<PaginatedResult<AbuseCloudHistoryModel>>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<PaginatedResult<AbuseCloudHistoryModel>>(MessageCodesCloud.ERR_CLOUD_ABUSE_GENERIC);
                response.ExceptionMessage = e.Message;
            }

            return response;
        }


        public ApiResponse<PaginatedResult<AbuseIPAddressModel>> GetAbuseCloudIPs(int? idIP, int? idSegnalazione, DateTime? dataDisconnessione, int? pageNum = null, int? pageSize = null)
        {
            ApiResponse<PaginatedResult<AbuseIPAddressModel>> response = new ApiResponse<PaginatedResult<AbuseIPAddressModel>>();
            try
            {
                if ((pageNum.HasValue && pageNum < 0) || (pageSize.HasValue && pageSize < 0))
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_PAGINATION_WRONG_OPT);
                if (dataDisconnessione.HasValue && dataDisconnessione.Value > DateTimeNow)
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_DATE_IN_FUTURE);

                var readModel = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
                response.Body = readModel.GetAbuseCloudIps(idIP, idSegnalazione, dataDisconnessione, pageNum, pageSize);
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<PaginatedResult<AbuseIPAddressModel>>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<PaginatedResult<AbuseIPAddressModel>>(MessageCodesCloud.ERR_CLOUD_ABUSE_GENERIC_IPS.AddPar(idSegnalazione));
                response.ExceptionMessage = e.Message;
            }

            return response;
        }

        public ApiResponse<PaginatedResult<AbuseNotaModel>> GetAbuseCloudNotes(int? idSegnalazione = null, int? idNota = null, int? pageNum = null, int? pageSize = null)
        {
            ApiResponse<PaginatedResult<AbuseNotaModel>> response = new ApiResponse<PaginatedResult<AbuseNotaModel>>();
            try
            {
                if ((pageNum.HasValue && pageNum < 0) || (pageSize.HasValue && pageSize < 0))
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_PAGINATION_WRONG_OPT);

                var readModel = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
                response.Body = readModel.GetAbuseCloudNotes(idNota, idSegnalazione, pageNum, pageSize);
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<PaginatedResult<AbuseNotaModel>>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<PaginatedResult<AbuseNotaModel>>(
                    MessageCodesCloud.ERR_CLOUD_ABUSE_GENERIC_NOTES.AddPar(idSegnalazione))
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }

        public ApiResponse<int> PostAbuseCloud([FromBody]DTO.AbuseCloud request)
        {
            ApiResponse<int> response = new ApiResponse<int>();
            try
            {
                var validator = new AbuseCloudInsertRequestValidator(this);

                validator.Validate(request);

                response = ExecuteWorkflow<DTO.AbuseCloud, int>(request);

                //response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<int>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<int>(MessageCodesCloud.ERR_CLOUD_ABUSE_POST_ABUSE_CLOUD_GENERIC)
                {
                    ExceptionMessage = e.Message
                };
            }
            return response;
        }

        [HttpGet]
        public ApiResponse<List<string>> GetAbuseCloudOperators()
        {
            ApiResponse<List<string>> response = new ApiResponse<List<string>>();
            try
            {

                var readModel = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
                response.Body = readModel.GetAbuseCloudOperators();
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<List<string>>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<List<string>>();
                response.ExceptionMessage = e.Message;
            }

            return response;
        }

        [HttpDelete]
        public ApiResponse<bool> DeleteAbuseCloud(int request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>();
            try
            {
                var validator = new AbuseCloudDelRequestValidator(this);
                validator.Validate(request);

                var abuse = new DTO.AbuseCloud() { IDSegnalazione = request };

                response = ExecuteWorkflow<DTO.AbuseCloud, bool>(abuse);
                //response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<bool>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<bool>(MessageCodesCloud.ERR_CLOUD_ABUSE_DELETE_ABUSE_CLOUD_GENERIC)
                {
                    ExceptionMessage = e.Message
                };
            }
            return response;
        }

        public ApiResponse<bool> PutAbuseCloud([FromBody]DTO.AbuseCloud request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>();
            try
            {
                var validator = new AbuseCloudModifyRequestValidator(this);
                validator.Validate(request);

                response = ExecuteWorkflow<DTO.AbuseCloud, bool>(request);
                //response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<bool>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<bool>(MessageCodesCloud.ERR_CLOUD_ABUSE_PUT_ABUSE_CLOUD_GENERIC)
                {
                    ExceptionMessage = e.Message
                };
            }
            return response;
        }

        public ApiResponse<bool> PutAbuseCloud_IP([FromBody]DTO.AbuseIPAddress request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>();
            try
            {
                var validator = new AbuseCloudIPModifyRequestValidator(this);
                validator.Validate(request);

                response = ExecuteWorkflow<DTO.AbuseIPAddress, bool>(request);
                //response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<bool>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<bool>(MessageCodesCloud.ERR_CLOUD_ABUSE_PUT_ABUSE_CLOUD_IP_GENERIC)
                {
                    ExceptionMessage = e.Message
                };
            }
            return response;
        }

        public ApiResponse<bool> PostAbuseCloud_IP([FromBody]DTO.AbuseIPAddress request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>();
            try
            {
                var validator = new AbuseCloudIPAddRequestValidator(this);
                validator.Validate(request);

                response = ExecuteWorkflow<DTO.AbuseIPAddress, bool>(request);
                //response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<bool>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<bool>(MessageCodesCloud.ERR_CLOUD_ABUSE_POST_ABUSE_CLOUD_IP_GENERIC)
                {
                    ExceptionMessage = e.Message
                };
            }
            return response;
        }

        [HttpDelete]
        public ApiResponse<bool> DeleteAbuseCloud_IP(int request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>();
            try
            {
                var ip = new DTO.AbuseIPAddress() { IDIp = request };

                var validator = new AbuseCloudIPDelRequestValidator(this);
                validator.Validate(request);

                response = ExecuteWorkflow<DTO.AbuseIPAddress, bool>(ip);
                //response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<bool>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<bool>(MessageCodesCloud.ERR_CLOUD_ABUSE_DELETE_ABUSE_CLOUD_IP_GENERIC)
                {
                    ExceptionMessage = e.Message
                };
            }
            return response;
        }

        public ApiResponse<bool> PutAbuseCloud_Note([FromBody]DTO.AbuseNota request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>();
            try
            {
                var validator = new AbuseCloudNotaModifyRequestValidator(this);
                validator.Validate(request);

                response = ExecuteWorkflow<DTO.AbuseNota, bool>(request);
                //response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<bool>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<bool>(MessageCodesCloud.ERR_CLOUD_ABUSE_PUT_ABUSE_CLOUD_NOTE_GENERIC)
                {
                    ExceptionMessage = e.Message
                };
            }
            return response;
        }

        public ApiResponse<bool> PostAbuseCloud_Note([FromBody]DTO.AbuseNota request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>();
            try
            {
                var validator = new AbuseCloudNotaAddRequestValidator(this);
                validator.Validate(request);

                response = ExecuteWorkflow<DTO.AbuseNota, bool>(request);
                //response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<bool>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<bool>(MessageCodesCloud.ERR_CLOUD_ABUSE_POST_ABUSE_CLOUD_NOTE_GENERIC)
                {
                    ExceptionMessage = e.Message
                };
            }
            return response;
        }

        //[HttpDelete]
        [HttpPost]
        public ApiResponse<bool> DeleteAbuseCloud_Note(int request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>();
            try
            {
                var nota = new DTO.AbuseNota() { IDNota = request };

                var validator = new AbuseCloudNotaDelRequestValidator(this);
                validator.Validate(request);

                response = ExecuteWorkflow<DTO.AbuseNota, bool>(nota);
                //response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<bool>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<bool>(MessageCodesCloud.ERR_CLOUD_ABUSE_DELETE_ABUSE_CLOUD_NOTE_GENERIC)
                {
                    ExceptionMessage = e.Message
                };
            }
            return response;
        }
        
        [HttpPost]
        public ApiResponse<bool> SetUserSuspended([FromBody]DTO.SetUserSuspendedAbuseRequest request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>();
            try
            {
                var validator = new SetUserSuspendedValidator(this);
                validator.Validate(request);

                response = ExecuteWorkflow<DTO.SetUserSuspendedAbuseRequest, bool>(request);
                //response.Success = response.Body;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<bool>(woex.MessageCode);
            }
            catch(Exception e)
            {
                response = new ApiResponse<bool>(MessageCodesCloud.ERR_CLOUD_ABUSE_SET_USER_SUSPENDED_GENERIC)
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<bool> SetAbuseBlockVM([FromBody]DTO.SetAbuseBlockVMRequest request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>();
            try
            {
                var validator = new SetAbuseBlockVMRequestValidator(this);
                validator.Validate(request);

                response = ExecuteWorkflow<DTO.SetAbuseBlockVMRequest, bool>(request);
                //response.Success = response.Body;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<bool>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<bool>(MessageCodesCloud.ERR_CLOUD_ABUSE_GENERIC)
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<int> SetCloseGracefully([FromBody]int request)
        {
            ApiResponse<int> response = new ApiResponse<int>();
            try
            {
                var s = new DTO.AbuseCloud() { IDSegnalazione = request };

                var validator = new SetCloseGracefullyRequestValidator(this);
                validator.Validate(request);

                response = ExecuteWorkflow<DTO.AbuseCloud, int>(s);
                //response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<int>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<int>(MessageCodesCloud.ERR_CLOUD_ABUSE_GENERIC)
                {
                    ExceptionMessage = e.Message
                };
            }
            return response;
        }

        [HttpPost]
        public ApiResponse<int> SetCloseNegative([FromBody]int request)
        {
            ApiResponse<int> response = new ApiResponse<int>();
            try
            {
                var s = new DTO.AbuseCloud() { IDSegnalazione = request };

                var validator = new SetCloseNegativeRequestValidator(this);
                validator.Validate(request);

                response = ExecuteWorkflow<DTO.AbuseCloud, int>(s);
                //response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<int>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<int>(MessageCodesCloud.ERR_CLOUD_ABUSE_GENERIC)
                {
                    ExceptionMessage = e.Message
                };
            }
            return response;
        }

        [HttpPost]
        public ApiResponse<DTO.AbuseCloud> PostAskmeRequest([FromBody]int request)
        {
            ApiResponse<DTO.AbuseCloud> response = new ApiResponse<DTO.AbuseCloud>();
            try
            {
                var s = new DTO.AbuseCloud() { IDSegnalazione = request };

                var validator = new PostAskmeRequestValidator(this);
                validator.Validate(request);

                response = ExecuteWorkflow<DTO.AbuseCloud, DTO.AbuseCloud>(s);
                //response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<DTO.AbuseCloud>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<DTO.AbuseCloud>(MessageCodesCloud.ERR_CLOUD_ABUSE_POST_ASKME_GENERIC)
                {
                    ExceptionMessage = e.Message
                };
            }
            return response;
        }


        [HttpGet]
        public ApiResponse<List<AbuseTipiAttaccoModel>> GetAbuseTipiAttacco()
        {
            ApiResponse<List<AbuseTipiAttaccoModel>> response = new ApiResponse<List<AbuseTipiAttaccoModel>>();

            try
            {
                var readModel = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
                response.Body = readModel.GetAbuseTipiAttacco();
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<List<AbuseTipiAttaccoModel>>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<List<AbuseTipiAttaccoModel>>(MessageCodesCloud.ERR_CLOUD_ABUSE_GENERIC);
                response.ExceptionMessage = e.Message;
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<List<AbuseStatiSegnalazioniModel>> GetAbuseStatiSegnalazioni()
        {
            ApiResponse<List<AbuseStatiSegnalazioniModel>> response = new ApiResponse<List<AbuseStatiSegnalazioniModel>>();

            try
            {
                var readModel = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
                response.Body = readModel.GetAbuseStatiSegnalazioni();
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<List<AbuseStatiSegnalazioniModel>>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<List<AbuseStatiSegnalazioniModel>>(MessageCodesCloud.ERR_CLOUD_ABUSE_GENERIC);
                response.ExceptionMessage = e.Message;
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<List<AbuseSettingsModel>> GetAbuseSettings()
        {
            ApiResponse<List<AbuseSettingsModel>> response = new ApiResponse<List<AbuseSettingsModel>>();

            try
            {
                var readModel = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
                response.Body = readModel.GetAbuseSettings();
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<List<AbuseSettingsModel>>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<List<AbuseSettingsModel>>(MessageCodesCloud.ERR_CLOUD_ABUSE_GENERIC);
                response.ExceptionMessage = e.Message;
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<List<AbuseTipoSegnalazione>> GetAbuseTipiSegnalazione()
        {
            ApiResponse<List<AbuseTipoSegnalazione>> response = new ApiResponse<List<AbuseTipoSegnalazione>>();

            try
            {
                var readModel = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
                response.Body = readModel.GetAbuseTipiSegnalazione();
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<List<AbuseTipoSegnalazione>>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<List<AbuseTipoSegnalazione>>(MessageCodesCloud.ERR_CLOUD_ABUSE_GENERIC);
                response.ExceptionMessage = e.Message;
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<List<AbuseCloudUserStatus>> GetAbuseCloudUserStatuses()
        {
            ApiResponse<List<AbuseCloudUserStatus>> response = new ApiResponse<List<AbuseCloudUserStatus>>();

            try
            {
                var b = ((CloudUserStatus[])Enum.GetValues(typeof(CloudUserStatus))).ToList()
                    .Select(x => new AbuseCloudUserStatus() {
                        Value = (int)x,
                        Name = x.ToString() })
                        .OrderBy(x => x.Value)
                        .ToList();
                
                response.Body = b;
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<List<AbuseCloudUserStatus>>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<List<AbuseCloudUserStatus>>(MessageCodesCloud.ERR_CLOUD_ABUSE_GENERIC);
                response.ExceptionMessage = e.Message;
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<List<AbuseSTD_Stati>> GetAbuseSTD_Stati()
        {
            ApiResponse<List<AbuseSTD_Stati>> response = new ApiResponse<List<AbuseSTD_Stati>>();

            try
            {
                var readModel = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
                response.Body = readModel.GetAbuseSTD_Stati();
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<List<AbuseSTD_Stati>>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<List<AbuseSTD_Stati>>(MessageCodesCloud.ERR_CLOUD_ABUSE_GENERIC);
                response.ExceptionMessage = e.Message;
            }

            return response;
        }

        [HttpPost]
        [Obsolete("ASKME methods are deprecated.")]
        public ApiResponse<bool> PostAskmeComment([FromBody]DTO.AskmeCommentPostDTO request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>();
            try
            {
                //var s = new DTO.AbuseCloud() { IDSegnalazione = request.IDSegnalazione };
                var validator = new PostAskmeCommentValidator(this);
                validator.Validate(request);

                response = ExecuteWorkflow<DTO.AskmeCommentPostDTO, bool>(request);
                //response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<bool>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<bool>(MessageCodesCloud.ERR_CLOUD_ABUSE_POST_ASKME_GENERIC)
                {
                    ExceptionMessage = e.Message
                };
            }
            return response;
        }
    }
}
