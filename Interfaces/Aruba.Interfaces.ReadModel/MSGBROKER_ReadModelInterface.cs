using System;
using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.DAL;

namespace Aruba.Interfaces.ReadModel
{
    public class MSGBROKER_ReadModelInterface : ModelInterfaceBase
    {        
        ArubaMessageBrokerReadDAL dalConfig = new ArubaMessageBrokerReadDAL();

        public MSGBROKER_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {   
        }

        public DateTime GetSchedulerLastExecutionDate(string schedulerName)
        {
            return ArubaMessageBrokerDal.GetLastSchedulerExecution(schedulerName).EndDate ?? DateTime.MinValue;
        }

    }
}