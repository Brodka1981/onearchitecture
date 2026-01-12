using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Cloud.WFCompaniesCloud
{
    public class OPInsertCompanySettings : OperationBase<List<DTO.CloudCompanySetting>, bool, InsertCompanySettingsValidator>
    {
        public OPInsertCompanySettings(List<DTO.CloudCompanySetting> parameter) : base(parameter)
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
                    cloudModelInterface.InsertCloudCompanySettings(cs);
                }

                Result = true;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_POST_COMPANY_SETTINGS)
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
