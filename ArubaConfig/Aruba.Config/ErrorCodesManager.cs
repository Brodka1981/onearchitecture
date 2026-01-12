using System;
using System.Collections.Generic;
using System.Data.Common;

namespace Aruba.Config
{
    public class ErrorCodesManager
    {
        const string FetchErrorCodesQuery = @"
            SELECT 
                ErrorCodeID, 
                ErrorCodeFamilyID, 
                ErrorCode, 
                Description 
            FROM 
                ErrorCodes
        ";

        readonly Dictionary<int, ErrorCode> errorCodes = new Dictionary<int, ErrorCode>();
        readonly DbDataFetchHelper dbDataFetchHelper;

        public ErrorCodesManager(string dbConnectionString, string dbProviderName = "System.Data.SqlClient")
        {
            if (String.IsNullOrEmpty(dbConnectionString))
            {
                throw new ArgumentNullException("dbConnectionString");
            }
            if (String.IsNullOrEmpty(dbProviderName))
            {
                throw new ArgumentNullException("dbProviderName");
            }
            this.dbDataFetchHelper = new DbDataFetchHelper(dbConnectionString, dbProviderName);
        }

        public IDictionary<int, ErrorCode> ErrorCodes
        {
            get { return this.errorCodes; }
        }

        public void Load()
        {
            if (this.errorCodes.Count > 0)
            {
                this.errorCodes.Clear();
            }
            try
            {
                this.dbDataFetchHelper.FetchDataWithIndex(FetchErrorCodesQuery, this.errorCodes, this.CreateErrorCode, errorCode => errorCode.ID);
            }
            catch (Exception e)
            {
                throw new InvalidOperationException("Unable to retrieve error codes from database. Check InnerException for more details.", e);
            }
        }

        ErrorCode CreateErrorCode(DbDataReader reader)
        {
            return new ErrorCode()
            {
                ID = (int)reader["ErrorCodeID"],
                ErrorCodeFamilyID = (int)reader["ErrorCodeFamilyID"],
                Code = (string)reader["ErrorCode"],
                Description = (string)reader["Description"]
            };
        }
    }
}