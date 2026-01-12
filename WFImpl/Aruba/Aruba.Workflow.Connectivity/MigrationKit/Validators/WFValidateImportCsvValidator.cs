using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.MigrationKit.Validators
{
    public class WFValidateImportCsvValidator : WorkflowOperationValidatorBase<DTO.MigrationKitValidateImportCsvRequest>
    {
        public override void Validate(DTO.MigrationKitValidateImportCsvRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }
        }
    }
}
