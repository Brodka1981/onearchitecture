using Aruba.Interfaces.Common;
using System;
using System.Linq;
using Aruba.Interfaces.Notifications.Model.MessageCodes;

namespace Aruba.Interfaces.Notifications.Model
{
    public abstract class NotificationsModelInterfaceBase : ModelInterfaceBase
    {
        public NotificationsModelInterfaceBase(UserContext userContext)
            : base(userContext)
        {
        }


        protected void RemapInfrastructureSqlException(Action action)
        {
            RemapInfrastructureSqlException(() =>
            {
                action();
                return true;
            });
        }

        protected T RemapInfrastructureSqlException<T>(Func<T> func)
        {
            try
            {
                return func();
            }
            catch (System.Data.Entity.Core.EntityCommandExecutionException eex)
            {
                if (eex.InnerException is System.Data.SqlClient.SqlException)
                {
                    var sex = (System.Data.SqlClient.SqlException)eex.InnerException;
                    if (sex.Number == 50000 && !string.IsNullOrEmpty(sex.Message) && sex.Message.Contains('|'))
                    {
                        var args = sex.Message.Split('|');
                        if (MessageCodesRepository.Instance.ContainsCode(args[0]))
                        {
                            if (args.Length > 2)
                                throw new MessageBrokerSystem.Entities.WorkflowOperationException(MessageCodesRepository.Instance.Get(args[0]).AddPar(args.Skip(2).Select(s => (object)s).ToArray()));
                            throw new MessageBrokerSystem.Entities.WorkflowOperationException(MessageCodesRepository.Instance.Get(args[0]));
                        }
                        else
                            throw new MessageBrokerSystem.Entities.WorkflowOperationException(new MessageCode(args[0], args[1], MessageCode.enMessageType.Error));
                    }
                }
                throw;
            }
        }
    }
}
