using Aruba.Business.Infrastructure.Model.ReadModel.MessageBroker;
using Aruba.Infrastructure.DAL;
using Aruba.Interfaces.Common;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System;
using Aruba.Business.Infrastructure.Model.Common;

namespace Aruba.Interfaces.Infrastructure.Model
{
    public class MSGBROKER_ModelInterface : MSGBROKER_ReadModelInterface
    {
        ArubaMessageBrokerFullDAL dalMessageBroker = new ArubaMessageBrokerFullDAL();

        public MSGBROKER_ModelInterface(UserContext userContext)
            : base(userContext)
        {
            base.SetDal(dalMessageBroker);
        }

        public void PutConfigQueue(string name, int? consumerInstances)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalMessageBroker.Context.USP_Infrastructure_PutConfigQueue(name, consumerInstances);
            });
        }

        public void PutScheduler(int schedulerID, bool? enabled, DateTime? nextDate, DateTime? initialDate, int? nextQuantity, SchedulerUmTypes? um, int? consoleID, DateTime? expiryDate)
        {
            RemapInfrastructureSqlException(() =>
            {
                dalMessageBroker.Context.USP_Infrastructure_PutScheduler(schedulerID, enabled, nextDate, initialDate, nextQuantity, um.HasValue ? um.Value.ToString() : null, consoleID, expiryDate);
            });
        }

        public void PutReloadConfigCacheUpdate()
        {
            RemapInfrastructureSqlException(() =>
            {
                dalMessageBroker.Context.USP_Infrastructure_PutReloadConfigCacheUpdate();
            });
        }
    }
}
