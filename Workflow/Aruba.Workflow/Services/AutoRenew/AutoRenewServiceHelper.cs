using Aruba.ServiceReferences;
using Aruba.ServiceReferences.AddebitiService;
using System;

namespace Aruba.Workflow.Services.AutoRenew
{
    public class AutoRenewServiceHelper : IDisposable
    {
        private readonly AddebitiSoapClient _addebitiService;
        
        public AutoRenewServiceHelper()
        {
            var serviceManager = new ServiceManager();
            _addebitiService = serviceManager.GetAddebitiService();
        }
        
        public void SetInfoLog(string action, string clientIp, int companyId, int deviceId, int deviceType, string logText, string userInsert)
        {
            var response = _addebitiService.SetInfoLog(new LogInfoRequest()
            {
                Action = action,
                ClientIpAddress = clientIp,
                CompanyId = companyId,
                DeviceId = deviceId,
                DeviceType = deviceType,
                LogTest = logText,
                UserId = userInsert
            });

            response.CheckSuccess();
        }

        public void SetLog(int id, LogType logType, string action, string clientIp, int companyId, int deviceId, int deviceType, string logText, string userInsert, string autoRenewOrderId, string errorCode)
        {
            var response = _addebitiService.SetLog(new LogRequest()
            {
                Action = action,
                ClientIpAddress = clientIp,
                CompanyId = companyId,
                DeviceId = deviceId,
                DeviceType = deviceType,
                LogText = logText,
                UserLogin = userInsert,
                AutoRenewOrderId = autoRenewOrderId,
                ErrorCode = errorCode,
                IdServizioAddebitiAutomatico = id,
                LogType = logType                
            });

            response.CheckSuccess();
        }

        public void NotifyToArubaFailedCreateRenewOrder(int serviceType, int serviceId, string renewMessage)
        {
            var response = _addebitiService.NotifyToArubaFailedCreateRenewOrder(serviceType, serviceId, renewMessage);
            response.CheckSuccess();
        }

        public void NotifyCreatedRenewOrder(int companyId, int serviceType, int deviceType, int deviceId, string orderId, decimal amount)
        {
            var response = _addebitiService.NotifyCreatedRenewOrder(companyId, serviceType, deviceType, deviceId, orderId, amount);
            response.CheckSuccess();
        }

        public WebServiceResultOfBoolean SetServiceCardCba(int companyId, int productType, int serviceType, int serviceId, int quantity, int deviceId, int deviceType, bool skipNotifyEmail, string ipAddress, string userOperator, string userLogin)
        {
            var response = _addebitiService.SetServiceCardCba(new ServizioAddebitoAutomatico
            {
                Company = companyId,
                ProductType = productType,
                ServiceType = serviceType,
                ServiceID = serviceId,
                Quantity = quantity,
                DeviceID = deviceId,
                DeviceType = deviceType,
                SkipNotifyMail = skipNotifyEmail,
                ClientIpAddress = ipAddress,
                UserOperator = userOperator,
                UserLogin = userLogin
            });

            return response;
        }

        public WebServiceResultOfBoolean SetOrUpdateServiceCardCba(int companyId, int productType, int serviceType, int serviceId, int quantity, int deviceId, int deviceType, bool skipNotifyEmail, string ipAddress, string userOperator, string userLogin, bool enabled, bool newDeviceAdded = false, int userType = 0)
        {
            var response = _addebitiService.SetOrUpdateServiceCardCba(new SetOrUpdateServizioAddebitoAutomatico
            {
                Company = companyId,
                ProductType = productType,
                ServiceType = serviceType,
                ServiceID = serviceId,
                Quantity = quantity,
                DeviceID = deviceId,
                DeviceType = deviceType,
                SkipNotifyMail = skipNotifyEmail,
                ClientIpAddress = ipAddress,
                UserOperator = userOperator,
                UserName = userLogin,
                Enabled = enabled,
                NewDeviceAdded = newDeviceAdded,
                UserType = userType
            });

            return response;
        }

        public WebServiceResultOfBoolean DeleteServiceCardCba(string userLogin, int company, int userType, int serviceType, int serviceId, string ipAddress, string operatorUser, string source = null, bool skipNotifyEmail = false)
        {
            var response = _addebitiService.DeleteServiceCardCba(new DeleteServiceCardRequest()
            {
                Company = company,
                UserLogin = userLogin,
                User = userLogin,
                UserType = userType,
                ServiceType = serviceType,
                ServiceId = serviceId,
                ClientIpAddress = ipAddress,
                UserIp = ipAddress,
                DeleteServiceCardRequestType = DeleteServiceCardRequestType.delByServiceTypeAndServiceId,
                OperatorUser = operatorUser,
                Source = source,
                SkipNotifyMail = skipNotifyEmail
            });

            return response;
        }

        public WebServiceResultOfBoolean ChangeServiceCardCba(string userLogin, int company, int userType, int sourceDeviceType, int sourceDeviceId, int destinationDeviceType, int destinationDeviceId, string userIP, bool newDeviceAdded = false)
        {
            return _addebitiService.ChangeServiceCardCba(userLogin, company, userType, sourceDeviceType, sourceDeviceId, destinationDeviceType, destinationDeviceId, userIP, newDeviceAdded);            
        }

        public void NotifyServiceAutoRenewDate(int company, int serviceType, int serviceId, int deviceType, int deviceId, DateTime renewDate, EmailType emailType, string notes)
        {
            var response = _addebitiService.NotifyServiceAutoRenewDate(company, serviceType, serviceId, deviceType, deviceId, renewDate, emailType, notes);
            response.CheckSuccess();
        }        

        public void Dispose()
        {
            if (_addebitiService != null)
            {
                _addebitiService.Close();
            }
        }
    }
}
