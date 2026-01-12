using Aruba;
using Aruba.Business.Infrastructure.Model.DTO.Operator;
using Aruba.Workflow.Operator.Infrastructure.WFOperator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using UnitTestWorkflow;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WF_SectionHelper : UnitTest_Workflow_Base
    {
        
        [TestMethod]
        public void Test_BuildSection()
        {
            try
            {
                string template = @"
	Gentile Cliente,<br/>
grazie per aver scelto i servizi SPID di Aruba.<br/>
Di seguito riportiamo le informazioni relative al tuo ordine.<br/>
<br/>
<b>RIEPILOGO ORDINE</b><br/>
Nr° Ordine: @ORDERID@<br/>
Data Ordine: @ORDERDATE@<br/>
Totale: @TOTALWITHVAT@ Euro iva inclusa<br/>
<br/>
<b>PAGAMENTO</b><br/>
{PAYMENTSECTION=PayPal}
Paypal
{/PAYMENTSECTION}
{PAYMENTSECTION=WireTransfer}
WireTransfer
{/PAYMENTSECTION}
{PAYMENTSECTION=CreditCard}
CreditCard
{/PAYMENTSECTION}
{PAYMENTSECTION=PrecompiledPaymentSlip}
CreditCard
{/PAYMENTSECTION}
<br/>
<b>CHE COSA DEVO FARE ADESSO?</b><br/>
Se non hai già pagato online, esegui il pagamento ed attendi l’email di Aruba in cui potrai trovare il link e tutte le informazioni necessarie per accedere al Pannello Self Care ed iniziare a configurare la tua identità digitale.
<br/><br/>
<b>AREA CLIENTI</b><br/>
Accedendo alla tua Area Clienti personale con Login @aruba e relativa password potrai visualizzare lo stato dei tuoi ordini e servizi.<br/>
<br/>
<b>RIEPILOGO SERVIZI RICHIESTI</b><br/>
<br/>
<b>CREDENZIALE SPID</b><br/>
ID ordine: @IDENTITY_ORDERID@<br/>
Tipo credenziale: @IDENTITY_TYPE@<br/>
Durata: @IDENTITY_DURATION@ anno/i<br/>
Prezzo: @IDENTITY_PRICE_WITHOUTVAT@ euro iva esclusa<br/>
<br/>
RICONOSCIMENTO DE VISU<br/>
Tipo riconoscimento: @DE_VISU_TYPE@<br/>
<br/>
Maggiori informazioni sulle modalità per effettuare il riconoscimento verranno fornite in fase di registrazione dell’identità SPID. Ti ricordiamo che potrai eventualmente modificare la modalità di riconoscimento scelta prima di eseguirla.
<br/><br/>
Cordiali Saluti<br/>
____________________________<br/>
Customer Care Aruba S.p.A.<br/>
www.pec.it<br/>
assistenza.aruba.it<br/>
____________________________<br/>
<br/>";

                string sectionName = "PAYMENTSECTION";
                List<string> values = new List<string>() { "" };

                var stringSectionHelper = new StringSectionHelper("{{{0}={1}}}", "{{/{0}}}");
                var result = stringSectionHelper.BuildSection(template, sectionName, values);
                Assert.IsTrue(true);
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.ToString());
            }
            
        }

        
    }
}
