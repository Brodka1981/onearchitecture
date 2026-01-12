using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.SSLRobot.DAL
{
    public static class Extension
    {

        public static DbParameter AddParameter(this DbCommand dbCommand, string parameterName, object value, ParameterDirection parameterDirection = ParameterDirection.Input)
        {
            var parameter = dbCommand.CreateParameter();
            parameter.Direction = parameterDirection;
            parameter.ParameterName = parameterName;
            if (value != null)
            {
                parameter.Value = value;
            }
            dbCommand.Parameters.Add(parameter);
            return parameter;
        }

        public static DbParameter AddParameter(this DbCommand dbCommand, string parameterName, ParameterDirection parameterDirection = ParameterDirection.Input)
        {
            return AddParameter(dbCommand, parameterName, null, parameterDirection);
        }
    }
}
