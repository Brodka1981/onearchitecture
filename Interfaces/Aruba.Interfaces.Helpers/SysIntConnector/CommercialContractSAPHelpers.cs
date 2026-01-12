using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using Enums = Aruba.Business.ReadModel.Enums;
using Newtonsoft.Json;
using Aruba.Business.ReadModel;

namespace Aruba.Interfaces.Helpers
{
    public class CCSAPHelpers
    {
        public static ReadModel.CommercialContractSAPCallback_Response.DedicatedServerContract_Response DeserializeResultFromSap(string result)
        {

            ReadModel.CommercialContractSAPCallback_Response.DedicatedServerContract_Response callBackResponse = new ReadModel.CommercialContractSAPCallback_Response.DedicatedServerContract_Response();
            if (!String.IsNullOrWhiteSpace(result))
                callBackResponse = JsonConvert.DeserializeObject<ReadModel.CommercialContractSAPCallback_Response.DedicatedServerContract_Response>(result);

            return callBackResponse;
        }
        public class CustomPath
        {
            // Riepilogo:
            //     Carattere usato per separare le stringhe.
            private static string PathSeparator => "/";

            private static string PathJoin(string[] paths)
            {
                string result = string.Empty;
                paths.Where(x => !string.IsNullOrWhiteSpace(x)).ToList().ForEach(argPath =>
                {
                    result = PathJoin(result, argPath);
                });
                return result;
            }
            private static string PathJoin(string arg1, string arg2)
            {
                string path1 = string.IsNullOrWhiteSpace(arg1) ? string.Empty : arg1;
                string path2 = string.IsNullOrWhiteSpace(arg2) ? string.Empty : arg2;
                string separator = (string.IsNullOrWhiteSpace(path1) || string.IsNullOrWhiteSpace(path2)) ? string.Empty : PathSeparator;

                return String.Join(separator, path1.Trim(), path2.Trim());
            }
            public static string Join(string path1, string path2)
            {
                return PathJoin(path1, path2);
            }
            public static string Join(string path1, string path2, string path3)
            {
                return PathJoin(new string[] { path1, path2, path3 });
            }
            public static string Join(string path1, string path2, string path3, string path4)
            {
                return PathJoin(new string[] { path1, path2, path3, path4 });
            }


            public static string Join(params string[] paths)
            {

                return PathJoin(paths);

            }
        }
        public class CustomException : Exception
        {
            public CustomException(string message, int errorCode) : base(message)
            {
                base.HResult = (int)(errorCode);
                //base.HResult = (int)((uint)0x88880000 + errorCode);
            }
        }
    }
}
