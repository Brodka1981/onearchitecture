using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.MessageBrokerSystem.Client;
using Aruba.Interfaces.Esecurity;
using Aruba.Workflow.ESecurity;
using Aruba.Workflow.ESecurity.Spid;
using Aruba.Workflow.ESecurity.SubConservation;
using Aruba.Workflow.ESecurity.WFOrder;
using System.Configuration;
using System.Threading.Tasks;

namespace UnitTestWorkflow
{
    [TestClass]
    [System.Runtime.InteropServices.Guid("6093897E-23EC-4ACF-9A27-8D204FEA9E5E")]
    public class UnitTest_WFESecurity : UnitTest_Workflow_Base
    {
        private readonly BusinessLayer bl = new BusinessLayer();

        [TestMethod]
        public void Test_WFUpdateSpidServiceData()
        {
            var req = new UpdateSpidDataRequest()
            {
                IdentityId = "non-existing-AIDP",
                IdentityTypeEnum = "PERSONA_FISICA",
                ExternalId = "5394554",
                StatusEnum = "ATTIVA",
                ExpirationDateUtc = DateTime.Parse("2022-04-23T18:22:15.721Z"),
                Credentials = null                
            };

            var messageBReq = GetMessageBrokerRequest(req);
            var workflow = new WFUpdateSpidServiceData(messageBReq);
            //Run workflow
            workflow.Run();

            //Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not successfull: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFTestSaveOrderSpid()
        {


            //string t1 = "{\"AnagraphicData\":{\"Anagrafica\":{\"Abi\":null,\"Cab\":null,\"Cap\":\"11111\",\"Cell\":\" + 393434234234234\",\"CodCliente\":null,\"CodClienteDominiAruba\":null,\"CodFisPi\":null,\"CodiceAnagrafico\":0,\"CodiceFiscale\":\"00469170013\",\"CodicePasspartout\":null,\"CognomeRs\":\"gelateria del corso\",\"Comune\":\"Agrigento\",\"ContoCorrente\":null,\"Email\":\"d.brunello @fastcode.it\",\"Fax\":null,\"FlagAzPr\":true,\"FlagRivenditore\":null,\"IDAnagrafica\":" + idanag1 + ",\"Importato\":0,\"Indirizzo\":\"aaaa\",\"Nome\":null,\"NomeBanca\":null,\"Note\":null,\"NumeroDocumento\":null,\"PartitaIva\":\"00469170013\",\"Password\":null,\"PasswordDominiAruba\":null,\"Provincia\":\"AG\",\"Realm\":null,\"Stato\":\"IT\",\"Telefono\":\" + 393434234234234\",\"TipoDocumento\":null,\"UserName\":null,\"UserPass\":null,\"IDTipoUtenteAnagrafica\":3},\"DatiAggiuntivi\":{\"IDAnagraficaDatiAggiuntivi\":" + idanag2 + ",\"IDAnagrafica\":8366805,\"DataNascita\":\"1753 - 01 - 01T00: 00:00\",\"ComuneNascita\":\"\",\"ProvinciaNascita\":\"\",\"IDAnagraficaDocumenti\":0,\"NumeroDocumento\":\"\",\"EnteRilascioDocumento\":\"\",\"DataRilascioDocumento\":\"1800 - 01 - 01T00: 00:00\",\"Email\":\"\",\"EmailCertificata\":\"\",\"StatoNascita\":\"\",\"Skype\":\"\",\"Facebook\":\"\",\"Twitter\":\"\",\"Sesso\":null,\"Cognome\":\"\",\"CommLanguage\":\"it\",\"FlagEsenteIva\":null,\"FlagPivaNonDisponibile\":null}},\"SubConservationOrder\":null,\"SpidOrder\":{\"SpidIdentityId\":null,\"IdentityRecognitionSelectedCode\":\"SPID_IDENTIFICATION_DEVISU_ONLINE\",\"ShipmentDetail\":{\"UseResidenceAddress\":true,\"IdDeliveryPointType\":null,\"Place\":null,\"Name\":\"asasas\",\"LastName\":\"asasasasa\",\"CountryCode\":\"IT\",\"ProvinceCode\":\"AG\",\"CityName\":\"Agrigento\",\"Address\":\"aaaa\",\"ZipCode\":\"11111\",\"ShipmentPhone\":null,\"ShipmentEmail\":null,\"DeliveryPointWeekTime\":null,\"DeliveryPointSaturdayTime\":null},\"IsAutoRenew\":null,\"RootProductCode\":\"SPID_IDENTITY_LEGAL\",\"OrderItems\":[{\"IsRoot\":true,\"ProductCode\":\"SPID_IDENTITY_LEGAL\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_MOBILE\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_L3_ASSOCIATION\",\"Quantity\":3,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_DISPLAY\",\"Quantity\":2,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_DISPLAY_CARD\",\"Quantity\":3,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_IDENTIFICATION_DEVISU_ONLINE\",\"Quantity\":1,\"Duration\":0,\"PricingType\":1,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_SHIPPING_COST\",\"Quantity\":1,\"Duration\":0,\"PricingType\":1,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null}],\"ServiceId\":null,\"PricingType\":2,\"ConventionCode\":null},\"SkipNotification\":null,\"UseImportTemplateForNotification\":null,\"VoucherCode\":\"KMUZRR7Y\"}";
            //string t2 = "{\"AnagraphicData\":{\"Anagrafica\":{\"Abi\":null,\"Cab\":null,\"Cap\":\"23452\",\"Cell\":\"\",\"CodCliente\":null,\"CodClienteDominiAruba\":\"\",\"CodFisPi\":null,\"CodiceAnagrafico\":1,\"CodiceFiscale\":\"VFMGPL68P06F098F\",\"CodicePasspartout\":null,\"CognomeRs\":\"Vefimma\",\"Comune\":\"BerzoDemo\",\"ContoCorrente\":null,\"Email\":\"d.brunello@fastcode.it\",\"Fax\":\"\",\"FlagAzPr\":false,\"FlagRivenditore\":null,\"IDAnagrafica\":" + idanag1 + ",\"Importato\":0,\"Indirizzo\":\"asdfasdf\",\"Nome\":\"Goppulo\",\"NomeBanca\":null,\"Note\":null,\"NumeroDocumento\":null,\"PartitaIva\":\"\",\"Password\":\"\",\"PasswordDominiAruba\":\"\",\"Provincia\":\"BS\",\"Realm\":null,\"Stato\":\"IT\",\"Telefono\":\"+392345245555\",\"TipoDocumento\":null,\"UserName\":null,\"UserPass\":null,\"IDTipoUtenteAnagrafica\":1},\"DatiAggiuntivi\":{\"IDAnagraficaDatiAggiuntivi\":" + idanag2 + ",\"IDAnagrafica\":836675111,\"DataNascita\":\"1900-01-01T00:00:00\",\"ComuneNascita\":\"\",\"ProvinciaNascita\":\"\",\"IDAnagraficaDocumenti\":1,\"NumeroDocumento\":\"\",\"EnteRilascioDocumento\":\"\",\"DataRilascioDocumento\":\"1900-01-01T00:00:00\",\"Email\":\"\",\"EmailCertificata\":\"\",\"StatoNascita\":\"\",\"Skype\":\"\",\"Facebook\":\"\",\"Twitter\":\"\",\"Sesso\":null,\"Cognome\":\"\",\"CommLanguage\":\"it\",\"FlagEsenteIva\":null,\"FlagPivaNonDisponibile\":null}},\"SubConservationOrder\":null,\"SpidOrder\":{\"SpidIdentityId\":null,\"IdentityRecognitionSelectedCode\":\"SPID_IDENTIFICATION_PERSON\",\"ShipmentDetail\":{\"UseResidenceAddress\":true,\"IdDeliveryPointType\":null,\"Place\":null,\"Name\":\"Goppulo\",\"LastName\":\"Vefimma\",\"CountryCode\":\"IT\",\"ProvinceCode\":\"BS\",\"CityName\":\"BerzoDemo\",\"Address\":\"asdfasdf\",\"ZipCode\":\"23452\",\"ShipmentPhone\":null,\"ShipmentEmail\":null,\"DeliveryPointWeekTime\":null,\"DeliveryPointSaturdayTime\":null},\"IsAutoRenew\":null,\"RootProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"OrderItems\":[{\"IsRoot\":true,\"ProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_MOBILE\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_L3_ASSOCIATION\",\"Quantity\":2,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_DISPLAY\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_DISPLAY_CARD\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_SHIPPING_COST\",\"Quantity\":1,\"Duration\":0,\"PricingType\":1,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null}],\"ServiceId\":null,\"PricingType\":2,\"ConventionCode\":null},\"SkipNotification\":null,\"UseImportTemplateForNotification\":null,\"VoucherCode\":\"KMUZRR7Y\"}";
            //string t3 = "{\"AnagraphicData\":{\"Anagrafica\":{\"Abi\":null,\"Cab\":null,\"Cap\":\"20125\",\"Cell\":\"\",\"CodCliente\":null,\"CodClienteDominiAruba\":\"\",\"CodFisPi\":null,\"CodiceAnagrafico\":2,\"CodiceFiscale\":\"SHNKGE80A01F205H\",\"CodicePasspartout\":null,\"CognomeRs\":\"Shinzo\",\"Comune\":\"Milano\",\"ContoCorrente\":null,\"Email\":\"f.zogno@fastcode.it\",\"Fax\":\"\",\"FlagAzPr\":false,\"FlagRivenditore\":null,\"IDAnagrafica\":10847568,\"Importato\":0,\"Indirizzo\":\"via aaaa 1\",\"Nome\":\"Keigo\",\"NomeBanca\":null,\"Note\":null,\"NumeroDocumento\":null,\"PartitaIva\":\"\",\"Password\":\"\",\"PasswordDominiAruba\":\" \",\"Provincia\":\"MI\",\"Realm\":null,\"Stato\":\"IT\",\"Telefono\":\"+39021515134\",\"TipoDocumento\":null,\"UserName\":null,\"UserPass\":null,\"IDTipoUtenteAnagrafica\":1},\"DatiAggiuntivi\":{\"IDAnagraficaDatiAggiuntivi\":812409,\"IDAnagrafica\":10847568,\"DataNascita\":\"1900-01-01T00:00:00\",\"ComuneNascita\":\"\",\"ProvinciaNascita\":\"\",\"IDAnagraficaDocumenti\":0,\"NumeroDocumento\":\"\",\"EnteRilascioDocumento\":\"\",\"DataRilascioDocumento\":\"1800-01-01T00:00:00\",\"Email\":\"\",\"EmailCertificata\":\"\",\"StatoNascita\":\"\",\"Skype\":\"\",\"Facebook\":\"\",\"Twitter\":\"\",\"Sesso\":null,\"Cognome\":\"\",\"CommLanguage\":\"it\",\"FlagEsenteIva\":null,\"FlagPivaNonDisponibile\":null}},\"SubConservationOrder\":null,\"SpidOrder\":{\"SpidIdentityId\":null,\"IdentityRecognitionSelectedCode\":\"SPID_IDENTIFICATION_SPID_IDENTITY_PERSONAL\",\"ShipmentDetail\":null,\"IsAutoRenew\":null,\"RootProductCode\":\"SPID_IDENTITY_PROFESSIONAL\",\"OrderItems\":[{\"IsRoot\":true,\"ProductCode\":\"SPID_IDENTITY_PROFESSIONAL\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_MOBILE\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null}],\"ServiceId\":null,\"PricingType\":2,\"ConventionCode\":null},\"SkipNotification\":null,\"UseImportTemplateForNotification\":null,\"VoucherCode\":null,\"SelectedPayment\":{\"PaymentTypeCode\":\"CreditCard\",\"PaymentTypeSubCode\":\"CCRED\",\"UseAutoRenew\":true},\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"IsPaidByThirdParty\":false,\"SetOrderProccessed\":false}";
            //string orderUnderage = "{\"AnagraphicData\":{\"Anagrafica\":{\"Abi\":null,\"Cab\":null,\"Cap\":\"03030\",\"Cell\":\"+393215467897\",\"CodCliente\":null,\"CodClienteDominiAruba\":\"\",\"CodFisPi\":null,\"CodiceAnagrafico\":7,\"CodiceFiscale\":\"CLDLRD70B13A089W\",\"CodicePasspartout\":null,\"CognomeRs\":\"Caldino\",\"Comune\":\"Agrigento\",\"ContoCorrente\":null,\"Email\":\"simone.ludovici@consultant.aruba.it\",\"Fax\":\"\",\"FlagAzPr\":false,\"FlagRivenditore\":null,\"IDAnagrafica\":10847650,\"Importato\":0,\"Indirizzo\":\"Via fresco,11\",\"Nome\":\"Alfredo\",\"NomeBanca\":null,\"Note\":null,\"NumeroDocumento\":null,\"PartitaIva\":\"\",\"Password\":\"\",\"PasswordDominiAruba\":\" \",\"Provincia\":\"AG\",\"Realm\":null,\"Stato\":\"IT\",\"Telefono\":\"+39321321321321\",\"TipoDocumento\":null,\"UserName\":null,\"UserPass\":null,\"IDTipoUtenteAnagrafica\":1},\"DatiAggiuntivi\":{\"IDAnagraficaDatiAggiuntivi\":812482,\"IDAnagrafica\":10847650,\"DataNascita\":\"1970-02-13T00:00:00\",\"ComuneNascita\":\"Agrigento\",\"ProvinciaNascita\":\"AG\",\"IDAnagraficaDocumenti\":0,\"NumeroDocumento\":\"\",\"EnteRilascioDocumento\":\"\",\"DataRilascioDocumento\":\"1753-01-01T00:00:00\",\"Email\":\"\",\"EmailCertificata\":\"\",\"StatoNascita\":\"IT\",\"Skype\":\"\",\"Facebook\":\"\",\"Twitter\":\"\",\"Sesso\":\"M\",\"Cognome\":\"\",\"CommLanguage\":\"it\",\"FlagEsenteIva\":false,\"FlagPivaNonDisponibile\":null}},\"SubConservationOrder\":null,\"SpidOrder\":{\"SpidIdentityId\":null,\"IdentityRecognitionSelectedCode\":\"SPID_IDENTIFICATION_TS_CNS\",\"ShipmentDetail\":null,\"IsAutoRenew\":null,\"RootProductCode\":\"SPID_IDENTITY_UNDERAGE\",\"OrderItems\":[{\"IsRoot\":true,\"ProductCode\":\"SPID_IDENTITY_UNDERAGE\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_MOBILE\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null}],\"ServiceId\":null,\"PricingType\":2,\"ConventionCode\":null},\"SkipNotification\":null,\"UseImportTemplateForNotification\":null,\"VoucherCode\":null,\"SelectedPayment\":{\"PaymentTypeCode\":null,\"PaymentTypeSubCode\":null,\"UseAutoRenew\":false},\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"IsPaidByThirdParty\":false,\"SetOrderProccessed\":false,\"SubAccount\":{\"ServiceId\":0,\"Nome\":\"POSTO\",\"CognomeRs\":\"POCO\",\"CodiceFiscale\":\"SCOPST10A01H501F\",\"PartitaIva\":null}}";
            //string orderPersonal = "{\"AnagraphicData\":{\"Anagrafica\":{\"Abi\":null,\"Cab\":null,\"Cap\":\"03030\",\"Cell\":\"\",\"CodCliente\":null,\"CodClienteDominiAruba\":null,\"CodFisPi\":null,\"CodiceAnagrafico\":0,\"CodiceFiscale\":\"VPULPL88E71B038D\",\"CodicePasspartout\":null,\"CognomeRs\":\"Vupu\",\"Comune\":\"Alfiano Natta\",\"ContoCorrente\":null,\"Email\":\"simone.ludovici@consultant.aruba.it\",\"Fax\":null,\"FlagAzPr\":false,\"FlagRivenditore\":null,\"IDAnagrafica\":10849147,\"Importato\":0,\"Indirizzo\":\"asdasd adasdasd\",\"Nome\":\"Loppaluga\",\"NomeBanca\":null,\"Note\":null,\"NumeroDocumento\":null,\"PartitaIva\":\"\",\"Password\":null,\"PasswordDominiAruba\":\" \",\"Provincia\":\"AL\",\"Realm\":null,\"Stato\":\"IT\",\"Telefono\":\" + 3939255698\",\"TipoDocumento\":null,\"UserName\":null,\"UserPass\":null,\"IDTipoUtenteAnagrafica\":1},\"DatiAggiuntivi\":{\"IDAnagraficaDatiAggiuntivi\":813330,\"IDAnagrafica\":10849147,\"DataNascita\":\"1900 - 01 - 01T00: 00:00\",\"ComuneNascita\":\"\",\"ProvinciaNascita\":\"\",\"IDAnagraficaDocumenti\":0,\"NumeroDocumento\":\"\",\"EnteRilascioDocumento\":\"\",\"DataRilascioDocumento\":\"1800 - 01 - 01T00: 00:00\",\"Email\":\"\",\"EmailCertificata\":\"\",\"StatoNascita\":\"\",\"Skype\":\"\",\"Facebook\":\"\",\"Twitter\":\"\",\"Sesso\":null,\"Cognome\":\"\",\"CommLanguage\":\"it\",\"FlagEsenteIva\":null,\"FlagPivaNonDisponibile\":null}},\"SubConservationOrder\":null,\"SpidOrder\":{\"SpidIdentityId\":null,\"IdentityRecognitionSelectedCode\":\"SPID_IDENTIFICATION_SIGNATURE\",\"ShipmentDetail\":null,\"IsAutoRenew\":null,\"RootProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"OrderItems\":[{\"IsRoot\":true,\"ProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_MOBILE\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null}],\"ServiceId\":null,\"PricingType\":2,\"ConventionCode\":null},\"SkipNotification\":null,\"UseImportTemplateForNotification\":null,\"VoucherCode\":null,\"SelectedPayment\":{\"PaymentTypeCode\":null,\"PaymentTypeSubCode\":null,\"UseAutoRenew\":false},\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"IsPaidByThirdParty\":false,\"SetOrderProccessed\":false,\"SubAccount\":null}";

            //string orderIdentificationFD = "{\"AnagraphicData\":{\"Anagrafica\":{\"Abi\":null,\"Cab\":null,\"Cap\":\"03030\",\"Cell\":\"\",\"CodCliente\":null,\"CodClienteDominiAruba\":\"\",\"CodFisPi\":null,\"CodiceAnagrafico\":1,\"CodiceFiscale\":\"CDDLTR79E28G535S\",\"CodicePasspartout\":null,\"CognomeRs\":\"Cuddose\",\"Comune\":\"Castel di Casio\",\"ContoCorrente\":null,\"Email\":\"simone.ludovici@consultant.aruba.it\",\"Fax\":\"\",\"FlagAzPr\":false,\"FlagRivenditore\":null,\"IDAnagrafica\":10851831,\"Importato\":0,\"Indirizzo\":\"strada zappagedo, 1000\",\"Nome\":\"Lettoro\",\"NomeBanca\":null,\"Note\":null,\"NumeroDocumento\":null,\"PartitaIva\":\"\",\"Password\":\"\",\"PasswordDominiAruba\":\" \",\"Provincia\":\"BO\",\"Realm\":null,\"Stato\":\"IT\",\"Telefono\":\"+39321321321321\",\"TipoDocumento\":null,\"UserName\":null,\"UserPass\":null,\"IDTipoUtenteAnagrafica\":1},\"DatiAggiuntivi\":{\"IDAnagraficaDatiAggiuntivi\":814322,\"IDAnagrafica\":10851831,\"DataNascita\":\"1900-01-01T00:00:00\",\"ComuneNascita\":\"\",\"ProvinciaNascita\":\"\",\"IDAnagraficaDocumenti\":0,\"NumeroDocumento\":\"\",\"EnteRilascioDocumento\":\"\",\"DataRilascioDocumento\":\"1800-01-01T00:00:00\",\"Email\":\"\",\"EmailCertificata\":\"\",\"StatoNascita\":\"\",\"Skype\":\"\",\"Facebook\":\"\",\"Twitter\":\"\",\"Sesso\":null,\"Cognome\":\"\",\"CommLanguage\":\"it\",\"FlagEsenteIva\":null,\"FlagPivaNonDisponibile\":null}},\"SubConservationOrder\":null,\"SpidOrder\":{\"SpidIdentityId\":null,\"IdentityRecognitionSelectedCode\":\"SPID_IDENTIFICATION_DEVISU_ONLINE\",\"ShipmentDetail\":null,\"IsAutoRenew\":null,\"RootProductCode\":\"SPID_IDENTITY_PROFESSIONAL\",\"OrderItems\":[{\"IsRoot\":true,\"ProductCode\":\"SPID_IDENTITY_PROFESSIONAL\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_MOBILE\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_IDENTIFICATION_DEVISU_ONLINE\",\"Quantity\":1,\"Duration\":0,\"PricingType\":1,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null}],\"ServiceId\":null,\"PricingType\":2,\"ConventionCode\":null},\"SkipNotification\":null,\"UseImportTemplateForNotification\":null,\"VoucherCode\":null,\"SelectedPayment\":{\"PaymentTypeCode\":\"CreditCard\",\"PaymentTypeSubCode\":\"CCRED\",\"UseAutoRenew\":true},\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"IsPaidByThirdParty\":false,\"SetOrderProccessed\":false,\"SubAccount\":null}";
            //string orderDVO = "{\"AnagraphicData\":{\"Anagrafica\":{\"Abi\":null,\"Cab\":null,\"Cap\":\"03030\",\"Cell\":\"\",\"CodCliente\":null,\"CodClienteDominiAruba\":\"\",\"CodFisPi\":null,\"CodiceAnagrafico\":2,\"CodiceFiscale\":\"TLLLMM93A47I346U\",\"CodicePasspartout\":null,\"CognomeRs\":\"Tollarape\",\"Comune\":\"Barbara\",\"ContoCorrente\":null,\"Email\":\"simone.ludovici@consultant.aruba.it\",\"Fax\":\"\",\"FlagAzPr\":false,\"FlagRivenditore\":null,\"IDAnagrafica\":10851800,\"Importato\":0,\"Indirizzo\":\"asdasda sdas ddf\",\"Nome\":\"Limma\",\"NomeBanca\":null,\"Note\":null,\"NumeroDocumento\":null,\"PartitaIva\":\"\",\"Password\":\"\",\"PasswordDominiAruba\":\" \",\"Provincia\":\"AN\",\"Realm\":null,\"Stato\":\"IT\",\"Telefono\":\"+39321321321321\",\"TipoDocumento\":null,\"UserName\":null,\"UserPass\":null,\"IDTipoUtenteAnagrafica\":1},\"DatiAggiuntivi\":{\"IDAnagraficaDatiAggiuntivi\":814309,\"IDAnagrafica\":10851800,\"DataNascita\":\"1900-01-01T00:00:00\",\"ComuneNascita\":\"\",\"ProvinciaNascita\":\"\",\"IDAnagraficaDocumenti\":0,\"NumeroDocumento\":\"\",\"EnteRilascioDocumento\":\"\",\"DataRilascioDocumento\":\"1800-01-01T00:00:00\",\"Email\":\"\",\"EmailCertificata\":\"\",\"StatoNascita\":\"\",\"Skype\":\"\",\"Facebook\":\"\",\"Twitter\":\"\",\"Sesso\":null,\"Cognome\":\"\",\"CommLanguage\":\"it\",\"FlagEsenteIva\":null,\"FlagPivaNonDisponibile\":null}},\"SubConservationOrder\":null,\"SpidOrder\":{\"SpidIdentityId\":null,\"IdentityRecognitionSelectedCode\":\"SPID_IDENTIFICATION_DEVISU_ONLINE\",\"ShipmentDetail\":null,\"IsAutoRenew\":null,\"RootProductCode\":\"SPID_IDENTITY_PROFESSIONAL\",\"OrderItems\":[{\"IsRoot\":true,\"ProductCode\":\"SPID_IDENTITY_PROFESSIONAL\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_MOBILE\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_IDENTIFICATION_DEVISU_ONLINE\",\"Quantity\":1,\"Duration\":0,\"PricingType\":1,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null}],\"ServiceId\":null,\"PricingType\":2,\"ConventionCode\":null},\"SkipNotification\":null,\"UseImportTemplateForNotification\":null,\"VoucherCode\":null,\"SelectedPayment\":{\"PaymentTypeCode\":\"CreditCard\",\"PaymentTypeSubCode\":\"CCRED\",\"UseAutoRenew\":true},\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"IsPaidByThirdParty\":false,\"SetOrderProccessed\":false,\"SubAccount\":null}\r\n";
            string renewOrder = "{\"ServiceId\":null,\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"10852681\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":1,\"ParameterName\":\"SPID_IDENTIFICATION_TYPE\",\"ParameterValue\":\"SPID_IDENTIFICATION_TS_CNS\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_OTP_MOBILE\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_IDENTIFICATION_TS_CNS\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"ESEC_SPID_CGC\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"ESEC_SPID_VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":\"\",\"CanExtendIdentity\":true,\"SelectedPayment\":{\"PaymentTypeCode\":null,\"PaymentTypeSubCode\":null,\"UseAutoRenew\":false},\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":2},\"SubAccount\":null}";

            //renewOrder = "{\"AnagraphicData\":{\"Anagrafica\":{\"Abi\":null,\"Cab\":null,\"Cap\":\"01023\",\"Cell\":\"+393331245789\",\"CodCliente\":null,\"CodClienteDominiAruba\":null,\"CodFisPi\":null,\"CodiceAnagrafico\":0,\"CodiceFiscale\":\"DDDFLP90B24F558L\",\"CodicePasspartout\":null,\"CognomeRs\":\"Daddomo\",\"Comune\":\"Agrigento\",\"ContoCorrente\":null,\"Email\":\"elvis.pina@consultant.aruba.it\",\"Fax\":null,\"FlagAzPr\":false,\"FlagRivenditore\":null,\"IDAnagrafica\":10926764,\"Importato\":0,\"Indirizzo\":\"via 123\",\"Nome\":\"Follepese\",\"NomeBanca\":null,\"Note\":null,\"NumeroDocumento\":null,\"PartitaIva\":\"\",\"Password\":null,\"PasswordDominiAruba\":\" \",\"Provincia\":\"AG\",\"Realm\":null,\"Stato\":\"IT\",\"Telefono\":\"+393331245789\",\"TipoDocumento\":null,\"UserName\":null,\"UserPass\":null,\"IDTipoUtenteAnagrafica\":1,\"CommLanguage\":null},\"DatiAggiuntivi\":{\"IDAnagraficaDatiAggiuntivi\":817660,\"IDAnagrafica\":10926764,\"DataNascita\":\"1900-01-01T00:00:00\",\"ComuneNascita\":\"\",\"ProvinciaNascita\":\"\",\"IDAnagraficaDocumenti\":0,\"NumeroDocumento\":\"\",\"EnteRilascioDocumento\":\"\",\"DataRilascioDocumento\":\"1800-01-01T00:00:00\",\"Email\":\"\",\"EmailCertificata\":\"\",\"StatoNascita\":\"\",\"Skype\":\"\",\"Facebook\":\"\",\"Twitter\":\"\",\"Sesso\":null,\"Cognome\":\"\",\"CommLanguage\":\"it\",\"FlagEsenteIva\":null,\"FlagPivaNonDisponibile\":null}},\"SubConservationOrder\":null,\"SpidOrder\":{\"SpidIdentityId\":2225000,\"IdentityRecognitionSelectedCode\":null,\"ShipmentDetail\":null,\"IsAutoRenew\":null,\"RootProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"OrderItems\":[{\"IsRoot\":true,\"ProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"Quantity\":1,\"Duration\":0,\"PricingType\":3,\"Renew_ServiceID\":2225000,\"Renew_ExpMonths\":0},{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_DISPLAY\",\"Quantity\":1,\"Duration\":1,\"PricingType\":3,\"Renew_ServiceID\":2225016,\"Renew_ExpMonths\":10}],\"ServiceId\":null,\"PricingType\":3,\"ConventionCode\":null},\"SkipNotification\":null,\"UseImportTemplateForNotification\":null,\"VoucherCode\":null,\"SelectedPayment\":{\"PaymentTypeCode\":\"CreditCard\",\"PaymentTypeSubCode\":\"CCRED\",\"UseAutoRenew\":false},\"CustomerInvoiceIdentity\":null,\"IsPaidByThirdParty\":false,\"SetOrderProccessed\":false,\"SubAccount\":null}";

            // order
            //renewOrder = "{\"AnagraphicData\":{\"Anagrafica\":{\"Abi\":null,\"Cab\":null,\"Cap\":\"01023\",\"Cell\":\"+393331245789\",\"CodCliente\":null,\"CodClienteDominiAruba\":null,\"CodFisPi\":null,\"CodiceAnagrafico\":0,\"CodiceFiscale\":\"DDDFLP90B24F558L\",\"CodicePasspartout\":null,\"CognomeRs\":\"Daddomo\",\"Comune\":\"Agrigento\",\"ContoCorrente\":null,\"Email\":\"elvis.pina@consultant.aruba.it\",\"Fax\":null,\"FlagAzPr\":false,\"FlagRivenditore\":null,\"IDAnagrafica\":10926764,\"Importato\":0,\"Indirizzo\":\"via 123\",\"Nome\":\"Follepese\",\"NomeBanca\":null,\"Note\":null,\"NumeroDocumento\":null,\"PartitaIva\":\"\",\"Password\":null,\"PasswordDominiAruba\":\" \",\"Provincia\":\"AG\",\"Realm\":null,\"Stato\":\"IT\",\"Telefono\":\"+393331245789\",\"TipoDocumento\":null,\"UserName\":null,\"UserPass\":null,\"IDTipoUtenteAnagrafica\":1,\"CommLanguage\":null},\"DatiAggiuntivi\":{\"IDAnagraficaDatiAggiuntivi\":817660,\"IDAnagrafica\":10926764,\"DataNascita\":\"1900-01-01T00:00:00\",\"ComuneNascita\":\"\",\"ProvinciaNascita\":\"\",\"IDAnagraficaDocumenti\":0,\"NumeroDocumento\":\"\",\"EnteRilascioDocumento\":\"\",\"DataRilascioDocumento\":\"1800-01-01T00:00:00\",\"Email\":\"\",\"EmailCertificata\":\"\",\"StatoNascita\":\"\",\"Skype\":\"\",\"Facebook\":\"\",\"Twitter\":\"\",\"Sesso\":null,\"Cognome\":\"\",\"CommLanguage\":\"it\",\"FlagEsenteIva\":null,\"FlagPivaNonDisponibile\":null}},\"SubConservationOrder\":null,\"SpidOrder\":{\"SpidIdentityId\":2225000,\"IdentityRecognitionSelectedCode\":null,\"ShipmentDetail\":null,\"IsAutoRenew\":null,\"RootProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"OrderItems\":[{\"IsRoot\":true,\"ProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"Quantity\":1,\"Duration\":0,\"PricingType\":3,\"Renew_ServiceID\":2225000,\"Renew_ExpMonths\":0},{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_DISPLAY\",\"Quantity\":1,\"Duration\":1,\"PricingType\":3,\"Renew_ServiceID\":2225016,\"Renew_ExpMonths\":10}],\"ServiceId\":null,\"PricingType\":3,\"ConventionCode\":null},\"SkipNotification\":null,\"UseImportTemplateForNotification\":null,\"VoucherCode\":null,\"SelectedPayment\":{\"PaymentTypeCode\":\"CreditCard\",\"PaymentTypeSubCode\":\"CCRED\",\"UseAutoRenew\":false},\"CustomerInvoiceIdentity\":null,\"IsPaidByThirdParty\":false,\"SetOrderProccessed\":false,\"SubAccount\":null}";

            ESecurityOrder req = JsonConvert.DeserializeObject<ESecurityOrder>(renewOrder);


            var messageBReq = GetMessageBrokerRequest(req);
            var workflow = new WFSaveOrderESecurity(messageBReq);

            //Run workflow
            workflow.Run();

            //Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not successfull: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void TestParallelSaveOrderSpid()
        {
            string order = "{\"AnagraphicData\":{\"Anagrafica\":{\"Abi\":null,\"Cab\":null,\"Cap\":\"00123\",\"Cell\":\"+393331245789\",\"CodCliente\":null,\"CodClienteDominiAruba\":\"\",\"CodFisPi\":null,\"CodiceAnagrafico\":1,\"CodiceFiscale\":\"MRRBGR94D01G583M\",\"CodicePasspartout\":null,\"CognomeRs\":\"Marrupobu\",\"Comune\":\"Agrigento\",\"ContoCorrente\":null,\"Email\":\"elvis.pina@consultant.aruba.it\",\"Fax\":\"\",\"FlagAzPr\":false,\"FlagRivenditore\":null,\"IDAnagrafica\":10934122,\"Importato\":0,\"Indirizzo\":\"via 123\",\"Nome\":\"Bugeru\",\"NomeBanca\":null,\"Note\":null,\"NumeroDocumento\":null,\"PartitaIva\":\"\",\"Password\":\"\",\"PasswordDominiAruba\":\" \",\"Provincia\":\"AG\",\"Realm\":null,\"Stato\":\"IT\",\"Telefono\":\"+393331245789\",\"TipoDocumento\":null,\"UserName\":null,\"UserPass\":null,\"IDTipoUtenteAnagrafica\":1,\"CommLanguage\":null},\"DatiAggiuntivi\":{\"IDAnagraficaDatiAggiuntivi\":822046,\"IDAnagrafica\":10934122,\"DataNascita\":\"1900-01-01T00:00:00\",\"ComuneNascita\":\"\",\"ProvinciaNascita\":\"\",\"IDAnagraficaDocumenti\":0,\"NumeroDocumento\":\"\",\"EnteRilascioDocumento\":\"\",\"DataRilascioDocumento\":\"1800-01-01T00:00:00\",\"Email\":\"\",\"EmailCertificata\":\"\",\"StatoNascita\":\"\",\"Skype\":\"\",\"Facebook\":\"\",\"Twitter\":\"\",\"Sesso\":null,\"Cognome\":\"\",\"CommLanguage\":\"it\",\"FlagEsenteIva\":null,\"FlagPivaNonDisponibile\":null}},\"SubConservationOrder\":null,\"SpidOrder\":{\"SpidIdentityId\":2230911,\"IdentityRecognitionSelectedCode\":null,\"ShipmentDetail\":null,\"IsAutoRenew\":null,\"IsIdentityRenew\":true,\"RootProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"OrderItems\":[{\"IsRoot\":true,\"ProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"Quantity\":1,\"Duration\":0,\"PricingType\":3,\"Renew_ServiceID\":2230911,\"Renew_ExpMonths\":12},{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_MOBILE\",\"Quantity\":1,\"Duration\":0,\"PricingType\":3,\"Renew_ServiceID\":2230912,\"Renew_ExpMonths\":12}],\"ServiceId\":null,\"PricingType\":3,\"ConventionCode\":null},\"SkipNotification\":null,\"UseImportTemplateForNotification\":null,\"VoucherCode\":null,\"SelectedPayment\":{\"PaymentTypeCode\":\"WireTransfer\",\"PaymentTypeSubCode\":\"CCRBCC\",\"UseAutoRenew\":false},\"CustomerInvoiceIdentity\":null,\"IsPaidByThirdParty\":false,\"SetOrderProccessed\":false,\"SubAccount\":null}";
            
            ESecurityOrder req = JsonConvert.DeserializeObject<ESecurityOrder>(order);
            var messageBReq = GetMessageBrokerRequest(req);
            var wf1 = new WFSaveOrderESecurity(messageBReq);

            ESecurityOrder req2 = JsonConvert.DeserializeObject<ESecurityOrder>(order);
            var messageBReq2 = GetMessageBrokerRequest(req2);
            var wf2 = new WFSaveOrderESecurity(messageBReq2);

            Parallel.Invoke(
                () => wf2.Run(),
                () => wf1.Run()
                );

            //var t1 = Task.Factory.StartNew(() => wf1.Run());
            //var t2 = Task.Factory.StartNew(() => wf2.Run());
            //await Task.WhenAll(t1, t2);

            Assert.AreNotEqual(wf1.IsSuccess, wf2.IsSuccess);
        }

        [TestMethod]
        public void NotifyRenewRemainder()
        {
            RenewRemainderSetup reqNoPec = new RenewRemainderSetup()
            {
                ClassOfServiceID = ClassOfService.SubConservation,
                Intervals = new List<RenewRemainderInterval>()
                 {
                     new RenewRemainderInterval() { Days = 15, IsExpired = false, OverrideStatuses = new List<int>() {2,4} },
                     new RenewRemainderInterval() { Days = 60, IsExpired = false, OverrideStatuses = null },
                     new RenewRemainderInterval() { Days = 20, IsExpired = true, OverrideStatuses = null },
                     new RenewRemainderInterval() { Days = 30, IsExpired = false, OverrideStatuses = null },
                     new RenewRemainderInterval() { Days = 7, IsExpired = false, OverrideStatuses = null },
                     new RenewRemainderInterval() { Days = 2, IsExpired = false, OverrideStatuses = null },
                     new RenewRemainderInterval() { Days = 45, IsExpired = false, OverrideStatuses = null },
                     new RenewRemainderInterval() { Days = 45, IsExpired = true, OverrideStatuses = null }
                 },
                PerformPec = false
            };

            //RenewRemainderSetup reqPec = new RenewRemainderSetup()
            //{
            //    ClassOfServiceID = ClassOfService.SubConservation,
            //    Intervals = new List<RenewRemainderInterval>()
            //    {
            //        new RenewRemainderInterval() { Days = 30, IsExpired = false, OverrideStatuses = null },
            //        new RenewRemainderInterval() { Days = 20, IsExpired = false, OverrideStatuses = null },
            //        new RenewRemainderInterval() { Days = 10, IsExpired = false, OverrideStatuses = null },
            //        new RenewRemainderInterval() { Days = 1, IsExpired = true, OverrideStatuses = null },
            //        new RenewRemainderInterval() { Days = 30, IsExpired = true, OverrideStatuses = null }
            //    },
            //    PerformPec = true
            //};

            RenewRemainderSetup reqSpid = new RenewRemainderSetup()
            {
                ClassOfServiceID = ClassOfService.Spid,
                Intervals = new List<RenewRemainderInterval>()
                {
                    new RenewRemainderInterval() { Days = 5, IsExpired = true, OverrideStatuses= null }
                },
                PerformPec = false
            };

            var messageBRequest = GetMessageBrokerRequest(reqSpid);
            string json = JsonConvert.SerializeObject(messageBRequest);

            var wf = new WFServiceRenewRemainder(messageBRequest);

            wf.Run();

            Assert.IsTrue(wf.IsSuccess, "Workflow not successfull: {0}", wf.GetErrorDescription());
        }

        [TestMethod]
        public void TestRevokeExpiredSpidServices()
        {

            var request = new RevokeSpidServices() { 
                StartingDateTime = new DateTime(2024, 07, 20),
                OrderPaymentDeadlineDays = 6 , 
                MaxServicesToRevoke = 5 ,
                DayFromNoteToSkip = 8
            };
            var messageBRequest = GetMessageBrokerRequest(request);
            string json = JsonConvert.SerializeObject(messageBRequest);
 
            var wf = new WFRevokeExpiredSpidService(messageBRequest);
            wf.Run();

            Assert.IsTrue(wf.IsSuccess, "Workflow not successfull: {0}", wf.GetErrorDescription());
        }

        [TestMethod]
        public void TestReadRevokeModuleFileFromShare()
        {
            string fileName = ConfigurationManager.AppSettings["Spid.RevokeModuleFileName"];
            string remotePath = ConfigurationManager.AppSettings["Spid.RevokeModuleFilePath"];
            remotePath = System.IO.Path.Combine(remotePath, fileName);

            var content = System.IO.File.ReadAllBytes(remotePath);

            Assert.IsNotNull(content);
        }

        [TestMethod]
        public void SuspendSubConservationService()
        {
            ProcessSubConservationServices req = new ProcessSubConservationServices()
            {
                Days = 15
            };

            var messageBRequest = GetMessageBrokerRequest(req);

            var wf = new WFSuspendSubConservationExpiredServices(messageBRequest);

            wf.Run();

            Assert.IsTrue(wf.IsSuccess, "Workflow not successfull: {0}", wf.GetErrorDescription());
        }

        [TestMethod]
        public void TestWFUpdateSpidServiceData()
        {
            List<UpdateSpidServiceDataRequest> req = new List<UpdateSpidServiceDataRequest>()
            {
                new UpdateSpidServiceDataRequest()
                {
                    LevelType = 2,
                    CredentialId = "52859",
                    NewExpirationDateUtc = null,
                    NewStatusId = 2
                }
            };

            var messageBRequest = GetMessageBrokerRequest(req);

            var wf = new WFUpdateSpidServiceData(messageBRequest);

            wf.Run();

            Assert.IsTrue(wf.IsSuccess, "Workflow not successfull: {0}", wf.GetErrorDescription());
        }

        [TestMethod]
        public void DeleteSubConservationService()
        {
            ProcessSubConservationServices req = new ProcessSubConservationServices()
            {
                Days = 60
            };

            var messageBRequest = GetMessageBrokerRequest(req);
            var wf = new WFDeleteSubConservationExpiredServices(messageBRequest);

            wf.Run();

            Assert.IsTrue(wf.IsSuccess, "Workflow not successfull: {0}", wf.GetErrorDescription());
        }

        [TestMethod]
        public void TestWFSubConservationAutoRenew()
        {
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(new SubConservationOrderToRenew());

            var x = Newtonsoft.Json.JsonConvert.SerializeObject(messageBrokerRequest);

            // Instantiate workflow 
            var workflow = new WFSubConservationAutoRenew(messageBrokerRequest);
            //workflow.OnExecuteWorkflow = WFSaveESecurityOrdersOnExecuteWorkflow;

            // Run workflow
            workflow.Run();

            var workflowResult = workflow.Result;

            // Test result            
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void TestWFSpidAutoRenewRabbit()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(new SpidOrderToRenew());

            messageBrokerRequest.WorkflowClassAssembly = "Aruba.Workflow.ESecurity";
            messageBrokerRequest.WorkflowClassName = "Spid.WFSpidAutoRenew";
            messageBrokerRequest.AppName = "SpidAutoRenew";

            //ProviderProducerUnitTest pput = new ProviderProducerUnitTest();

            //var MBREsponse = pput.EnqueueMessage(messageBrokerRequest);

            var MBREsponse = new Producer().EnqueueMessage(messageBrokerRequest);

            Assert.IsTrue(MBREsponse != null && MBREsponse.Success);

        }


        [TestMethod]
        public void TestWFSpidAutoRenew()
        {
            //var order = Newtonsoft.Json.JsonConvert.DeserializeObject<ESecurityOrder>("{\"AnagraphicData\":{\"Anagrafica\":{\"Abi\":null,\"Cab\":null,\"Cap\":\"34123\",\"Cell\":\"\",\"CodCliente\":null,\"CodClienteDominiAruba\":null,\"CodFisPi\":null,\"CodiceAnagrafico\":0,\"CodiceFiscale\":\"78873441188\",\"CodicePasspartout\":null,\"CognomeRs\":\"Togga s.p.a.\",\"Comune\":\"San Pietro Vernotico\",\"ContoCorrente\":null,\"Email\":\"m.pagliarani@fastcode.it\",\"Fax\":null,\"FlagAzPr\":true,\"FlagRivenditore\":null,\"IDAnagrafica\":7665764,\"Importato\":0,\"Indirizzo\":\"asdf\",\"Nome\":null,\"NomeBanca\":null,\"Note\":null,\"NumeroDocumento\":null,\"PartitaIva\":\"78873441188\",\"Password\":null,\"PasswordDominiAruba\":null,\"Provincia\":\"BR\",\"Realm\":null,\"Stato\":\"IT\",\"Telefono\":\" + 3978873441188\",\"TipoDocumento\":null,\"UserName\":null,\"UserPass\":null,\"IDTipoUtenteAnagrafica\":3},\"DatiAggiuntivi\":{\"IDAnagraficaDatiAggiuntivi\":180130,\"IDAnagrafica\":7665764,\"DataNascita\":\"1753 - 01 - 01T00: 00:00\",\"ComuneNascita\":\"\",\"ProvinciaNascita\":\"\",\"IDAnagraficaDocumenti\":0,\"NumeroDocumento\":\"\",\"EnteRilascioDocumento\":\"\",\"DataRilascioDocumento\":\"1800 - 01 - 01T00: 00:00\",\"Email\":\"\",\"EmailCertificata\":\"\",\"StatoNascita\":\"\",\"Skype\":\"\",\"Facebook\":\"\",\"Twitter\":\"\",\"Sesso\":null,\"Cognome\":\"\",\"CommLanguage\":\"it\",\"FlagEsenteIva\":null,\"FlagPivaNonDisponibile\":null}},\"SubConservationOrder\":null,\"SpidOrder\":{\"SpidIdentityId\":4,\"IdentityRecognitionSelectedCode\":null,\"ShipmentDetail\":null,\"IsAutoRenew\":true,\"RootProductCode\":\"SPID_IDENTITY_LEGAL\",\"OrderItems\":[{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_DISPLAY\",\"Quantity\":1,\"Duration\":1,\"PricingType\":3,\"Renew_ServiceID\":5526,\"Renew_ExpMonths\":null}],\"ServiceId\":5526,\"PricingType\":3}}");


            // Incapsulate parameter in MessageBrokerReques t            

            var messageBrokerRequest = GetMessageBrokerRequest(new SpidOrderToRenew());

            var x = Newtonsoft.Json.JsonConvert.SerializeObject(messageBrokerRequest);

            // Instantiate workflow 
            var workflow = new WFSpidAutoRenew(messageBrokerRequest);
            workflow.OnExecuteWorkflow = WFSaveESecurityOrdersOnExecuteWorkflow;

            // Run workflow
            workflow.Run();

            var workflowResult = workflow.Result;

            // Test result            
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_OPGetSpidAutoRenewOrders()
        {
            var providerMapper = new Aruba.Business.Entities.Mapping.Esecurity.Spid.ProviderMapper();
            var businessMapper = new Aruba.Business.Entities.Mapping.Esecurity.Spid.BusinessMapper();

            var _spidProvider = new ExentricaSpidProvider(
                            providerMapper,
                            businessMapper,
                            "SPA",
                            "provisioning_spa_2",
                            "prv-password293@dev"
                            );

            var op = new OPGetSpidAutoRenewOrders(
                new SPIDBL(providerMapper,
                           businessMapper,
                            GetUserContext(DefaultCompanyCode, DefaultLogin),
                           new SpidBusinessConfiguration(
                              "IMPFORUM18",
                               "IMPCDRL22",
                               90)
                ),
                _spidProvider,
                new SpidAutoRenewSetUp()
                {
                    ClassOfServiceID = ClassOfService.Spid
                },
                "SPID_OTP_MOBILE",
                3879
            );


            // Run workflow
            op.Run();

            var workflowResult = op.Result;

            _spidProvider.Dispose();
            // Test result            
            Assert.IsTrue(op.IsSuccess, "Workflow not success: {0}", op.GetErrorDescription());
        }

        [TestMethod]
        public void WSSpidAutoRenewRemainderWF()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(new SpidOrderToRenew());
            var x = Newtonsoft.Json.JsonConvert.SerializeObject(messageBrokerRequest);

            // Instantiate workflow 
            var workflow = new WFSpidAutoRenewRemainder(messageBrokerRequest);
            //workflow.OnExecuteWorkflow = WFSaveESecurityOrdersOnExecuteWorkflow;

            // Run workflow
            workflow.Run();

            var workflowResult = workflow.Result;

            // Test result            
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }



        [TestMethod]
        public void Test_WFInsertSpidShipmentPI_OK()
        {
            string mydata = "{ \"IDTechnorailState\": 18, \"OperatoreName\": \"test_andrea\",\"Note\": \"test_andrea\",\"OrderToWork\": [{ \"IDOrdine\": 81862422,\"IDMultiOrdine\": \"MO11256951     \",      \"Canceled\": \"false\",\"TrackingNumber\":null}]}";
            SpidShipmentPIRequest param = Newtonsoft.Json.JsonConvert.DeserializeObject<SpidShipmentPIRequest>(mydata);

            var messageBrokerRequest = GetMessageBrokerRequest(param);


            WFInsertSpidShipmentPI workflow = new WFInsertSpidShipmentPI(messageBrokerRequest);
            workflow.Run();

            var mbr = new MessageBrokerResponse()
            {
                IsAsync = workflow.IsAsync,
                MessageId = (workflow.Message ?? new MessageBrokerRequest()).MessageId,
                Error = workflow.Error,
                Success = workflow.IsSuccess,
                ResultValue = workflow.GetResultJson()
            };

            // Test result            
            Assert.IsTrue(mbr.Success, "Workflow not success: {0}", mbr.Error?.GetDescription());
        }

        [TestMethod]
        public void TestWFSaveOrder()
        {
            //var eSecurityOrderParam = Newtonsoft.Json.JsonConvert.DeserializeObject< ESecurityOrder>("{\"AnagraphicData\":{\"Anagrafica\":{\"Abi\":null,\"Cab\":null,\"Cap\":\"31231\",\"Cell\":\"+39312312\",\"CodCliente\":null,\"CodClienteDominiAruba\":null,\"CodFisPi\":null,\"CodiceAnagrafico\":0,\"CodiceFiscale\":\"69588951645\",\"CodicePasspartout\":null,\"CognomeRs\":\"dsadasasd\",\"Comune\":\"Averara\",\"ContoCorrente\":null,\"Email\":\"matteo.fioriti@staff.aruba.it\",\"Fax\":null,\"FlagAzPr\":true,\"FlagRivenditore\":null,\"IDAnagrafica\":7665530,\"Importato\":0,\"Indirizzo\":\"dasasdas\",\"Nome\":null,\"NomeBanca\":null,\"Note\":null,\"NumeroDocumento\":null,\"PartitaIva\":\"69588951645\",\"Password\":null,\"PasswordDominiAruba\":null,\"Provincia\":\"BG\",\"Realm\":null,\"Stato\":\"IT\",\"Telefono\":\"+39312312\",\"TipoDocumento\":null,\"UserName\":null,\"UserPass\":null,\"IDTipoUtenteAnagrafica\":3},\"DatiAggiuntivi\":{\"IDAnagraficaDatiAggiuntivi\":179959,\"IDAnagrafica\":7665530,\"DataNascita\":\"1753-01-01T00:00:00\",\"ComuneNascita\":\"\",\"ProvinciaNascita\":\"\",\"IDAnagraficaDocumenti\":0,\"NumeroDocumento\":\"\",\"EnteRilascioDocumento\":\"\",\"DataRilascioDocumento\":\"1800-01-01T00:00:00\",\"Email\":\"\",\"EmailCertificata\":\"\",\"StatoNascita\":\"\",\"Skype\":\"\",\"Facebook\":\"\",\"Twitter\":\"\",\"Sesso\":null,\"Cognome\":\"\",\"CommLanguage\":\"it\",\"FlagEsenteIva\":null,\"FlagPivaNonDisponibile\":null}},\"SubConservationOrder\":null,\"SpidOrder\":{\"SpidIdentityId\":5029,\"IdentityRecognitionSelectedCode\":null,\"ShipmentDetail\":null,\"RootProductCode\":\"SPID_IDENTITY_LEGAL\",\"OrderItems\":[{\"IsRoot\":true,\"ProductCode\":\"SPID_IDENTITY_LEGAL\",\"Quantity\":1,\"Duration\":0,\"PricingType\":3,\"Renew_ServiceID\":5029,\"Renew_ExpMonths\":12}],\"ServiceId\":null,\"PricingType\":3}}");

            //var eSecurityOrderParam = Newtonsoft.Json.JsonConvert.DeserializeObject<ESecurityOrder>("[{\"Name\":\"ESecurityOrder\",\"Value\":{\"$type\":\"ESecurityOrder, DTO\",\"AnagraphicData\":{\"Anagrafica\":{\"Abi\":null,\"Cab\":null,\"Cap\":\"31231\",\"Cell\":\" + 39321321\",\"CodCliente\":null,\"CodClienteDominiAruba\":null,\"CodFisPi\":null,\"CodiceAnagrafico\":0,\"CodiceFiscale\":\"PDRSFF96P30L909H\",\"CodicePasspartout\":null,\"CognomeRs\":\"Pedurra\",\"Comune\":\"Campo Tures\",\"ContoCorrente\":null,\"Email\":\"matteo.fioriti@staff.aruba.it\",\"Fax\":null,\"FlagAzPr\":false,\"FlagRivenditore\":null,\"IDAnagrafica\":7665761,\"Importato\":0,\"Indirizzo\":\"dsasdasd\",\"Nome\":\"Saffo\",\"NomeBanca\":null,\"Note\":null,\"NumeroDocumento\":null,\"PartitaIva\":\"\",\"Password\":null,\"PasswordDominiAruba\":null,\"Provincia\":\"BZ\",\"Realm\":null,\"Stato\":\"IT\",\"Telefono\":\" + 39312312312\",\"TipoDocumento\":null,\"UserName\":null,\"UserPass\":null,\"IDTipoUtenteAnagrafica\":1},\"DatiAggiuntivi\":{\"IDAnagraficaDatiAggiuntivi\":180127,\"IDAnagrafica\":7665761,\"DataNascita\":\"1900 - 01 - 01T00: 00:00\",\"ComuneNascita\":\"\",\"ProvinciaNascita\":\"\",\"IDAnagraficaDocumenti\":0,\"NumeroDocumento\":\"\",\"EnteRilascioDocumento\":\"\",\"DataRilascioDocumento\":\"1800 - 01 - 01T00: 00:00\",\"Email\":\"\",\"EmailCertificata\":\"\",\"StatoNascita\":\"\",\"Skype\":\"\",\"Facebook\":\"\",\"Twitter\":\"\",\"Sesso\":null,\"Cognome\":\"\",\"CommLanguage\":\"it\",\"FlagEsenteIva\":null,\"FlagPivaNonDisponibile\":null}},\"SubConservationOrder\":null,\"SpidOrder\":{\"SpidIdentityId\":3,\"IdentityRecognitionSelectedCode\":null,\"ShipmentDetail\":null,\"IsAutoRenew\":true,\"RootProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"OrderItems\":[{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_DISPLAY_CARD\",\"Quantity\":1,\"Duration\":1,\"PricingType\":3,\"Renew_ServiceID\":5513,\"Renew_ExpMonths\":null}],\"ServiceId\":5513,\"PricingType\":3}}}]");

            ESecurityOrder eSecurityOrderParam = null;

            try
            {
                eSecurityOrderParam = Newtonsoft.Json.JsonConvert.DeserializeObject<ESecurityOrder>("{\"AnagraphicData\":{\"Anagrafica\":{\"Abi\":null,\"Cab\":null,\"Cap\":\"21100\",\"Cell\":\"+39876987868\",\"CodCliente\":null,\"CodClienteDominiAruba\":null,\"CodFisPi\":null,\"CodiceAnagrafico\":0,\"CodiceFiscale\":\"SPDTST78E04F205U\",\"CodicePasspartout\":null,\"CognomeRs\":\"PROVACONV\",\"Comune\":\"Venezia\",\"ContoCorrente\":null,\"Email\":\"g.decarli@fastcode.it\",\"Fax\":null,\"FlagAzPr\":false,\"FlagRivenditore\":null,\"IDAnagrafica\":8251645,\"Importato\":0,\"Indirizzo\":\"via varese, 1\",\"Nome\":\"TESTA\",\"NomeBanca\":null,\"Note\":null,\"NumeroDocumento\":null,\"PartitaIva\":\"\",\"Password\":null,\"PasswordDominiAruba\":null,\"Provincia\":\"VE\",\"Realm\":null,\"Stato\":\"IT\",\"Telefono\":\"+39876987868\",\"TipoDocumento\":null,\"UserName\":null,\"UserPass\":null,\"IDTipoUtenteAnagrafica\":1},\"DatiAggiuntivi\":{\"IDAnagraficaDatiAggiuntivi\":451525,\"IDAnagrafica\":8306840,\"DataNascita\":\"1900-01-01T00:00:00\",\"ComuneNascita\":\"\",\"ProvinciaNascita\":\"\",\"IDAnagraficaDocumenti\":0,\"NumeroDocumento\":\"\",\"EnteRilascioDocumento\":\"\",\"DataRilascioDocumento\":\"1800-01-01T00:00:00\",\"Email\":\"\",\"EmailCertificata\":\"\",\"StatoNascita\":\"\",\"Skype\":\"\",\"Facebook\":\"\",\"Twitter\":\"\",\"Sesso\":null,\"Cognome\":\"\",\"CommLanguage\":\"it\",\"FlagEsenteIva\":null,\"FlagPivaNonDisponibile\":null}},\"SubConservationOrder\":null,\"SpidOrder\":{\"SpidIdentityId\":4,\"IdentityRecognitionSelectedCode\":null,\"ShipmentDetail\":null,\"IsAutoRenew\":true,\"RootProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"OrderItems\":[{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_DISPLAY\",\"Quantity\":1,\"Duration\":2,\"PricingType\":1,\"Renew_ServiceID\":604650,\"Renew_ExpMonths\":0}],\"ServiceId\":604648,\"PricingType\":3,\"ConventionCode\":\"CNSCNG25\"},\"SkipNotification\":null,\"UseImportTemplateForNotification\":null,\"VoucherCode\":null}");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //var eSecurityOrderParam = Newtonsoft.Json.JsonConvert.DeserializeObject<ESecurityOrder>("[{\"Name\":\"ESecurityOrder\",\"Value\":{\"$type\":\"ESecurityOrder, DTO\",\"AnagraphicData\":{\"Anagrafica\":{\"Abi\":null,\"Cab\":null,\"Cap\":\"31231\",\"Cell\":\" + 39321321\",\"CodCliente\":null,\"CodClienteDominiAruba\":null,\"CodFisPi\":null,\"CodiceAnagrafico\":0,\"CodiceFiscale\":\"PDRSFF96P30L909H\",\"CodicePasspartout\":null,\"CognomeRs\":\"Pedurra\",\"Comune\":\"Campo Tures\",\"ContoCorrente\":null,\"Email\":\"matteo.fioriti@staff.aruba.it\",\"Fax\":null,\"FlagAzPr\":false,\"FlagRivenditore\":null,\"IDAnagrafica\":7665761,\"Importato\":0,\"Indirizzo\":\"dsasdasd\",\"Nome\":\"Saffo\",\"NomeBanca\":null,\"Note\":null,\"NumeroDocumento\":null,\"PartitaIva\":\"\",\"Password\":null,\"PasswordDominiAruba\":null,\"Provincia\":\"BZ\",\"Realm\":null,\"Stato\":\"IT\",\"Telefono\":\" + 39312312312\",\"TipoDocumento\":null,\"UserName\":null,\"UserPass\":null,\"IDTipoUtenteAnagrafica\":1},\"DatiAggiuntivi\":{\"IDAnagraficaDatiAggiuntivi\":180127,\"IDAnagrafica\":7665761,\"DataNascita\":\"1900 - 01 - 01T00: 00:00\",\"ComuneNascita\":\"\",\"ProvinciaNascita\":\"\",\"IDAnagraficaDocumenti\":0,\"NumeroDocumento\":\"\",\"EnteRilascioDocumento\":\"\",\"DataRilascioDocumento\":\"1800 - 01 - 01T00: 00:00\",\"Email\":\"\",\"EmailCertificata\":\"\",\"StatoNascita\":\"\",\"Skype\":\"\",\"Facebook\":\"\",\"Twitter\":\"\",\"Sesso\":null,\"Cognome\":\"\",\"CommLanguage\":\"it\",\"FlagEsenteIva\":null,\"FlagPivaNonDisponibile\":null}},\"SubConservationOrder\":null,\"SpidOrder\":{\"SpidIdentityId\":3,\"IdentityRecognitionSelectedCode\":null,\"ShipmentDetail\":null,\"IsAutoRenew\":true,\"RootProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"OrderItems\":[{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_DISPLAY_CARD\",\"Quantity\":1,\"Duration\":1,\"PricingType\":3,\"Renew_ServiceID\":5513,\"Renew_ExpMonths\":null}],\"ServiceId\":5513,\"PricingType\":3}}}]");

            //var eSecurityOrderParam = Newtonsoft.Json.JsonConvert.DeserializeObject<ESecurityOrder>("{\"AnagraphicData\":{\"Anagrafica\":{\"Abi\":null,\"Cab\":null,\"Cap\":\"21100\",\"Cell\":\"\",\"CodCliente\":null,\"CodClienteDominiAruba\":null,\"CodFisPi\":null,\"CodiceAnagrafico\":0,\"CodiceFiscale\":\"DCUGRL77M27F205X\",\"CodicePasspartout\":null,\"CognomeRs\":\"DECA\",\"Comune\":\"Burgio\",\"ContoCorrente\":null,\"Email\":\"g.decarli@fastcode.it\",\"Fax\":null,\"FlagAzPr\":false,\"FlagRivenditore\":null,\"IDAnagrafica\":7665995,\"Importato\":0,\"Indirizzo\":\"via xxx, 10\",\"Nome\":\"GABRIELE\",\"NomeBanca\":null,\"Note\":null,\"NumeroDocumento\":null,\"PartitaIva\":\"\",\"Password\":null,\"PasswordDominiAruba\":null,\"Provincia\":\"AG\",\"Realm\":null,\"Stato\":\"IT\",\"Telefono\":\"+393397095502\",\"TipoDocumento\":null,\"UserName\":null,\"UserPass\":null,\"IDTipoUtenteAnagrafica\":1},\"DatiAggiuntivi\":{\"IDAnagraficaDatiAggiuntivi\":180257,\"IDAnagrafica\":7665995,\"DataNascita\":\"1900-01-01T00:00:00\",\"ComuneNascita\":\"\",\"ProvinciaNascita\":\"\",\"IDAnagraficaDocumenti\":0,\"NumeroDocumento\":\"\",\"EnteRilascioDocumento\":\"\",\"DataRilascioDocumento\":\"1800-01-01T00:00:00\",\"Email\":\"\",\"EmailCertificata\":\"\",\"StatoNascita\":\"\",\"Skype\":\"\",\"Facebook\":\"\",\"Twitter\":\"\",\"Sesso\":null,\"Cognome\":\"\",\"CommLanguage\":\"it\",\"FlagEsenteIva\":null,\"FlagPivaNonDisponibile\":null}},\"SubConservationOrder\":null,\"SpidOrder\":{\"SpidIdentityId\":null,\"IdentityRecognitionSelectedCode\":\"SPID_IDENTIFICATION_DEVISU_ONLINE\",\"ShipmentDetail\":{\"UseResidenceAddress\":true,\"IdDeliveryPointType\":null,\"Place\":null,\"Name\":\"GABRIELE\",\"LastName\":\"DECA\",\"CoutryCode\":\"IT\",\"ProvinceCode\":\"AG\",\"CityName\":\"Burgio\",\"Address\":\"via xxx, 10\",\"ZipCode\":\"21100\",\"ShipmentPhone\":null,\"ShipmentEmail\":null,\"DeliveryPointWeekTime\":null,\"DeliveryPointSaturdayTime\":null},\"IsAutoRenew\":null,\"RootProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"OrderItems\":[{\"IsRoot\":true,\"ProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_MOBILE\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_L3_ASSOCIATION\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_DISPLAY\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_IDENTIFICATION_DEVISU_ONLINE\",\"Quantity\":1,\"Duration\":2,\"PricingType\":1,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_SHIPPING_COST\",\"Quantity\":1,\"Duration\":0,\"PricingType\":1,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null}],\"ServiceId\":null,\"PricingType\":2,\"ConventionCode\":null}}");              

            //var eSecurityOrderParam = Newtonsoft.Json.JsonConvert.DeserializeObject<ESecurityOrder>("{\"AnagraphicData\":{\"Anagrafica\":{\"Abi\":null,\"Cab\":null,\"Cap\":\"21000\",\"Cell\":\"+39333123456\",\"CodCliente\":null,\"CodClienteDominiAruba\":null,\"CodFisPi\":null,\"CodiceAnagrafico\":0,\"CodiceFiscale\":\"33445566772\",\"CodicePasspartout\":null,\"CognomeRs\":\"iomeragsoc\",\"Comune\":\"Varese\",\"ContoCorrente\":null,\"Email\":\"g.decarli@fastcode.it\",\"Fax\":null,\"FlagAzPr\":true,\"FlagRivenditore\":null,\"IDAnagrafica\":7988716,\"Importato\":0,\"Indirizzo\":\"via varese 1\",\"Nome\":null,\"NomeBanca\":null,\"Note\":null,\"NumeroDocumento\":null,\"PartitaIva\":\"33445566772\",\"Password\":null,\"PasswordDominiAruba\":null,\"Provincia\":\"VA\",\"Realm\":null,\"Stato\":\"IT\",\"Telefono\":\"+39333123456\",\"TipoDocumento\":null,\"UserName\":null,\"UserPass\":null,\"IDTipoUtenteAnagrafica\":3},\"DatiAggiuntivi\":{\"IDAnagraficaDatiAggiuntivi\":330091,\"IDAnagrafica\":7988716,\"DataNascita\":\"1753-01-01T00:00:00\",\"ComuneNascita\":\"\",\"ProvinciaNascita\":\"\",\"IDAnagraficaDocumenti\":0,\"NumeroDocumento\":\"\",\"EnteRilascioDocumento\":\"\",\"DataRilascioDocumento\":\"1800-01-01T00:00:00\",\"Email\":\"\",\"EmailCertificata\":\"\",\"StatoNascita\":\"\",\"Skype\":\"\",\"Facebook\":\"\",\"Twitter\":\"\",\"Sesso\":null,\"Cognome\":\"\",\"CommLanguage\":\"it\",\"FlagEsenteIva\":null,\"FlagPivaNonDisponibile\":null}},\"SubConservationOrder\":null,\"SpidOrder\":{\"SpidIdentityId\":null,\"IdentityRecognitionSelectedCode\":\"SPID_IDENTIFICATION_TS_CNS\",\"ShipmentDetail\":{\"UseResidenceAddress\":true,\"IdDeliveryPointType\":null,\"Place\":null,\"Name\":\"xxx\",\"LastName\":\"xxx\",\"CoutryCode\":\"IT\",\"ProvinceCode\":\"VA\",\"CityName\":\"Varese\",\"Address\":\"via varese 1\",\"ZipCode\":\"21000\",\"ShipmentPhone\":null,\"ShipmentEmail\":null,\"DeliveryPointWeekTime\":null,\"DeliveryPointSaturdayTime\":null},\"IsAutoRenew\":null,\"RootProductCode\":\"SPID_IDENTITY_LEGAL\",\"OrderItems\":[{\"IsRoot\":true,\"ProductCode\":\"SPID_IDENTITY_LEGAL\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_MOBILE\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_L3_ASSOCIATION\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_DISPLAY\",\"Quantity\":1,\"Duration\":1,\"PricingType\":2,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null},{\"IsRoot\":false,\"ProductCode\":\"SPID_SHIPPING_COST\",\"Quantity\":1,\"Duration\":0,\"PricingType\":1,\"Renew_ServiceID\":null,\"Renew_ExpMonths\":null}],\"ServiceId\":null,\"PricingType\":2,\"ConventionCode\":null}}");

            var messageBrokerRequest = GetMessageBrokerRequest(eSecurityOrderParam);

            var saveEsecurytyOrder = new WFSaveOrderESecurity(messageBrokerRequest);
            saveEsecurytyOrder.Run();

            var mbr = new MessageBrokerResponse()
            {
                IsAsync = saveEsecurytyOrder.IsAsync,
                MessageId = (saveEsecurytyOrder.Message ?? new MessageBrokerRequest()).MessageId,
                Error = saveEsecurytyOrder.Error,
                Success = saveEsecurytyOrder.IsSuccess,
                ResultValue = saveEsecurytyOrder.GetResultJson()
            };

            // Test result            
            Assert.IsTrue(mbr.Success, "Workflow not success: {0}", mbr.Error.GetDescription());
        }

        /*
            {
              "IsAsync": false,
              "MessageId": null,
              "ParentMessageId": null,
              "WorkflowClassAssembly": null,
              "WorkflowClassName": null,
              "QueueConfigName": null,
              "WorkflowParameters": [
                {
                  "Name": "ProcessESecurityOrdersRequest",
                  "Value": { "$type": "ProcessESecurityOrdersRequest, DTO" }
                }
              ],
              "ReferenceId": null,
              "ReferenceValue": null,
              "ClientIP": "127.0.0.1",
              "AppName": "Unit Test",
              "SessionID": "4edc34ae-54a8-4632-a400-fff91ef5ed49",
              "RequestID": "48597afe-50bb-4bf4-ac2c-1b1578e5814e",
              "Controller": null,
              "Action": null,
              "Version": "0.1.23",
              "UserContext": {
                "UserID": 23,
                "UserName": "admin-cart@aruba.it",
                "UserStatus": 1,
                "Provider": null,
                "ProviderLogin": null,
                "SubjectID": 1,
                "SubjectCode": "ARUBA",
                "SubjectTypeID": 2,
                "SubjectType": 2,
                "SubjectStatusID": 1,
                "CompanyID": 1,
                "CompanyCode": "ARUBA",
                "CompanyTypeID": 2,
                "CompanyType": 2,
                "CompanyStatusID": 1,
                "CompanyCompatibilityLevelId": 2,
                "CompanyCompatibilityLevel": 2,
                "CompanyCerberoCompanyId": 1,
                "ParentCompanyBrandID": 0,
                "ParentCompanyBrandCode": "PLATFORM",
                "IDAnagraficaTechnorail": null,
                "IDLoginTechnorail": null,
                "UseCache": false
              },
              "Login": "admin-cart@aruba.it",
              "CompanyID": 1
            }             
            */

        [TestMethod]
        public void ProcessSpidOrder()
        {

            var val = new ProcessSpidOrders() { };

            var messageBrokerRequest = GetMessageBrokerRequest(val);
            var x = JsonConvert.SerializeObject(messageBrokerRequest);

            // Instantiate workflow 
            var workflow = new WFProcessSpidOrders(messageBrokerRequest);
            workflow.OnExecuteWorkflow = WFSaveESecurityOrdersOnExecuteWorkflow;

            // Run workflow
            workflow.Run();

            // Test result            
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }

        [TestMethod]
        public void TestWFSaveOrderRenew()
        {
            ESecurityOrder eSecurityOrderParam = null;

            try
            {
                eSecurityOrderParam = JsonConvert.DeserializeObject<ESecurityOrder>("{  \"AnagraphicData\": {    \"Anagrafica\": {      \"Abi\": null,      \"Cab\": null,      \"Cap\": \"00001\",      \"Cell\": \"+39333123456\",      \"CodCliente\": null,      \"CodClienteDominiAruba\": \"\",      \"CodFisPi\": null,      \"CodiceAnagrafico\": 1,      \"CodiceFiscale\": \"SBBSNN03L22D976V\",      \"CodicePasspartout\": null,      \"CognomeRs\": \"Sabbore\",      \"Comune\": \"Agrigento\",      \"ContoCorrente\": null,      \"Email\": \"andrea.pisanelli@consultant.aruba.it\",      \"Fax\": \"\",      \"FlagAzPr\": false,      \"FlagRivenditore\": null,      \"IDAnagrafica\": 10851179,      \"Importato\": 0,      \"Indirizzo\": \"via da li\",      \"Nome\": \"Subonno\",      \"NomeBanca\": null,      \"Note\": null,      \"NumeroDocumento\": null,      \"PartitaIva\": \"\",      \"Password\": \"\",      \"PasswordDominiAruba\": \" \",      \"Provincia\": \"AG\",      \"Realm\": null,      \"Stato\": \"IT\",      \"Telefono\": \"+39333123456\",      \"TipoDocumento\": null,      \"UserName\": null,      \"UserPass\": null,      \"IDTipoUtenteAnagrafica\": 1    },    \"DatiAggiuntivi\": {      \"IDAnagraficaDatiAggiuntivi\": 814217,      \"IDAnagrafica\": 10851179,      \"DataNascita\": \"1900-01-01T00:00:00\",      \"ComuneNascita\": \"\",      \"ProvinciaNascita\": \"\",      \"IDAnagraficaDocumenti\": 0,      \"NumeroDocumento\": \"\",      \"EnteRilascioDocumento\": \"\",      \"DataRilascioDocumento\": \"1800-01-01T00:00:00\",      \"Email\": \"\",      \"EmailCertificata\": \"\",      \"StatoNascita\": \"\",      \"Skype\": \"\",      \"Facebook\": \"\",      \"Twitter\": \"\",      \"Sesso\": null,      \"Cognome\": \"\",      \"CommLanguage\": \"it\",      \"FlagEsenteIva\": null,      \"FlagPivaNonDisponibile\": null    }  },  \"SubConservationOrder\": null,  \"SpidOrder\": {    \"SpidIdentityId\": null,    \"IdentityRecognitionSelectedCode\": \"SPID_IDENTIFICATION_DEVISU_ONLINE\",    \"ShipmentDetail\": null,    \"IsAutoRenew\": null,    \"RootProductCode\": \"SPID_IDENTITY_INDIVIDUAL\",    \"OrderItems\": [      {        \"IsRoot\": true,        \"ProductCode\": \"SPID_IDENTITY_INDIVIDUAL\",        \"Quantity\": 1,        \"Duration\": 1,        \"PricingType\": 2,        \"Renew_ServiceID\": null,        \"Renew_ExpMonths\": null      },      {        \"IsRoot\": false,        \"ProductCode\": \"SPID_OTP_MOBILE\",        \"Quantity\": 1,        \"Duration\": 1,        \"PricingType\": 2,        \"Renew_ServiceID\": null,        \"Renew_ExpMonths\": null      },      {        \"IsRoot\": false,        \"ProductCode\": \"SPID_IDENTIFICATION_DEVISU_ONLINE\",        \"Quantity\": 1,        \"Duration\": 0,        \"PricingType\": 1,        \"Renew_ServiceID\": null,        \"Renew_ExpMonths\": null      }    ],    \"ServiceId\": null,    \"PricingType\": 2,    \"ConventionCode\": null  },  \"SkipNotification\": null,  \"UseImportTemplateForNotification\": null,  \"VoucherCode\": null,  \"SelectedPayment\": {    \"PaymentTypeCode\": \"PrecompiledPaymentSlip\",    \"PaymentTypeSubCode\": \"CCONT\",    \"UseAutoRenew\": false  },  \"CustomerInvoiceIdentity\": {    \"InvoicePec\": null,    \"SdiCode\": null,    \"CustomerType\": 1  },  \"IsPaidByThirdParty\": false,  \"SetOrderProccessed\": false,  \"SubAccount\": null}");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            var messageBrokerRequest = GetMessageBrokerRequest(eSecurityOrderParam);

            var saveEsecurytyOrder = new WFSaveOrderESecurity(messageBrokerRequest);
            saveEsecurytyOrder.Run();

            var mbr = new MessageBrokerResponse()
            {
                IsAsync = saveEsecurytyOrder.IsAsync,
                MessageId = (saveEsecurytyOrder.Message ?? new MessageBrokerRequest()).MessageId,
                Error = saveEsecurytyOrder.Error,
                Success = saveEsecurytyOrder.IsSuccess,
                ResultValue = saveEsecurytyOrder.GetResultJson()
            };

            // Test result            
            Assert.IsTrue(mbr.Success, "Workflow not success: {0}", mbr.Error.GetDescription());
        }

        private MessageBrokerResponse WFSaveESecurityOrdersOnExecuteWorkflow(MessageBrokerRequest request)
        {
            if (request.WorkflowParameters == null) return null;
            if (request.WorkflowParameters.Count < 1) return null;

            var eSecurityOrderParam = request.WorkflowParameters[0].Value as ESecurityOrder;
            if (eSecurityOrderParam == null) return null;
            var messageBrokerRequest = GetMessageBrokerRequest(eSecurityOrderParam);

            var saveEsecurytyOrder = new WFSaveOrderESecurity(request);
            saveEsecurytyOrder.Run();

            return new MessageBrokerResponse()
            {
                IsAsync = saveEsecurytyOrder.IsAsync,
                MessageId = (saveEsecurytyOrder.Message ?? new MessageBrokerRequest()).MessageId,
                Error = saveEsecurytyOrder.Error,
                Success = saveEsecurytyOrder.IsSuccess,
                ResultValue = saveEsecurytyOrder.GetResultJson()
            };
        }

        private MessageBrokerResponse WFSpidAutoRenewOnExecuteWorkflow(MessageBrokerRequest request)
        {
            if (request.WorkflowParameters == null) return null;
            if (request.WorkflowParameters.Count < 1) return null;

            var eSecurityOrderParam = request.WorkflowParameters[0].Value as SpidOrderToRenew;
            if (eSecurityOrderParam == null) return null;
            var messageBrokerRequest = GetMessageBrokerRequest(eSecurityOrderParam);

            var saveEsecurytyOrder = new WFSpidAutoRenew(request);
            saveEsecurytyOrder.Run();

            return new MessageBrokerResponse()
            {
                IsAsync = saveEsecurytyOrder.IsAsync,
                MessageId = (saveEsecurytyOrder.Message ?? new MessageBrokerRequest()).MessageId,
                Error = saveEsecurytyOrder.Error,
                Success = saveEsecurytyOrder.IsSuccess,
                ResultValue = saveEsecurytyOrder.GetResultJson()
            };
        }


        /*private SendMailForESecurityOrderInfo GetESecurityOrderInfo()
        {
            return new SendMailForESecurityOrderInfo() {
                 IsFirstOrder = true,
                 OrderID= "MO10136771", MainOrderID = 70049755, ServiceID=399992,CustomerID=7942956,
                Total =129,OrderDate= DateTime.Now, NotificationType= NotificationType.ESecurity_Spid_FirstOrder,
                PaymentTypeCode= "",SubConservationOrderResult=null,
                SpidOrderResult = new ESecuritySpidOrderInternalResult()
                {
                    IdentityOrderId = 70049755,
                    IdentityType = "L2 con OTP Mobile",
                    IdentityDuration = 2,
                    IdentityPrice = 35,
                    ProductCode = "SPID_IDENTITY_LEGAL",
                    OTPs = new List<ESecuritySpidOtpOrderInternalResult>()
                    {
                        new ESecuritySpidOtpOrderInternalResult() { OtpOrderId=70049755,OtpType="Spid Otp Mobile",Quantity=1,Duration=2,Price= 0,ShippingPrice=0 },
                        new ESecuritySpidOtpOrderInternalResult() { OtpOrderId=70049757,OtpType="Spid OTP display card",Quantity=2,Duration=2,Price=40,ShippingPrice=0 }
                    },
                    L3s = new List<ESecuritySpidL3OrderInternalResult>()
                    {
                        new ESecuritySpidL3OrderInternalResult() { L3OrderId=70049756,L3Type="Spid L3 association",Quantity=2,Duration=2,Price=44 }
                    },
                    IdentificationType = "SPID_IDENTIFICATION_SIGNATURE",
                    ShipmentDetail = new ShipmentDetail()
                    {
                        UseResidenceAddress = true,
                        IdDeliveryPointType = null,
                        Place = null,
                        Name = "dfgdfg",
                        LastName = "dfgdfgfd",
                        CoutryCode = "IT",
                        ProvinceCode = "BO",
                        CityName = "Alto Reno Terme",
                        Address = "sdfgsdfg",
                        ZipCode = "34534",
                        ShipmentPhone = null,
                        ShipmentEmail = null,
                        DeliveryPointWeekTime = null,
                        DeliveryPointSaturdayTime = null
                    },
                    ShippingPrice = 10,
                    DeVisuOrderId = null,
                    DeVisuPrice = null,
                    ServiceOrdersToProcess = new List<ServiceOrderToProcess>() {
                        new ServiceOrderToProcess() { ServiceId=399992, OrderId=70049755 },
                        new ServiceOrderToProcess() { ServiceId=399993, OrderId=70049755 },
                        new ServiceOrderToProcess() { ServiceId=399994, OrderId=70049756 },
                        new ServiceOrderToProcess() { ServiceId=399995, OrderId=70049756 },
                        new ServiceOrderToProcess() { ServiceId=399996, OrderId=70049757 },
                        new ServiceOrderToProcess() { ServiceId=399997, OrderId=70049757 },
                    },
                    OrdersInserted = new List<int>() { 70049755, 70049755, 70049756, 70049756, 70049757, 70049757, 70049755 },
                    SendMail = true,
                    OrderDate = DateTime.Now,
                    Total = 129,
                    IsFirstOrder = true,
                    MainOrderId = 70049755,
                    MainServiceId = 399992,
                    OrderItems = null
                },
                ShippingPrice =10,
                DeVisuOrderId =null,
                DeVisuPrice =null
            };

        }*/



        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Test_GetSubjectLegalTypeID_NULL_OBJECT()
        {
            bl.GetSubjectLegalTypeID(null);
        }

        [TestMethod]
        public void Test_GetSubjectLegalTypeID_NULL_DATA()
        {
            SubjectLegalTypeRequest request = new SubjectLegalTypeRequest("IT", null, null, "IT12345678901", null, "IT12345678901");
            Aruba.Business.ReadModel.Enums.SubjectLegalType response = bl.GetSubjectLegalTypeID(request);
            Assert.AreEqual(Aruba.Business.ReadModel.Enums.SubjectLegalType.Unknown, response);
        }

        [TestMethod]
        public void Test_GetSubjectLegalTypeID_STRINGEMPTY_DATA()
        {

            SubjectLegalTypeRequest request = new SubjectLegalTypeRequest(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
            Aruba.Business.ReadModel.Enums.SubjectLegalType response = bl.GetSubjectLegalTypeID(request);
            Assert.AreEqual(Aruba.Business.ReadModel.Enums.SubjectLegalType.Unknown, response);
        }

        [TestMethod]
        public void Test_GetSubjectLegalTypeID_RETURN_Unknown_WITH_ONLY_STATE_IT()
        {
            SubjectLegalTypeRequest request = new SubjectLegalTypeRequest(
                "IT",
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty);

            Aruba.Business.ReadModel.Enums.SubjectLegalType response = bl.GetSubjectLegalTypeID(request);
            Assert.AreEqual(Aruba.Business.ReadModel.Enums.SubjectLegalType.Unknown, response);
        }

        [TestMethod]
        public void Test_GetSubjectLegalTypeID_INCORRECT_CF()
        {
            SubjectLegalTypeRequest request = new SubjectLegalTypeRequest(
                "IT",
                "test",
                "test",
                string.Empty,
                "test",
                string.Empty);
            Aruba.Business.ReadModel.Enums.SubjectLegalType response = bl.GetSubjectLegalTypeID(request);
            Assert.AreEqual(Aruba.Business.ReadModel.Enums.SubjectLegalType.Unknown, response);
        }

        [TestMethod]
        public void Test_GetSubjectLegalTypeID_INDIVIDUAL()
        {
            SubjectLegalTypeRequest request = new SubjectLegalTypeRequest(
                "IT",
                "test",
                "test",
                string.Empty,
                "0123456789123456",
                string.Empty);

            Aruba.Business.ReadModel.Enums.SubjectLegalType response = bl.GetSubjectLegalTypeID(request);

            Assert.AreEqual(Aruba.Business.ReadModel.Enums.SubjectLegalType.Individual, response);
        }

        [TestMethod]
        public void Test_GetSubjectLegalTypeID_INDIVIDUALBUSINESS()
        {
            SubjectLegalTypeRequest request = new SubjectLegalTypeRequest(
                "IT",
                "test",
                "test",
                "test",
                "0123456789123456",
                "test");

            Aruba.Business.ReadModel.Enums.SubjectLegalType response = bl.GetSubjectLegalTypeID(request);

            Assert.AreEqual(SubjectLegalType.IndividualBusiness, response);
        }

        [TestMethod]
        public void Test_GetSubjectLegalTypeID_COMPANY_NO_IT()
        {
            SubjectLegalTypeRequest request = new SubjectLegalTypeRequest(
                "ES",
                null,
                "test",
                "test",
                null,
                "test");

            Aruba.Business.ReadModel.Enums.SubjectLegalType response = bl.GetSubjectLegalTypeID(request);

            Assert.AreEqual(SubjectLegalType.Company_Business, response);
        }


        [TestMethod]
        public void Test_GetSubjectLegalTypeID_COMPANY_IT()
        {
            SubjectLegalTypeRequest request = new SubjectLegalTypeRequest(
                "IT",
                null,
                null,
                "test",
                null,
                "test");

            Aruba.Business.ReadModel.Enums.SubjectLegalType response = bl.GetSubjectLegalTypeID(request);

            Assert.AreEqual(Aruba.Business.ReadModel.Enums.SubjectLegalType.Company_Business, response);

            request = new SubjectLegalTypeRequest(
               "IT",
               null,
               null,
               "test",
               "01234567891",
               "test");

            response = bl.GetSubjectLegalTypeID(request);

            Assert.AreEqual(Aruba.Business.ReadModel.Enums.SubjectLegalType.Company_Business, response);

        }

        [TestMethod]
        public void Test_GetSubjectLegalTypeID_INDIVIDUAL_IT_CORRECT()
        {
            SubjectLegalTypeRequest request = new SubjectLegalTypeRequest(
               "IT",
               "ANDREA",
               "PISANELLI",
               null,
               "PSNNDR88M21E205F",
               null);

            Aruba.Business.ReadModel.Enums.SubjectLegalType response = bl.GetSubjectLegalTypeID(request);

            Assert.AreEqual(Aruba.Business.ReadModel.Enums.SubjectLegalType.Company_Business, response);

        }

        [TestMethod]
        public void Test_GetSubjectLegalTypeID_COMPANY_IT_CORRECT()
        {
            SubjectLegalTypeRequest request = new SubjectLegalTypeRequest(
                "IT",
                null,
                null,
                "test",
                null,
                "IT28989694154");

            Aruba.Business.ReadModel.Enums.SubjectLegalType response = bl.GetSubjectLegalTypeID(request);

            Assert.AreEqual(Aruba.Business.ReadModel.Enums.SubjectLegalType.Company_Business, response);

            request = new SubjectLegalTypeRequest(
               "IT",
               null,
               null,
               "test",
               "IT28989694154",
               "IT28989694154");

            response = bl.GetSubjectLegalTypeID(request);

            Assert.AreEqual(Aruba.Business.ReadModel.Enums.SubjectLegalType.Company_Business, response);

        }
        [TestMethod]
        public void TestWFActivateOrder()
        {
            ESecurityOrder eSecurityOrderParam = null;

            try
            {
                eSecurityOrderParam = Newtonsoft.Json.JsonConvert.DeserializeObject<ESecurityOrder>("{\"AnagraphicData\":{\"Anagrafica\":{\"Abi\":null,\"Cab\":null,\"Cap\":\"21100\",\"Cell\":\"+39876987868\",\"CodCliente\":null,\"CodClienteDominiAruba\":null,\"CodFisPi\":null,\"CodiceAnagrafico\":0,\"CodiceFiscale\":\"SPDTST78E04F205U\",\"CodicePasspartout\":null,\"CognomeRs\":\"PROVACONV\",\"Comune\":\"Venezia\",\"ContoCorrente\":null,\"Email\":\"g.decarli@fastcode.it\",\"Fax\":null,\"FlagAzPr\":false,\"FlagRivenditore\":null,\"IDAnagrafica\":8251645,\"Importato\":0,\"Indirizzo\":\"via varese, 1\",\"Nome\":\"TESTA\",\"NomeBanca\":null,\"Note\":null,\"NumeroDocumento\":null,\"PartitaIva\":\"\",\"Password\":null,\"PasswordDominiAruba\":null,\"Provincia\":\"VE\",\"Realm\":null,\"Stato\":\"IT\",\"Telefono\":\"+39876987868\",\"TipoDocumento\":null,\"UserName\":null,\"UserPass\":null,\"IDTipoUtenteAnagrafica\":1},\"DatiAggiuntivi\":{\"IDAnagraficaDatiAggiuntivi\":451525,\"IDAnagrafica\":8306840,\"DataNascita\":\"1900-01-01T00:00:00\",\"ComuneNascita\":\"\",\"ProvinciaNascita\":\"\",\"IDAnagraficaDocumenti\":0,\"NumeroDocumento\":\"\",\"EnteRilascioDocumento\":\"\",\"DataRilascioDocumento\":\"1800-01-01T00:00:00\",\"Email\":\"\",\"EmailCertificata\":\"\",\"StatoNascita\":\"\",\"Skype\":\"\",\"Facebook\":\"\",\"Twitter\":\"\",\"Sesso\":null,\"Cognome\":\"\",\"CommLanguage\":\"it\",\"FlagEsenteIva\":null,\"FlagPivaNonDisponibile\":null}},\"SubConservationOrder\":null,\"SpidOrder\":{\"SpidIdentityId\":4,\"IdentityRecognitionSelectedCode\":null,\"ShipmentDetail\":null,\"IsAutoRenew\":true,\"RootProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"OrderItems\":[{\"IsRoot\":false,\"ProductCode\":\"SPID_OTP_DISPLAY\",\"Quantity\":1,\"Duration\":2,\"PricingType\":3,\"Renew_ServiceID\":604650,\"Renew_ExpMonths\":0}],\"ServiceId\":604648,\"PricingType\":3,\"ConventionCode\":\"CNSCNG25\"},\"SkipNotification\":null,\"UseImportTemplateForNotification\":null,\"VoucherCode\":null}");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            var messageBrokerRequest = GetMessageBrokerRequest(eSecurityOrderParam);

            var oPProcessSpidOrders = new WFProcessSpidOrders(messageBrokerRequest);
            oPProcessSpidOrders.Run();

            var mbr = new MessageBrokerResponse()
            {
                IsAsync = oPProcessSpidOrders.IsAsync,
                MessageId = (oPProcessSpidOrders.Message ?? new MessageBrokerRequest()).MessageId,
                Error = oPProcessSpidOrders.Error,
                Success = oPProcessSpidOrders.IsSuccess,
                ResultValue = oPProcessSpidOrders.GetResultJson()
            };

            // Test result            
            Assert.IsTrue(mbr.Success, "Workflow not success: {0}", mbr.Error.GetDescription());
        }

        [TestMethod]
        public void WFSaveOrderESecurity_SenderOK()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(new Aruba.Business.DTO.ESecurityOrder
            {
                AnagraphicData = new AnagraficaExtended()
                {
                    Anagrafica = new Aruba.Business.ReadModel.Anagrafica()
                    {
                        Abi = null,
                        Cab = null,
                        Cap = "11212",
                        Cell = "+393331234321",
                        CodCliente = null,
                        CodClienteDominiAruba = "",
                        CodFisPi = null,
                        CodiceAnagrafico = 43,
                        CodiceFiscale = "DRFDFK80A01A089J",
                        CodicePasspartout = null,
                        CognomeRs = "dario fake DI",
                        Comune = "Bitetto",
                        ContoCorrente = null,
                        Email = "dario.brunello@consultant.aruba.it",
                        Fax = "",
                        FlagAzPr = true,
                        FlagRivenditore = null,
                        IDAnagrafica = 10855652,
                        Importato = 0,
                        Indirizzo = "via dario fake SNC SNC 11",
                        Nome = "",
                        NomeBanca = null,
                        Note = null,
                        NumeroDocumento = null,
                        PartitaIva = "20718292103",
                        Password = null,
                        PasswordDominiAruba = null,
                        Provincia = "BA",
                        Realm = null,
                        Stato = "IT",
                        Telefono = "+393331234321",
                        TipoDocumento = null,
                        UserName = null,
                        UserPass = null,
                        IDTipoUtenteAnagrafica = 4,
                        CommLanguage = null ,
                    },
                    DatiAggiuntivi = new Aruba.Business.ReadModel.AnagraficaDatiAggiuntivi()
                    {
                        IDAnagraficaDatiAggiuntivi = 821713,
                        IDAnagrafica = 10855652,
                        DataNascita = DateTime.MinValue,
                        ComuneNascita = "",
                        ProvinciaNascita = "",
                        IDAnagraficaDocumenti = 1,
                        NumeroDocumento = "",
                        EnteRilascioDocumento = "",
                        DataRilascioDocumento = DateTime.MinValue,
                        Email = "",
                        EmailCertificata = "",
                        StatoNascita = "",
                        Skype = "",
                        Facebook = "",
                        Twitter = "",
                        Sesso = null,
                        Cognome = "",
                        CommLanguage = "it",
                        FlagEsenteIva = null,
                        FlagPivaNonDisponibile = null
                    }
                },
                CustomerInvoiceIdentity = new Aruba.Business.DTO.CustomerInvoiceIdentity() { 
                    InvoicePec = null, SdiCode = null, 
                    CustomerType = InvoiceCustomerType.IndividualBusiness 
                },
                SelectedPayment = new SelectedPaymentType()
                {
                    PaymentTypeCode = null,
                    PaymentTypeSubCode = null,
                    UseAutoRenew = false
                },
                SpidOrder = new Aruba.Business.DTO.SpidOrder()
                {
                    ShipmentDetail = null,
                    SpidIdentityId = null,
                    IsAutoRenew = null,
                    ConventionCode = null,
                    RootProductCode = "SPID_IDENTITY_INDIVIDUAL",
                    ServiceId = null,
                    IsIdentityRenew = true,                    
                    PricingType = Aruba.Business.ReadModel.Enums.PricingType.FirstPurchase,
                    IdentityRecognitionSelectedCode = "SPID_IDENTIFICATION_TS_CNS",                  
                    OrderItems = new List<ESecurityOrderItem>()
                    {
                        new ESecurityOrderItem()
                        {
                            IsRoot = true,
                            ProductCode = "SPID_IDENTITY_INDIVIDUAL",
                            Quantity = 1,
                            Duration = 1,
                            PricingType = Aruba.Business.ReadModel.Enums.PricingType.FirstPurchase,
                            Renew_ServiceID = null,
                            Renew_ExpMonths = null

                        },
                        new ESecurityOrderItem()
                        {
                            IsRoot = false,
                            ProductCode = "SPID_OTP_MOBILE",
                            Quantity = 1,
                            Duration = 1,
                            PricingType = Aruba.Business.ReadModel.Enums.PricingType.FirstPurchase,
                            Renew_ServiceID = null,
                            Renew_ExpMonths = null

                        },
                        new ESecurityOrderItem()
                        {
                            IsRoot = false,
                            ProductCode = "SPID_IDENTIFICATION_TS_CNS",
                            Quantity = 1,
                            Duration = 0,
                            PricingType = Aruba.Business.ReadModel.Enums.PricingType.Activation,
                            Renew_ServiceID = null,
                            Renew_ExpMonths = null

                        }
                    },
                },
                SubConservationOrder = null,
                UseImportTemplateForNotification = null,
                VoucherCode = null,
                IsPaidByThirdParty = false,
                SetOrderProccessed = false,
                SkipNotification = null,
                SubAccount = null,

            });
            messageBrokerRequest.UserContext = GetUserContext(ConfigurationManager.AppSettings.Get("DefaultCompanyCode"), "10777627@aruba.it");
            //messageBrokerRequest.UserContext = new Aruba.Interfaces.Common.UserContext()
            //{

            //    UserID = 10057973,
            //    UserName = "10777627@aruba.it",
            //    UserStatus = 1,
            //    Provider = null,
            //    ProviderLogin = null,
            //    SubjectID = 1,
            //    SubjectCode = "ARUBA",
            //    SubjectTypeID = 2,
            //    //SubjectType = Aruba.Interfaces.Common.SubjectType.Company,
            //    SubjectStatusID = 1,
            //    CompanyID = 1,
            //    CompanyCode = "ARUBA",
            //    CompanyTypeID = 2,
            //    //CompanyType = Aruba.Interfaces.Common.SubjectType.Company,
            //    CompanyStatusID = 1,
            //    CompanyCompatibilityLevelId = 2,
            //    //CompanyCompatibilityLevel = Aruba.Interfaces.Common.enCompatibilityLevel.OldArch,
            //    CompanyCerberoCompanyId = 1,
            //    ParentCompanyBrandID = 0,
            //    ParentCompanyBrandCode = "PLATFORM",
            //    IDAnagraficaTechnorail = 0, //null, tolgo il null default perché non trova info su CS
            //    IDLoginTechnorail = 0, //null, tolgo il null default perché non trova info su CS
            //    UseCache = false

            //};
            messageBrokerRequest.IsAsync = true;
            var workflow = new WFSaveOrderESecurity(messageBrokerRequest);
            
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}

