using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Cloud.Abuse
{
    [TestClass]
    public class UnitTest_OPAbuseCloudMonthlyReports_CSV
    {
        [TestMethod]
        public void BuildOpenAbusesReport_null_data()
        {
            var op = new OPAbuseCloudMonthlyReports(new AbuseCloudMonthlyReport()
            {
                ExecutionDate = DateTime.Now.ToShortDateString()
            });

            StringBuilder sb = new StringBuilder();

            List<AbuseCloudModel> oa = new List<AbuseCloudModel>();

            oa.Add(new AbuseCloudModel()
            {
                IDStatoSegnalazione = 1,
                IDTipoSegnalazione = 1,
                UserID = 1213,
                Operatore = "",
                DettagliAnagrafica = null,
                OrderId = null,
                Ips = null,
                DataCancellazione = null,
                IDSegnalazione = 1315,
                DataInvioMailAbuso = null, 
                IDLogin = 123456,
                IDTipoAttacco = 1,
                SuperamentoLimitePeriodoRisposta = true,
                Username = "",
                CloudUserStatus = null, 
                DataRispostaAbuso = null, 
                IDStatoCloud = 1,
                AskmeTicketID = null, 
                Dettaglio = "",
                Login = "",
                Emergency = true, 
                DataCreazione = DateTime.Now,
                //DataRispostaDettagliAbuso = null,  
                Note = null,
                DataModifica =null,
                //DataInvioMailDettagliAbuso = null, 
                DataUltimaSegnalazione = null, 
                TotSegnalazioniLogin = 0
            });

            op.BuildOpenAbusesReport(
                sb, 
                oa,
                new List<AbuseTipoSegnalazione>(){ new AbuseTipoSegnalazione(){IDTipoSegnalazione = 1, Descrizione = "" }}, 
                new List<AbuseStatiSegnalazioniModel>(){ new AbuseStatiSegnalazioniModel() { IDStatoSegnalazione = 1, Descrizione = "" }});

            Assert.AreEqual(1,1);
        }

        [TestMethod]
        public void BuildOpenAbusesReport_test()
        {
            var op = new OPAbuseCloudMonthlyReports(new AbuseCloudMonthlyReport()
            {
                ExecutionDate = DateTime.Now.ToShortDateString()
            });

            op.Run();

            Assert.AreEqual(1, 1);
        }


        [TestMethod]
        public void montf_format()
        {
            Assert.AreEqual("aprile", new DateTime(2018,4, 1).ToString("MMMM", new CultureInfo("It-it")));
        }


    }
}
