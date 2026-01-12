using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFBlacklist.Validators;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFBlacklist.Operations
{
    class OPEnableBlacklistItem : OperationBase<DTO.Blacklist.EnableBlacklistItemInternal, bool, EnableBlacklistItemOperationValidator>
    {
        #region Constructor

        public OPEnableBlacklistItem(DTO.Blacklist.EnableBlacklistItemInternal parameter) : base(parameter) { }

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

                model.EnableBlacklistItem(Parameter.ItemID, Parameter.Enable, Parameter.Description, Parameter.CreatedBy); 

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