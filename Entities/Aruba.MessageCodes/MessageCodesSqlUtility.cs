using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace Aruba
{
    public static class MessageCodesSqlUtility
    {
        private static readonly string[] messageCodePrefixes = new[] { "VLD_", "ERR_" };

        public static bool ContainsMessageCode(this SqlException sqlException)
        {
            return sqlException != null && sqlException.Number == 50000 && !string.IsNullOrEmpty(sqlException.Message) && sqlException.Message.Contains('|')
                && messageCodePrefixes.Any(prefix => sqlException.Message.Trim().StartsWith(prefix, StringComparison.InvariantCultureIgnoreCase));
        }

        public static MessageCode GetMessageCode(this SqlException sqlException, IReadOnlyDictionary<string, MessageCode> repository)
        {
            // no additional checks here because this method is meant to be used in pair with ContainsMessageCode which does the necessary checks

            string[] args = sqlException.Message.Split('|');
            string code = args[0].Trim();
            string message = args[1].Trim();
            string[] parameters = args.Skip(2).ToArray();

            MessageCode messageCode = repository != null && repository.ContainsKey(code)
                ? repository[code]
                : new MessageCode(code, message, MessageCode.enMessageType.Error);

            if (parameters.Any())
            {
                try
                {
                    messageCode = messageCode.AddPar(parameters);
                }
                catch
                {
                    // avoid error when some parameters are missing
                }
            }

            return messageCode;
        }
    }
}