using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class RenewRemainderFactory
    {
        private readonly DTO.Enums.ClassOfService _classOfService;
        private readonly DTO.RenewRemainderResult _context;
        private readonly Interfaces.Common.UserContext _userContext;
        private readonly bool _performPec;

        public RenewRemainderFactory(DTO.Enums.ClassOfService classOfService, Interfaces.Common.UserContext userContext, bool performPec)
        {
            _classOfService = classOfService;
            _userContext = userContext;
            _performPec = performPec;
        }

        public ISendRemainder GetSendRemainder(DTO.RenewRemainderResult context)
        {
            ISendRemainder remainder = null;
            string errMsg = String.Empty;

            switch (_classOfService)
            {
                case DTO.Enums.ClassOfService.DVCertificate:
                    errMsg = "ISendRemainder interface nont implemented for DVCertificate";
                    break;
                case DTO.Enums.ClassOfService.Office365:
                    errMsg = "ISendRemainder interface nont implemented for Office365";
                    break;
                case DTO.Enums.ClassOfService.Office365_Online_Essentials:
                    errMsg = "ISendRemainder interface nont implemented for Office365_Online_Essentials";
                    break;
                case DTO.Enums.ClassOfService.Office365_Business:
                    errMsg = "ISendRemainder interface nont implemented for Office365_Business";
                    break;
                case DTO.Enums.ClassOfService.Office365_Business_Premium:
                    errMsg = "ISendRemainder interface nont implemented for Office365_Business_Premium";
                    break;
                case DTO.Enums.ClassOfService.SubConservation:
                    remainder = new SubConservationRenewRemainder(context, _userContext, _performPec);
                    break;
                case DTO.Enums.ClassOfService.Spid:
                    errMsg = "ISendRemainder interface nont implemented for Spid";
                    break;
                default:
                    errMsg = String.Concat("ISendRemainder interface nont implemented for ", Enum.GetName(typeof(DTO.Enums.ClassOfService), _classOfService));
                    break;
            }

            if (remainder == null)
                throw new NotImplementedException(errMsg);

            return remainder;
        }      
    }
}
