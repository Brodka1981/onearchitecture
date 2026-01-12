using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Common
{
    public class UserContext
    {
        public int? UserID { get; set; }
        public string UserName { get; set; }
        public int? UserStatus { get; set; }
        public string Provider { get; set; }
        public string ProviderLogin { get; set; }

        public int? SubjectID { get; set; }
        public string SubjectCode { get; set; }
        public int? SubjectTypeID { get; set; }
        public SubjectType SubjectType {
            get
            {
                return (SubjectType)SubjectTypeID.GetValueOrDefault(0);
            }
            set
            {
                SubjectTypeID = (int)value;
            }

        }
        public int? SubjectStatusID { get; set; }

        public int CompanyID { get; set; }
        public string CompanyCode { get; set; }
        public int CompanyTypeID { get; set; }
        public SubjectType CompanyType
        {
            get
            {
                return (SubjectType)CompanyTypeID;
            }
            set
            {
                CompanyTypeID = (int)value;
            }
        }
        public int CompanyStatusID { get; set; }
        public int? CompanyCompatibilityLevelId { get; set; }
        public enCompatibilityLevel CompanyCompatibilityLevel
        {
            get
            {
                return (enCompatibilityLevel)CompanyCompatibilityLevelId.GetValueOrDefault(0);
            }
            set
            {
                CompanyCompatibilityLevelId = (int)value;
            }
        }
        public int? CompanyCerberoCompanyId { get; set; }

        public int? ParentCompanyBrandID { get; set; }
        public string ParentCompanyBrandCode { get; set; }

        public int? IDAnagraficaTechnorail { get; set; }
        public int? IDLoginTechnorail { get; set; }

        public bool UseCache { get; set; }

        public CheckOwnerDataResponse CheckOwnerDataCompany(string requestCompanyCode)
        {
            var checkOwnerDataResponse = new CheckOwnerDataResponse();

            if (SubjectType == SubjectType.Customer)
            {
                if (!requestCompanyCode.Equals(CompanyCode, StringComparison.InvariantCultureIgnoreCase))
                {
                    checkOwnerDataResponse.Success = false;
                    checkOwnerDataResponse.MessageCode = MessageCodeOwnerData.ERR_OWNER_DATA_AUTH_ERROR;
                    checkOwnerDataResponse.ExceptionMessage = string.Format("Subject {0} cannot access to company {1}", SubjectCode, requestCompanyCode);
                    return checkOwnerDataResponse;
                }
            }
            else if (SubjectType == Common.SubjectType.Company || SubjectType == Common.SubjectType.Platform)
            {
                if (!requestCompanyCode.Equals(CompanyCode, StringComparison.InvariantCultureIgnoreCase))
                {
                    checkOwnerDataResponse.Success = false;
                    checkOwnerDataResponse.MessageCode = MessageCodeOwnerData.ERR_OWNER_DATA_AUTH_ERROR;
                    checkOwnerDataResponse.ExceptionMessage = string.Format("Subject {0} cannot access to company {1}", SubjectCode, requestCompanyCode);
                    return checkOwnerDataResponse;
                }
                // TODO: Extend to subtree check
            }
            else
            {
                checkOwnerDataResponse.Success = false;
                checkOwnerDataResponse.MessageCode = MessageCodeOwnerData.ERR_OWNER_DATA_AUTH_ERROR;
                checkOwnerDataResponse.ExceptionMessage = string.Format("Subject {0} is of type not expected: {1}", SubjectCode, SubjectType.ToString());
                return checkOwnerDataResponse;
            }

            checkOwnerDataResponse.Success = true;
            return checkOwnerDataResponse;
        }

        public CheckOwnerDataResponse CheckOwnerDataSubject(string requestSubjectCode)
        {
            var checkOwnerDataResponse = new CheckOwnerDataResponse();

            if (SubjectType == SubjectType.Customer)
            {
                if (!requestSubjectCode.Equals(SubjectCode, StringComparison.InvariantCultureIgnoreCase))
                {
                    checkOwnerDataResponse.Success = false;
                    checkOwnerDataResponse.MessageCode = MessageCodeOwnerData.ERR_OWNER_DATA_AUTH_ERROR;
                    checkOwnerDataResponse.ExceptionMessage = string.Format("Subject {0} cannot access to subject {1}", SubjectCode, requestSubjectCode);
                    return checkOwnerDataResponse;
                }
            }
            else if (SubjectType == Common.SubjectType.Company || SubjectType == Common.SubjectType.Platform)
            {
                // TODO: Extend to subtree check
            }
            else
            {
                checkOwnerDataResponse.Success = false;
                checkOwnerDataResponse.MessageCode = MessageCodeOwnerData.ERR_OWNER_DATA_AUTH_ERROR;
                checkOwnerDataResponse.ExceptionMessage = string.Format("Subject {0} is of type not expected: {1}", SubjectCode, SubjectType.ToString());
                return checkOwnerDataResponse;
            }

            checkOwnerDataResponse.Success = true;
            return checkOwnerDataResponse;
        }
        
        public CheckOwnerDataResponse CheckOwnerDataCompanySubject(string requestCompanyCode, string requestSubjectCode)
        {
            CheckOwnerDataResponse checkOwnerDataResponse = new CheckOwnerDataResponse();

            checkOwnerDataResponse = CheckOwnerDataCompany(requestCompanyCode);
            if (!checkOwnerDataResponse.Success)
                return checkOwnerDataResponse;

            checkOwnerDataResponse = CheckOwnerDataSubject(requestSubjectCode);
            if (!checkOwnerDataResponse.Success)
                return checkOwnerDataResponse;

            checkOwnerDataResponse = new CheckOwnerDataResponse();
            checkOwnerDataResponse.Success = true;
            return checkOwnerDataResponse;

        }

        public CheckOwnerDataResponse CheckOwnerDataCompanyUser(string requestCompanyCode, string requestUserName)
        {
            var checkOwnerDataResponse = new CheckOwnerDataResponse();

            checkOwnerDataResponse = CheckOwnerDataCompany(requestCompanyCode);
            if (!checkOwnerDataResponse.Success)
                return checkOwnerDataResponse;

            if (SubjectType == SubjectType.Customer)
            {
                if (!requestUserName.Equals(UserName, StringComparison.InvariantCultureIgnoreCase))
                {
                    checkOwnerDataResponse.Success = false;
                    checkOwnerDataResponse.MessageCode = MessageCodeOwnerData.ERR_OWNER_DATA_AUTH_ERROR;
                    checkOwnerDataResponse.ExceptionMessage = string.Format("Subject {0} cannot access to user {1}", SubjectCode, requestUserName);
                    return checkOwnerDataResponse;
                }
                // TODO: Extend to users list of subject
            }
            else if (SubjectType == Common.SubjectType.Company || SubjectType == Common.SubjectType.Platform)
            {
                // TODO: Extend to subtree check and users list of subject
            }
            else
            {
                checkOwnerDataResponse.Success = false;
                checkOwnerDataResponse.MessageCode = MessageCodeOwnerData.ERR_OWNER_DATA_AUTH_ERROR;
                checkOwnerDataResponse.ExceptionMessage = string.Format("Subject {0} is of type not expected: {1}", SubjectCode, SubjectType.ToString());
                return checkOwnerDataResponse;
            }

            checkOwnerDataResponse.Success = true;
            return checkOwnerDataResponse;
        }

        public string UserContextUniqId 
        {
            get { return $"{UserID}-{UserName}-{UserStatus}-{CompanyID}-{CompanyCode}-{IDLoginTechnorail}-{SubjectCode}"; }
        } 
    }
}
