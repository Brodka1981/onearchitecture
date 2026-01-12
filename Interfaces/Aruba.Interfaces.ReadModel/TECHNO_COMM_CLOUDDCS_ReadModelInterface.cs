using Aruba.Interfaces.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using Aruba.Workflow.WebApi.Entities;
using Aruba.MessageBrokerSystem.Entities;
using System.Web.Configuration;
using Newtonsoft.Json;
using System.Web;
using Aruba.Business.ReadModel;

namespace Aruba.Interfaces.ReadModel
{
    public partial class TECHNO_COMM_ReadModelInterface
    {
        public CustomerDeviceInfo GetCustomerDeviceInfo(int deviceID, DTO.Enums.DeviceType deviceType)
        {
            CustomerDeviceInfo result = new CustomerDeviceInfo();

            var cba = ServiceReferences.ServiceManager.Get_CBASEC_ServiceClient();

            var request = new ServiceReferences.CBASEC_ServiceReference.GetDeviceInfo_Request()
            {
                Company_ID = UserContext.CompanyID,
                Correlation_ID = new Guid(),
                User_IPAddress = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] ?? HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"],
                Device_ID = deviceID,
                Device = MapToCBADevice(deviceType)
            };

            var deviceInfo = cba.GetDeviceInfo(request);

            if (deviceInfo != null)
            {
                //Check of user: is his device?
                string currentLogin = UserContext.UserName;

                if (deviceInfo.Device.Logins.Any(x => x.User_CBA == currentLogin))
                {
                    result = new CustomerDeviceInfo()
                    {
                        DeviceID = deviceID,
                        DeviceType = (Business.ReadModel.Enums.DeviceType)deviceType,
                        TokenMasked = deviceInfo.Device.Description,
                        ExpireDate = deviceInfo.Device.ExpiryDate,
                        Status = TECHNO_SERV_ReadModelInterface.GetPaymentDeviceStatus(deviceInfo.Device.State)
                    };
                }
                else
                {
                    throw new Exception("Device not found");
                }
            }
            else
            {
                throw new Exception("Device not found");
            }

            return result;
        }

        private ServiceReferences.CBASEC_ServiceReference.Device MapToCBADevice(DTO.Enums.DeviceType deviceType)
        {
            ServiceReferences.CBASEC_ServiceReference.Device result;

            switch (deviceType)
            {
                case DTO.Enums.DeviceType.Sdd:
                    result = ServiceReferences.CBASEC_ServiceReference.Device.MANDATE;
                    break;

                case DTO.Enums.DeviceType.CreditCard:
                    result = ServiceReferences.CBASEC_ServiceReference.Device.CREDITCARD;
                    break;

                case DTO.Enums.DeviceType.Ingenico:
                    result = ServiceReferences.CBASEC_ServiceReference.Device.CREDITCARD;
                    break;

                case DTO.Enums.DeviceType.PayPal:
                    result = ServiceReferences.CBASEC_ServiceReference.Device.ACCOUNT;
                    break;

                default:
                    result = ServiceReferences.CBASEC_ServiceReference.Device.CREDITCARD;
                    break;
            }

            return result;
        }
    }
}
