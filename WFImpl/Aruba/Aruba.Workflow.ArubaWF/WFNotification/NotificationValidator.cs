using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aruba.ServiceReferences;

namespace Aruba.Workflow.ArubaWF.WFNotification
{
	public class CheckPostNotificationEventParameters_Result
	{
		public bool Success = true;
		public MessageCode MessageCode;
	}

	public class ValidateCloudAccount_Result
	{
		public bool Success;
		public bool IsValid;
		public string ExceptionMessage;
	}

	public class NotificationValidator
	{
		private static NotificationValidator _notificationValidator;
		#region Singleton
		public static NotificationValidator Instance
		{
			get
			{
				if (_notificationValidator == null) _notificationValidator = new NotificationValidator();
				return _notificationValidator;
			}
		}
		private NotificationValidator() { }
		#endregion

		/// <summary>
		/// Check if all mandatory parameteres of notification are included in the list of notificationEvent's parameters
		/// </summary>
		/// <param name="neParams">NotificationEvents parameters</param>
		/// <param name="nParams">Notification Parameters</param>
		public CheckPostNotificationEventParameters_Result CheckPostNotificationEventParameters(IEnumerable<PostNotificationEventParameter> neParams, IEnumerable<NotificationParameter> nParams)
		{
			CheckPostNotificationEventParameters_Result result = new CheckPostNotificationEventParameters_Result();

			var neNames = neParams.Select(x => x.Name).ToList();
			var nNames = nParams.Select(x => x.ParameterName).ToList();
			var nMandatoryNames = nParams.Where(x => x.IsMandatory.Equals(true)).Select(x => x.ParameterName).ToList();

			// check if some mandatory parameters are missing
			if (nMandatoryNames.Except(neNames).Any())
			{
				result.Success = false;
				result.MessageCode = MessageCodesNotification.ERR_MISSING_MANDATORY_PARAMETERS;

				result.MessageCode.MessageParameters = new List<string>();
				foreach (var par in nMandatoryNames.Except(neNames))
				{
					result.MessageCode.MessageParameters.Add(par);                    
				}

				return result;
			}

			// check if NotificaitonEvent parameters are more than Notification ones
            //if (neNames.Except(nNames).Any())
            //{
            //    result.Success = false;
            //    result.MessageCode = MessageCodesNotification.ERR_INCORRECT_NUMBER_OF_PARAMETERS;

            //    return result;
            //}

			return result;
		}

		public ValidateCloudAccount_Result ValidateCloudAccount(string login, int idAnagrafica)
		{
			var result = new ValidateCloudAccount_Result();

			var serviceManager = new ServiceManager();
			var cloudComputingService = serviceManager.GetCloudComputingService();

			var cloudServiceData = cloudComputingService.GetCloudServiceData(login, idAnagrafica);
			if (!cloudServiceData.Success)
			{
				result.ExceptionMessage = String.Format("{0}: {1}", cloudServiceData.ResultCode, cloudServiceData.ResultMessage);
			}
            else
            {
                result.Success = true;
                result.IsValid = cloudServiceData.Value.IDStato == 2 && cloudServiceData.Value.DataDisattivazione == null;
            }

			return result;
		}

        public bool ValidateNotificationCondition(string conditionCode, PostNotificationEvent notificationEvent)
        {
            var result = false;

            switch (conditionCode.ToUpperInvariantSmart())
            {
                case "CLOUDACCOUNT":
                    var cloudResult = ValidateCloudAccount(notificationEvent.Username, notificationEvent.UserID);
                    result = cloudResult.Success && cloudResult.IsValid;
                    break;
                default:
                    throw new InvalidOperationException(string.Format("Unknown notification validation condition specified: {0}", conditionCode));
            }

            return result;
        }
	}
}