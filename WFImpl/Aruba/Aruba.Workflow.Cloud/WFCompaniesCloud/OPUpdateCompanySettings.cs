using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud.WFCompaniesCloud
{
    public class OPUpdateCompanySettings : OperationBase<List<DTO.CloudCompanySetting>, bool, UpdateCompanySettingsValidator>
    {
        public OPUpdateCompanySettings(List<DTO.CloudCompanySetting> parameter) : base(parameter)
        {
        }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public override void Run()
        {
            Result = false;
            try
            {
                var cloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);

                foreach (var cs in Parameter)
                {
                    cloudModelInterface.UpdateCloudCompanySetting(cs);
                }

                Result = true;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_PUT_COMPANY_SETTINGS)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse(){}
    }
}
