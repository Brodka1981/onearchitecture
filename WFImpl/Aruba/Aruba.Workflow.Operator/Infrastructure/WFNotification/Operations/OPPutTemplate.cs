using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.Infrastructure.Model.DTO.Notification;
using Aruba.Interfaces.Infrastructure.Model;

namespace Aruba.Workflow.Operator.Infrastructure.WFNotification.Operations
{
    public class OPPutTemplate : OperationBase<PutTemplateInternal, bool, NullWorkflowOperationValidator<PutTemplateInternal>>
    {
        public OPPutTemplate(PutTemplateInternal parameter) : base(parameter)
        {
        }

        public override bool CanRetry
        {
            get
            {
                return true;
            }
        }

        public override bool CanReverse
        {
            get
            {
                return false;
            }
        }

        public override void Reverse()
        {

        }

        public override void Run()
        {
            var model = new NOTIFICATION_ModelInterface(UserContext);
            model.UpdateTemplate(Parameter.NotificationId,
                Parameter.LanguageId,
                Parameter.ChannelId,
                Parameter.TemplateTitle,
                Parameter.TemplateContent,
                Parameter.GetTemplateParamtersAsPipedString(),
                UserContext.UserName);

            Result = true;
        }
    }
}
