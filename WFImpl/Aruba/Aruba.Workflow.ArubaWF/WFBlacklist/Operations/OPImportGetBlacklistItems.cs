using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFBlacklist.Helpers;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFBlacklist.Operations
{
    public class OPImportGetBlacklistItems : OperationBase<DTO.Blacklist.ImportGetBlacklistItemsInternal, DTO.Blacklist.CreateBlacklistItemInternal[], NullWorkflowOperationValidator<DTO.Blacklist.ImportGetBlacklistItemsInternal>>
    {
        #region Constructor

        public OPImportGetBlacklistItems(DTO.Blacklist.ImportGetBlacklistItemsInternal parameter) : base(parameter) { }

        #endregion

        #region Overrides

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override void Reverse()
        {
        }

        #endregion

        #region Run method

        public override void Run()
        {
            var model = new CUST_ModelInterface(UserContext);

            try
            {
                if (Parameter == null)
                    throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_PARAMETER);
                if (string.IsNullOrWhiteSpace(Parameter.ServiceUrl))
                    throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_SERVICE_URL);

                var items = SimpleHttpClient.Create().Get<DTO.Blacklist.CreateBlacklistItemInternal[]>(Parameter.ServiceUrl).Result;

                if (items == null)
                    throw new WorkflowOperationException(MessageCodesBlacklist.ERR_BLACKLIST_ITEMS_NOT_FOUND.AddPar(Parameter.ServiceUrl));

                Result = items;
            }
            catch (WorkflowOperationException ex)
            {
                model.EndBlackListImportOperation(Parameter.OperationID, ex.GetDescription());
                throw ex;
            }
            catch (Exception ex)
            {
                model.EndBlackListImportOperation(Parameter.OperationID, string.Format(
                    "[Message]: {0}, [Source]: {1}, [Stack]: {2}, [InnerException Message]: {3}, [InnerException Source]: {4}, [InnerException Stack]: {5}", 
                    ex.Message, 
                    ex.Source, 
                    ex.StackTrace, 
                    ex.InnerException != null ? ex.InnerException.Message : null,
                    ex.InnerException != null ? ex.InnerException.Source : null,
                    ex.InnerException != null ? ex.InnerException.StackTrace : null));
                throw ex;
            }
        }

        #endregion
    }
}