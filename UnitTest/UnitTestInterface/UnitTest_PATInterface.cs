using Aruba;
using Aruba.Interfaces.PAT;
using Aruba.Interfaces.PAT.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace UnitTestInterface
{
    [TestClass]
    public class UnitTest_PATInterface : UnitTest_Interface_Base
    {
        private string url, username, password, requestTimeout;

        public UnitTest_PATInterface()
        {
            ServicePointManager.ServerCertificateValidationCallback = (sender2, cert, chain, errors) =>
            {
                return true;
            };
            var isEncrypted = Boolean.Parse(ConfigurationManager.AppSettings["PAT.Password.Iscrypted"] ?? "false");
            var decryptedPassword = ConfigurationManager.AppSettings["PAT.Password"];
            Debug.WriteLine(decryptedPassword.Encrypt());
            if (isEncrypted)
            {
                decryptedPassword = decryptedPassword.Decrypt();
            }
            url = ConfigurationManager.AppSettings["PAT.Url"];
            username = ConfigurationManager.AppSettings["PAT.Username"];
            password = decryptedPassword;
            requestTimeout = ConfigurationManager.AppSettings["PAT.RequestTimeout"];
        }


        [TestMethod]
        public void Test_Encrypt_Decrypt_Password()
        {
            var p = ConfigurationManager.AppSettings["PAT.Password"];
            var isEncrypted = Boolean.Parse(ConfigurationManager.AppSettings["PAT.Password.Iscrypted"] ?? "false");
            var decryptedPassword = p.Encrypt();
            if (isEncrypted)
            {
                decryptedPassword = decryptedPassword.Decrypt();
            }
            Assert.IsTrue(!string.IsNullOrEmpty(decryptedPassword));
        }

        [TestMethod]
        public void Test_Authenticate_OK()
        {
            PATClient pat = new PATClient(url, username, password, requestTimeout);
            var auth = pat.Authenticate();
            Assert.IsTrue(auth.Success);
        }

        [TestMethod]
        public void Test_Auth_UnAuth_OK()
        {
            PATClient pat = new PATClient(url, username, password, requestTimeout);
            var authState = pat.Authenticate().Success;
            var result = pat.UnAuthenticate();
            Assert.IsTrue(result && authState);
        }

        [TestMethod]
        public void Test_Auth_AddProActiveTicket_ABUSOVM_UnAuth_OK()
        {
            PATClient pat = new PATClient(url, username, password, requestTimeout);
            var authState = pat.Authenticate().Success;
            var ticketInfo = new ProactiveTicketInfo()
            {
                Company = "1",
                Country = "EN",
                Login = "787959@aruba.it",
                IDAnagrafica = "260015",
                Parameters = "@IP@:unittest-ip|@CAUSALEATTACCO@:unittest-causale|@ACCOUNTCLOUD@:unittest-account|@LOGIN@:unittest-login|@NOTE@:this is a unittest",
                Campagna = "ABUSOVM"//FOTOALBUMLIVELLO2
            };
            var ticket = pat.AddProactiveTicket(ticketInfo);
            var result = pat.UnAuthenticate();
            Assert.IsTrue(result && authState && ticket.Completed && !string.IsNullOrEmpty(ticket.WorkflowID));
        }

        [TestMethod]
        public void Test_Auth_AddProActiveTicket_CHECKORDINE_UnAuth_OK()
        {
            PATClient pat = new PATClient(url, username, password, requestTimeout);
            var authState = pat.Authenticate().Success;
            var ticketInfo = new ProactiveTicketInfo()
            {
                Company = "1",
                Country = "IT",
                Login = "787959@aruba.it",
                IDAnagrafica = "260015",
                Parameters = "@ORDINE@:unittest-ordine|@LOGIN@:unitetst-login",
                Campagna = "CHECKORDINE"//FOTOALBUMLIVELLO2
            };
            var ticket = pat.AddProactiveTicket(ticketInfo);
            var result = pat.UnAuthenticate();
            Assert.IsTrue(result && authState && ticket.Completed && !string.IsNullOrEmpty(ticket.WorkflowID));
        }

        [TestMethod]
        public async Task Async_Test_Auth_AddProActiveTicket_UnAuth_OK()
        {
            PATClient pat = new PATClient(url, username, password, requestTimeout);
            var authState = (await pat.AuthenticateAsync()).Success;
            var ticketInfo = new ProactiveTicketInfo()
            {
                Company = "1",
                Country = "IT",
                Login = "787959@aruba.it",
                IDAnagrafica = "260015",
                Parameters = "@NOMEDOMINIO@:daws.it|@DATASCADENZASERVIZIO@:17/10/2019|@DATADISMISSIONE@:29/11/2021",
                Campagna = "FOTOALBUMLIVELLO2"
            };
            var ticket = await pat.AddProactiveTicketAsync(ticketInfo);
            var result = await pat.UnAuthenticateAsync();
            Assert.IsTrue(result && authState && ticket.Completed && !string.IsNullOrEmpty(ticket.WorkflowID));
        }
    }
}