using Aruba.Interfaces.Model;
using Aruba.Interfaces.Model.Validators.Blacklist;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFBlacklist.Operations
{
    public class OPImportCreateBlacklistItems : OperationBase<DTO.Blacklist.ImportCreateBlacklistItemsInternal, bool, NullWorkflowOperationValidator<DTO.Blacklist.ImportCreateBlacklistItemsInternal>>
    {
        #region Constructor

        public OPImportCreateBlacklistItems(DTO.Blacklist.ImportCreateBlacklistItemsInternal parameter) : base(parameter) { }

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
                if (!Parameter.OperationID.HasValue || Parameter.OperationID <= 0)
                    throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_OPERATION_ID);
                if (string.IsNullOrWhiteSpace(Parameter.ServiceUser))
                    throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_SERVICE_USER_NOT_SPECIFIED);

                var validator = new BlacklistItemValidator(UserContext);

                if(Parameter.Items != null)
                {
                    for (var i = 0; i < Parameter.Items.Length; i++)
                    {
                        var item = Parameter.Items[i];

                        try
                        {
                            item.CreatedBy = Parameter.ServiceUser;

                            validator.Validate(item);

                            model.CreateBlacklistItem(item.Item, item.ItemTypeID, item.CreatedBy, item.Description, (int)DTO.Blacklist.BlacklistStatuses.Enabled, (int)DTO.Blacklist.BlacklistEntryTypes.Auto);
                        }
                        catch (WorkflowOperationException wex)
                        {
                            if (wex.MessageCode.Code != MessageCodesBlacklist.VLD_BLACKLIST_ITEM_ALREADY_EXISTS.Code)
                            {
                                model.InsertBlackListImportError(Parameter.OperationID, item.Item, item.ItemTypeID, item.Description, wex.GetDescription(), item.CreatedBy);
                            }
                        }
                        catch (Exception ex)
                        {
                            model.InsertBlackListImportError(Parameter.OperationID, item.Item, item.ItemTypeID, item.Description, ex.ToString(), item.CreatedBy);
                        }

                        if (i % 100 == 0 && i != 0)
                        {
                            var percentComplete = (int)Math.Round((double)(100 * (i + 1)) / Parameter.Items.Length);
                            model.UpdateBlackListImportOperationProgress(Parameter.OperationID, percentComplete);
                        }
                    }
                }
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

            model.EndBlackListImportOperation(Parameter.OperationID, null);

            Result = true;
        }

        #endregion
    }
}