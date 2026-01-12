using Aruba.Interfaces.Connectivity.MessageNet;
using Aruba.Interfaces.ReadModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using Acs = Aruba.Interfaces.Connectivity.Acs;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;

namespace Aruba.Workflow.Connectivity.MigrationKit.Operations
{
    public class OPDeleteMigrationList : OperationBase<DTO.MigrationKitDeleteListRequest, ReadModel.MigrationKitDeleteListResponse, NullWorkflowOperationValidator<DTO.MigrationKitDeleteListRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public OPDeleteMigrationList(DTO.MigrationKitDeleteListRequest parameter) : base(parameter)
        {
            this.deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.MigrationKitDeleteListResponse();
            try
            {
                deliveryReadModelInterface.DeleteMigrationKitList(Parameter.ListId, UserContext.UserName);
                Result.IsSuccess = true;
            }
            catch (WorkflowOperationException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                Result.IsSuccess = false;
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_MIGRATIONKIT_DELETLIST_FAILURE, ex);
            }
        }

        public override void Reverse()
        {

        }
    }
}
