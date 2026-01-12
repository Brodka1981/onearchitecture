using Aruba.Business.Infrastructure.Model.ReadModel.MessageBroker;
using Aruba.Infrastructure.DAL;
using Aruba.Interfaces.Common;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System;
using Aruba.Business.Infrastructure.Model.Common;

namespace Aruba.Interfaces.Infrastructure.Model
{
    public class WEBAPILOG_ModelInterface : WEBAPILOG_ReadModelInterface
    {
        ArubaWebApiLogFullDAL dalWebApiLog = new ArubaWebApiLogFullDAL();

        public WEBAPILOG_ModelInterface(UserContext userContext)
            : base(userContext)
        {
            base.SetDal(dalWebApiLog);
        }

    }
}
