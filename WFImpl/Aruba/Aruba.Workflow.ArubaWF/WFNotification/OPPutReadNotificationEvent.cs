using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Managment.DAL.FullDAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Interfaces.Model;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFNotification
{
    public class OPPutReadNotificationEvent : OperationBase<DTO.ReadNotificationDetails, bool, ReadNotificationDetailsValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPutReadNotificationEvent(DTO.ReadNotificationDetails parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var contractModel = new NOTF_ModelInterface(UserContext);

                contractModel.UpdateNotificationEventAsRead(new DTO.ReadNotificationDetails { NotificationEventID = Parameter.NotificationEventID }, ContextUserName);

                Result = true;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_RESET_PASSWORD_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            if (Result != false)
            {

            }
        }
    }
}
