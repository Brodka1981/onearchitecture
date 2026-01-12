using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFBlacklist.Validators;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFBlacklist.Operations
{
    public class OPCreateBlacklistItem : OperationBase<DTO.Blacklist.CreateBlacklistItemInternal, bool, CreateBlacklistItemOperationValidator>
    {
        #region Constructor

        public OPCreateBlacklistItem(DTO.Blacklist.CreateBlacklistItemInternal parameter) : base(parameter) { }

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
            try
            {
                var model = new CUST_ModelInterface(UserContext);

                model.CreateBlacklistItem(Parameter.Item, Parameter.ItemTypeID, Parameter.CreatedBy, Parameter.Description, (int)DTO.Blacklist.BlacklistStatuses.Enabled, (int)DTO.Blacklist.BlacklistEntryTypes.Manual);    

                Result = true;
            }
            catch (WorkflowOperationException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion
    }
}