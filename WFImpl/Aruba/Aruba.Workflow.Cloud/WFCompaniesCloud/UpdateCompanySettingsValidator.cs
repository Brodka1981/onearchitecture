using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud.WFCompaniesCloud
{
    public class UpdateCompanySettingsValidator : WorkflowOperationValidatorBase<List<DTO.CloudCompanySetting>>
    {
        public override void Validate(List<DTO.CloudCompanySetting> body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_PUT_COMPANY_SETTINGS);
            
            TECHNO_CLOUD_ReadModelInterface readModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);

            foreach (var companySetting in body)
            {
                if (companySetting.CompanyID <= 0)
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_COMPANY_SETTINGS_COMPANY_NOT_VALID);

                if (string.IsNullOrWhiteSpace(companySetting.Key))
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_COMPANY_SETTINGS_KEY_EMPTY);

                if (string.IsNullOrWhiteSpace(companySetting.Value))
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_COMPANY_SETTINGS_VALUE_EMPTY);

                if(!readModel.CheckCloudCompanySettingExists(companySetting.CompanyID, companySetting.Key))
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_PUT_COMPANY_SETTINGS_NOT_EXISTS);

                if (!Enum.IsDefined(typeof (CloudCompanySettingsStatus), companySetting.Status))
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_PUT_COMPANY_SETTINGS_STATUS_NOT_VALID);
            }
        }
    }
}
