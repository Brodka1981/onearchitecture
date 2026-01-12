using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFBlacklist.Validators;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFBlacklist.Operations
{
    class OPDeleteBlacklistItem : OperationBase<DTO.Blacklist.DeleteBlacklistItemInternal, bool, DeleteBlacklistItemOperationValidator>
    {
        #region Constructor

        public OPDeleteBlacklistItem(DTO.Blacklist.DeleteBlacklistItemInternal parameter) : base(parameter) { }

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

                model.DeleteBlacklistItem(Parameter.ItemID, Parameter.Description, Parameter.CreatedBy);   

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