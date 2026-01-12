namespace Aruba.Business.DTO.ExternalServices.Response.Excentrica
{
    public class AddOtpDeviceResponse : BaseResponse
    {
        public int? DeviceId { get; }

        public AddOtpDeviceResponse(
           bool success,
         string errorCode,
         string errorMessage,
           int? deviceId
            ) : base(success, errorCode, errorMessage)
        {
            DeviceId = deviceId;
        }
    }
}
