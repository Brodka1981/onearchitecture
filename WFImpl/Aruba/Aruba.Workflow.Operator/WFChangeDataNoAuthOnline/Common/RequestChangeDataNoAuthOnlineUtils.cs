using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.WFChangeDataNoAuthOnline.Common;
using System;
using System.Configuration;
using System.Reflection;

namespace Aruba.Workflow.Operator.RequestChangeDataNoAuth.Common
{
    public class RequestChangeDataNoAuthOnlineUtils
    {
        RequestChangeDataNoAuthOnline _request = null;
        public void CreateDossierReq_Validate(RequestChangeDataNoAuthOnline request)
        {
            if (_request == null)
                _request = request;
            MatchValue("ChangeDataNoAuthOnlineDossierType", _request.DossierType, "DossierType");
            MatchValue("ChangeDataNoAuthOnlineSalesChannel", _request.SalesChannel, "SalesChannel");
            MatchValue("ChangeDataNoAuthOnlineSubjectTypes", _request.Subject.SubjectType, "Subject.SubjectType");

            switch (_request.Subject.SubjectType.ToUpper())
            {
                case ChangeDataNoAuthOnlineSubjectTypes.PersonaFisica:
                case ChangeDataNoAuthOnlineSubjectTypes.LiberoProfessionista:
                case ChangeDataNoAuthOnlineSubjectTypes.DittaIndividuale:
                    _request.Subject.FirstName.Validate("Subject.FirstName", _request, isNullMsg: true);
                    _request.Subject.LastName.Validate("Subject.LastName", _request, isNullMsg: true);
                    break;
                case ChangeDataNoAuthOnlineSubjectTypes.Azienda:
                case ChangeDataNoAuthOnlineSubjectTypes.PubblicaAmministrazione:
                case ChangeDataNoAuthOnlineSubjectTypes.NoProfit:
                    _request.Subject.BusinessName.Validate("Subject.BusinessName", _request, isNullMsg: true);
                    break;
            }
            switch (_request.Subject.SubjectType.ToUpper())
            {
                case ChangeDataNoAuthOnlineSubjectTypes.LiberoProfessionista:
                case ChangeDataNoAuthOnlineSubjectTypes.DittaIndividuale:
                case ChangeDataNoAuthOnlineSubjectTypes.Azienda:
              //  case ChangeDataNoAuthOnlineSubjectTypes.PubblicaAmministrazione:
              //  case ChangeDataNoAuthOnlineSubjectTypes.NoProfit:
                    _request.Subject.VatCode.Validate("Subject.VatCode", _request, isNullMsg: true);
                    break;
            }
            _request.Subject.FiscalCode.Validate("Subject.FiscalCode", _request, isNullMsg: true);
            //_request.PecHolderIdentified.Validate("PecHolderIdentified", _request, isNullMsg: true);

            _request.Email.Validate("Email", _request, isNullMsg: true);
            //  _request.MobilePhone.Validate("MobilePhone", _request, isNullMsg: true);
        }

        public void UpdateDossierReq_Validate(RequestChangeDataNoAuthOnlineUpdate _requestUpdate)
        {
            if (string.IsNullOrEmpty(_requestUpdate.DossierGuid.ToString()))
                throw new ArgumentException("DossierGuid cannot be null", nameof(_requestUpdate.DossierGuid));
            if (!Utils.ValidationHelper.IsValidGuid(null, _requestUpdate.DossierGuid))
                throw new ArgumentException("invalid guid.", nameof(_requestUpdate.DossierGuid));

            if (!string.IsNullOrEmpty(_requestUpdate.NewEmail) && !Utils.ValidationHelper.IsValidEmailAddress(_requestUpdate.NewEmail))
                throw new ArgumentException("Invalid email format", nameof(_requestUpdate.NewEmail));

            if (!string.IsNullOrEmpty(_requestUpdate.NewEmailValidationUtcDate.ToString()) && !Utils.ValidationHelper.IsValid_UTC_DateTime(_requestUpdate.NewEmailValidationUtcDate.ToString()))
                throw new ArgumentException("Invalid date format for NewEmailValidationUtcDate", nameof(_requestUpdate.NewEmailValidationUtcDate));

            if (!string.IsNullOrEmpty(_requestUpdate.NewMobilePhoneValidationUtcDate.ToString()) && !Utils.ValidationHelper.IsValid_UTC_DateTime(_requestUpdate.NewMobilePhoneValidationUtcDate.ToString()))
                throw new ArgumentException("Invalid date format for NewMobilePhoneValidationUtcDate", nameof(_requestUpdate.NewMobilePhoneValidationUtcDate));

        }

        public string FillUpPdfFile_andSave(RequestChangeDataNoAuthOnline dossier, string dossierId)
        {
            try
            {
                PdfFileUtility pdfUtility = new PdfFileUtility(dossier,
                                                               dossierId,
                                                               GetAppSetting("ChangeDataNoAuthOnline.inputPdfPath"),
                                                               GetAppSetting("ChangeDataNoAuthOnline.outputPdfPath"),
                                                               GetAppSetting("iTextKeyLicescePath"));
                return pdfUtility.FillPdf_and_Save();
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuthOnline.ERR_FILLUP_PDF_FILE_ANDSAVE, e);
            }

        }

        private void MatchValue(string appSettingKey, string value, string propertyName)
        {
            PropertyInfo property = propertyName.Contains("Subject")
                ? _request.Subject.GetType().GetProperty(propertyName.Replace("Subject.", ""))
                : _request.GetType().GetProperty(propertyName);

            var array = GetAppSetting(appSettingKey).Split(',');
            var valueFound = Array.Find(array, element => element.ToLower() == value.ToLower());
            if (string.IsNullOrEmpty(valueFound))
                throw new ArgumentException($"Invalid value for {property}.", nameof(property));
        }
        private string GetAppSetting(string settingName)
        {
            return ConfigurationManager.AppSettings[settingName];
        }
    }

    static class UtilExtensions
    {
        public static void Validate(this string value, string propertyName, RequestChangeDataNoAuthOnline request, bool isNullMsg = false)
        {
            PropertyInfo property = propertyName.Contains("Subject") ? GetPropertyNameSubject(request.Subject, propertyName) : GetPropertyName(request, propertyName);
            string errMsg = isNullMsg ? $"{property} cannot be null or empty." : $"Invalid value for {property}.";
            if (string.IsNullOrEmpty(value) && isNullMsg)
                throw new ArgumentException(errMsg, nameof(property));
        }
        public static void Validate(this bool value, string propertyName, RequestChangeDataNoAuthOnline request, bool isNullMsg = false)
        {
            PropertyInfo property = GetPropertyName(request, propertyName);
            string errMsg = isNullMsg ? $"{property} cannot be null or empty." : $"Invalid value for {property}.";
            if (value)
                throw new ArgumentException(errMsg, nameof(property));
        }
        public static void Validate(this bool? value, string propertyName, RequestChangeDataNoAuthOnline request, bool isNullMsg = false)
        {
            PropertyInfo property = GetPropertyName(request, propertyName);
            string errMsg = isNullMsg ? $"{propertyName} cannot be null or empty." : $"Invalid value for {property}.";
            if (value == false)
                throw new ArgumentException(errMsg, nameof(property));
        }
        private static PropertyInfo GetPropertyName(RequestChangeDataNoAuthOnline request, string propertyName) => request.GetType().GetProperty(propertyName);
        private static PropertyInfo GetPropertyNameSubject(RequestChangeDataNoAuthOnlineSubject subject, string propertyName) => subject.GetType().GetProperty(propertyName.Replace("Subject.", ""));
    }






}

