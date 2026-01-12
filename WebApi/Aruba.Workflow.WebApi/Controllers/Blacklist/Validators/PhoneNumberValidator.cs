using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.Workflow.WebApi.Controllers.Blacklist.Validators
{
    public class PhoneNumberValidator
    {
        CUST_ReadModelInterface _CUST_readModel;

        public PhoneNumberValidator(ApiControllerBase controller)
        {
            _CUST_readModel = new CUST_ReadModelInterface(controller.UserContext);
        }

        public void Validate(string item)
        {
            string[] itemParts = item.Split(' ');
            var infos = _CUST_readModel.GetBlackListPhoneNumberInfo(item);
            var info = infos.FirstOrDefault();
            if (info == null)
            {
                //there's no matches available
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_PHONE_NUMBER_UNKNOWN_PREFIX);
            }
            if (itemParts.Count() != 2 || info.PhonePrefix != itemParts[0] || info.PhoneNumber != itemParts[1])
            {
                var isoCodes = infos.Select(x => x.IsoCode).ToArray();
                string isoCodesDesc = String.Join(", ", isoCodes);
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_PHONE_NUMBER_WRONG_PREFIX.AddPar(info.PhonePrefix, info.PhoneNumber, isoCodesDesc));
            }
        }
    }
}