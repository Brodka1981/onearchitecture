using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.PAT;
using Aruba.Interfaces.PAT.Enums;
using Aruba.Interfaces.PAT.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Model
{
    public class PAT_ModelInterface : ModelInterfaceBase
    {
        private PATClient _client;
        public PAT_ModelInterface(UserContext context)
        : base(context)
        {
            var uri = ConfigurationManager.AppSettings["PAT.Url"];
            var isEncrypted = Boolean.Parse(ConfigurationManager.AppSettings["PAT.Password.Iscrypted"] ?? "false");
            var password = ConfigurationManager.AppSettings["PAT.Password"];
            if (isEncrypted)
            {
                password = password.Decrypt();
            }
            _client = new PATClient(uri,
                      ConfigurationManager.AppSettings["PAT.Username"],
                      password,
                      ConfigurationManager.AppSettings["PAT.RequestTimeout"],
                      bool.Parse(ConfigurationManager.AppSettings["PAT.EnableCaching"] ?? "false"),
                      int.Parse(ConfigurationManager.AppSettings["PAT.CachingExpirationTime"] ?? "0"));
             _client.Authenticate();

        }

        public Ticket CreatePATAbusoVM(string languge, string login, string iDAnagrafica, params string[] parameters)
        {
            string paramStr = string.Format("@IP@:{0}|@CAUSALEATTACCO@:{1}|@ACCOUNTCLOUD@:{2}|@LOGIN@:{3}|@NOTE@:{4}",
                        parameters[0],
                        parameters[1],
                        parameters[2],
                        parameters[3],
                        parameters[4]);

            var ticketInfo = new ProactiveTicketInfo()
            {
                Company = ConfigurationManager.AppSettings["PAT.Company"],
                Country = languge.ToLower() == "it" ? "IT" : "EN",
                Login = login,
                IDAnagrafica = iDAnagrafica,
                Parameters = paramStr,
                Campagna = Campagna.ABUSOVM.ToString()
            };
            return _client.AddProactiveTicket(ticketInfo);
        }

        public Ticket CreatePATCheckOrdine(string languge, string login, string iDAnagrafica, params string[] parameters)
        {
            string paramStr = string.Format("@ORDINE@:{0}|@LOGIN@:{1}", parameters[0], parameters[1]);
            var ticketInfo = new ProactiveTicketInfo()
            {
                Company = ConfigurationManager.AppSettings["PAT.Company"],
                Country = languge.ToLower() == "it" ? "IT" : "EN",
                Login = login,
                IDAnagrafica = iDAnagrafica,
                Parameters = paramStr,
                Campagna = Campagna.CHECKORDINE.ToString()
            };
            return _client.AddProactiveTicket(ticketInfo);
        }

        ~PAT_ModelInterface()
        {
            _client.UnAuthenticate();
        }
    }
}
