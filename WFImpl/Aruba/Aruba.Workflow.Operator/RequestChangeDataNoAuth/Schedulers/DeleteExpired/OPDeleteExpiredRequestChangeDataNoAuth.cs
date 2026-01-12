using System;
using System.Configuration;
using System.Linq;
using System.Collections.Generic;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Interfaces.Model;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.DTO.Enums;
 
using System.Threading.Tasks.Dataflow;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Threading;
using System.Collections;

namespace Aruba.Workflow.Operator
{
    public class OPDeleteExpiredRequestChangeDataNoAuth : OperationBase<DTO.DeleteExpiredRequestChangeDataNoAuthParameter, DeleteExpiredRequestChangeDataNoAuthResult, NullWorkflowOperationValidator<DTO.DeleteExpiredRequestChangeDataNoAuthParameter>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPDeleteExpiredRequestChangeDataNoAuth(DTO.DeleteExpiredRequestChangeDataNoAuthParameter parameter) : base(parameter) { }
        
        public override void Run()
        {
            try
            {
                var afterNumHoursDraftRequestRemove =  ConfigurationManager.AppSettings["RequestDataNoAuth.AfterNumHoursDraftRequestRemove"].ToInt(); 
                var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);
                var procedureInterne_ReadModelInterface = new ProcedureInterne_ReadModelInterface(UserContext);

                //Get requests to delete
                var requestIdsToDelete = procedureInterne_ReadModelInterface.RequestChangeDataNoAuth_GetRequestsDraftToDelete(afterNumHoursDraftRequestRemove);

                Result = new DeleteExpiredRequestChangeDataNoAuthResult() {
                    NumRequestsFound = requestIdsToDelete.Count,
                    Details = new List<DeleteExpiredRequestChangeDataNoAuthResultDetail>()
                };
                
                foreach (var requestIdToDelete in requestIdsToDelete)
                {
                    string error = null;
                    string practiceId = null;
                    bool deleted = false;

                    try
                    {
                        var requestDetail = procedureInterne_ReadModelInterface.RequestChangeDataNoAuth_GetRequestDetail(requestIdToDelete);
                        if (requestDetail != null)
                        {
                            practiceId = requestDetail.PracticeId;

                            //Delete attachments
                            foreach (var attachment in requestDetail.Attachments)
                            {
                                if (!string.IsNullOrWhiteSpace(attachment.PathShare))
                                {
                                    var resultDeleteInShare = procedureInterne_ModelInterface.RequestChangeDataNoAuth_DeleteAttachmentFileInShare(attachment.PathShare);
                                }                                
                            }

                            //Delete all datas for requestId
                            procedureInterne_ModelInterface.RequestChangeDataNoAuth_DeleteRequest(requestIdToDelete);
                            deleted = true;
                        }
                        else
                        {
                            throw new Exception("Request not found");
                        }                        
                    }
                    catch(Exception ex)
                    {
                        error = ex.Message;
                    }
                    finally
                    {
                        Result.Details.Add(new DeleteExpiredRequestChangeDataNoAuthResultDetail()
                        {
                            Error = error,
                            PracticeId = practiceId,
                            RequestId = requestIdToDelete,    
                            Deleted = deleted
                        });
                    }                    
                }
                
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesRequestChangeDataNoAuth.ERR_DELETE_EXPIRED_REQUESTS, e))
                {
                    SystemException = e
                };
            }
        }        

        public override void Reverse()
        {
        }
    }

}