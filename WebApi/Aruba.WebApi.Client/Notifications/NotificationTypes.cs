using System;

namespace Aruba.WebApi.Client.Notifications
{
    /// <summary>
    /// NotificationTypes Codes.
    /// See <a href="http://newoperatorarea.aruba.it/#/notificationsV2/notificationTypes">here</a>.
    /// </summary>
    public sealed class NotificationTypes
    {
        //Notification Types

        // ESECURITY - SUB-CONSERVATION
        public static readonly NotificationTypes AutoRenewRepricing37 = new NotificationTypes("AutoRenew-Repricing-37");

        public static readonly NotificationTypes AuthorizationRequestMS365 = new NotificationTypes("AuthorizationRequestMS365");
        public static readonly NotificationTypes Quadrature_InvioAllegato = new NotificationTypes("Quadrature_InvioAllegato");
        public static readonly NotificationTypes Custom = new NotificationTypes("Custom");
        public static readonly NotificationTypes ConfPrimoOrdine = new NotificationTypes("ConfPrimoOrdine");
        public static readonly NotificationTypes ConfRinnovoOrdine = new NotificationTypes("ConfRinnovoOrdine");
        public static readonly NotificationTypes CancellazioneACSC = new NotificationTypes("CancellazioneACSC");
        public static readonly NotificationTypes AnnullamentoAutoSDC = new NotificationTypes("AnnullamentoAutoSDC");
        public static readonly NotificationTypes SollecitoPagSDC = new NotificationTypes("SollecitoPagSDC");
        public static readonly NotificationTypes AvvisoScadutoSD = new NotificationTypes("AvvisoScadutoSD");
        public static readonly NotificationTypes AvvisoDisattivatoSD = new NotificationTypes("AvvisoDisattivatoSD");
        public static readonly NotificationTypes AvvisoScadenzaSD1 = new NotificationTypes("AvvisoScadenzaSD1");
        public static readonly NotificationTypes AvvisoScadenzaSD2 = new NotificationTypes("AvvisoScadenzaSD2");
        public static readonly NotificationTypes AvvisoScadenzaAcqSD1 = new NotificationTypes("AvvisoScadenzaAcqSD1");
        public static readonly NotificationTypes AvvisoScadenzaAcqSD2 = new NotificationTypes("AvvisoScadenzaAcqSD2");
        public static readonly NotificationTypes AvvisoScadenzaHOUSING1 = new NotificationTypes("AvvisoScadenzaHOUSING1");
        public static readonly NotificationTypes AvvisoScadenzaHOUSING2 = new NotificationTypes("AvvisoScadenzaHOUSING2");
        public static readonly NotificationTypes SollecitoPag = new NotificationTypes("SollecitoPag");
        public static readonly NotificationTypes SollecitoAtt = new NotificationTypes("SollecitoAtt");
        public static readonly NotificationTypes SollecitoDoc = new NotificationTypes("SollecitoDoc");
        public static readonly NotificationTypes CancellazioneAC = new NotificationTypes("CancellazioneAC");
        public static readonly NotificationTypes AnnullamentoAuto = new NotificationTypes("AnnullamentoAuto");
        public static readonly NotificationTypes ConfOrdineRinnovoUpgrade = new NotificationTypes("ConfOrdineRinnovoUpgrade");
        public static readonly NotificationTypes AvvisoScadenza1 = new NotificationTypes("AvvisoScadenza1");
        public static readonly NotificationTypes AvvisoScadenza2 = new NotificationTypes("AvvisoScadenza2");
        public static readonly NotificationTypes AvvisoScadenza3 = new NotificationTypes("AvvisoScadenza3");
        public static readonly NotificationTypes AvvisoScadenza1Pec = new NotificationTypes("AvvisoScadenza1Pec");
        public static readonly NotificationTypes AvvisoScadenza2Pec = new NotificationTypes("AvvisoScadenza2Pec");
        public static readonly NotificationTypes AvvisoScadenza3Pec = new NotificationTypes("AvvisoScadenza3Pec");
        public static readonly NotificationTypes ServizioScadutoDisabilitatoPec = new NotificationTypes("ServizioScadutoDisabilitatoPec");
        public static readonly NotificationTypes CancellazioneContenuti = new NotificationTypes("CancellazioneContenuti");
        public static readonly NotificationTypes ServizioScadutoDisabilitato = new NotificationTypes("ServizioScadutoDisabilitato");
        public static readonly NotificationTypes ConfAttivaRinnovoRicarica = new NotificationTypes("ConfAttivaRinnovoRicarica");
        public static readonly NotificationTypes ConfAttivaUpgrade = new NotificationTypes("ConfAttivaUpgrade");
        public static readonly NotificationTypes AvvisoScadenza1Migr = new NotificationTypes("AvvisoScadenza1Migr");
        public static readonly NotificationTypes AvvisoScadenza2Migr = new NotificationTypes("AvvisoScadenza2Migr");
        public static readonly NotificationTypes AvvisoScadenza3Migr = new NotificationTypes("AvvisoScadenza3Migr");
        public static readonly NotificationTypes ServizioScadutoDisabilitatoMigr = new NotificationTypes("ServizioScadutoDisabilitatoMigr");
        public static readonly NotificationTypes ConfAttivazione = new NotificationTypes("ConfAttivazione");
        public static readonly NotificationTypes ConfAttivazioneMinore = new NotificationTypes("ConfAttivazioneMinore");
        public static readonly NotificationTypes ConfOrdineOTP = new NotificationTypes("ConfOrdineOTP");
        public static readonly NotificationTypes ConfOrdineOTPImport = new NotificationTypes("ConfOrdineOTPImport");
        public static readonly NotificationTypes ConfAttivaDeVisu = new NotificationTypes("ConfAttivaDeVisu");
        public static readonly NotificationTypes ConfOrdineDeVisu = new NotificationTypes("ConfOrdineDeVisu");
        public static readonly NotificationTypes OTPSpedito = new NotificationTypes("OTPSpedito");
        public static readonly NotificationTypes ErrorUpdateAnagrafica = new NotificationTypes("ErrorUpdateAnagrafica");
        public static readonly NotificationTypes SollecitoPagRinnovoUpgrade = new NotificationTypes("SollecitoPagRinnovoUpgrade");
        public static readonly NotificationTypes ConfOrdineImport = new NotificationTypes("ConfOrdineImport");
        public static readonly NotificationTypes ProduzioneOrd = new NotificationTypes("ProduzioneOrd");
        public static readonly NotificationTypes ConfSpedizioneMBE = new NotificationTypes("ConfSpedizioneMBE");
        public static readonly NotificationTypes ConfSpedizione = new NotificationTypes("ConfSpedizione");
        public static readonly NotificationTypes SpedImminente = new NotificationTypes("SpedImminente");
        public static readonly NotificationTypes MBESollecitoRitiro = new NotificationTypes("MBESollecitoRitiro");
        public static readonly NotificationTypes MBEInvio = new NotificationTypes("MBEInvio");
        public static readonly NotificationTypes ConfRitiroInServerFarm = new NotificationTypes("ConfRitiroInServerFarm");
        public static readonly NotificationTypes MaxRetryDVO = new NotificationTypes("MaxRetryDVO");
        public static readonly NotificationTypes ErrataDoc = new NotificationTypes("ErrataDoc");
        public static readonly NotificationTypes ConfPrimoOrdineNoPag = new NotificationTypes("ConfPrimoOrdineNoPag");
        public static readonly NotificationTypes RichiestaDoc = new NotificationTypes("RichiestaDoc");
        public static readonly NotificationTypes ConfRinnCert = new NotificationTypes("ConfRinnCert");
        public static readonly NotificationTypes ModificaIndSped = new NotificationTypes("ModificaIndSped");
        public static readonly NotificationTypes RiconoscOnlineCompletato = new NotificationTypes("RiconoscOnlineCompletato");
        public static readonly NotificationTypes RiconoscOnline = new NotificationTypes("RiconoscOnline"); //RE = Riconoscimento Elettronico
        public static readonly NotificationTypes SollecitoValidazioneKitCollegio = new NotificationTypes("SollecitoValidazioneKitCollegio");
        public static readonly NotificationTypes ConfSpedizioneMBEEmissioneCms = new NotificationTypes("ConfSpedizioneMBEEmissioneCms");
        public static readonly NotificationTypes ConfSpedizioneEmissioneCms = new NotificationTypes("ConfSpedizioneEmissioneCms");
        public static readonly NotificationTypes SollecitoAttEmissioneCms = new NotificationTypes("SollecitoAttEmissioneCms");

        public static readonly NotificationTypes VoucherReportBulkGeneration = new NotificationTypes("VOUCHER_REPORT_BULK_GENERATION");
        public static readonly NotificationTypes SurveyMancatoRinnovoSD = new NotificationTypes("SurveyMancatoRinnovoSD");

        //MYDATACENTER
        public static readonly NotificationTypes ConfPrimoOrdineMYDC = new NotificationTypes("ConfPrimoOrdineMYDC");
        public static readonly NotificationTypes ConfRinnovoOrdineMYDC = new NotificationTypes("ConfRinnovoOrdineMYDC");
        public static readonly NotificationTypes ConfUpgradeOrdineMYDC = new NotificationTypes("ConfUpgradeOrdineMYDC");
        public static readonly NotificationTypes AttivazioneMultiordineMYDC = new NotificationTypes("AttivazioneMultiOrdineMYDC");
        public static readonly NotificationTypes PasswordMultiordineMYDC = new NotificationTypes("PasswordMultiOrdineMYDC");
        public static readonly NotificationTypes ConfAttOrdineUpgradeMYDC = new NotificationTypes("ConfAttOrdineUpgradeMYDC");

        //CLOUDDCS (CMP)
        public static readonly NotificationTypes AvvisoScadenzaServizio1 = new NotificationTypes("AvvisoScadenzaServizio1");
        public static readonly NotificationTypes AvvisoScadenzaServizio2 = new NotificationTypes("AvvisoScadenzaServizio2");
        public static readonly NotificationTypes AvvisoDisattivazioneServizio = new NotificationTypes("AvvisoDisattivazioneServizio");
        public static readonly NotificationTypes AvvisoServizioScaduto = new NotificationTypes("AvvisoServizioScaduto");
        public static readonly NotificationTypes SurveyMancatoRinnovoServizio = new NotificationTypes("SurveyMancatoRinnovoServizio");

        //SSL
        public static readonly NotificationTypes SSLReportRenewBulk = new NotificationTypes("SSLReportRenewBulk");
        public static readonly NotificationTypes SSLReportInstallationBulk = new NotificationTypes("SSLReportInstallationBulk");

        //COMMERCIAL CONTRACTS
        public static readonly NotificationTypes CommercialContractsCancelRenewCustomer = new NotificationTypes("CommercialContractsCancelRenewCustomer");
        public static readonly NotificationTypes CommercialContractsCancelRenewSeller = new NotificationTypes("CommercialContractsCancelRenewSeller");

        // CLOUD ABUSI
        public static readonly NotificationTypes AbusiReportGeneraleMensile = new NotificationTypes("AbusiReportGeneraleMensile");
        public static readonly NotificationTypes AbusiReportOperatoriMensile = new NotificationTypes("AbusiReportOperatoriMensile");
        public static readonly NotificationTypes AbusiReportDaChiudereMensile = new NotificationTypes("AbusiReportDaChiudereMensile");
        // CLOUD ABUSI

        public static readonly NotificationTypes SuspendedOrdersCloudReport = new NotificationTypes("SuspendedOrdersCloudReport");

        //CLOUD
        public static readonly NotificationTypes ConfOrdineRicarica = new NotificationTypes("ConfOrdineRicarica");
        public static readonly NotificationTypes UserActivation = new NotificationTypes("UserActivation");
        public static readonly NotificationTypes ResellerActivation = new NotificationTypes("ResellerActivation");
        public static readonly NotificationTypes PasswordReset = new NotificationTypes("PasswordReset");
        public static readonly NotificationTypes ConfOrdineRicaricaPagato = new NotificationTypes("ConfOrdineRicaricaPagato");
        public static readonly NotificationTypes OrderCancellation = new NotificationTypes("OrderCancellation");
        public static readonly NotificationTypes OrderExpired = new NotificationTypes("OrderExpired");
        public static readonly NotificationTypes SendVoucher = new NotificationTypes("SendVoucher");
        public static readonly NotificationTypes CreditLimitAlert = new NotificationTypes("CreditLimitAlert");
        public static readonly NotificationTypes CreditLimitExausted = new NotificationTypes("CreditLimitExausted");
        public static readonly NotificationTypes CouponAlreadySent = new NotificationTypes("CouponAlreadySent");
        public static readonly NotificationTypes CouponAlreadyExistingOrder = new NotificationTypes("CouponAlreadyExistingOrder");
        public static readonly NotificationTypes AutoRechargeFailure = new NotificationTypes("AutoRechargeFailure");
        public static readonly NotificationTypes AutoRechargeFailureCustomerCare = new NotificationTypes("AutoRechargeFailureCustomerCare");
        public static readonly NotificationTypes SetCloudAutoRechargeOK = new NotificationTypes("SetCloudAutoRechargeOK");
        public static readonly NotificationTypes SetCloudAutoRechargeKO = new NotificationTypes("SetCloudAutoRechargeKO");
        public static readonly NotificationTypes CreditLimitAlertAutorecharge = new NotificationTypes("CreditLimitAlertAutorecharge");
        public static readonly NotificationTypes PaymentDeviceExpired = new NotificationTypes("PaymentDeviceExpired");
        public static readonly NotificationTypes CreditExhaustion = new NotificationTypes("CreditExhaustion");
        public static readonly NotificationTypes CreditRechargeReminder = new NotificationTypes("CreditRechargeReminder");
        public static readonly NotificationTypes ViesDailyReport = new NotificationTypes("ViesDailyReport");
        public static readonly NotificationTypes DeactivationAutorecharge = new NotificationTypes("DeactivationAutorecharge");
        public static readonly NotificationTypes DeactivatedAutorechargeReminder1 = new NotificationTypes("DeactivatedAutorechargeReminder1");
        public static readonly NotificationTypes DeactivatedAutorechargeReminder2 = new NotificationTypes("DeactivatedAutorechargeReminder2");

        //COMMERCIAL CONTRACT
        public static readonly NotificationTypes SendLoginCC = new NotificationTypes("SendLoginCC");
        public static readonly NotificationTypes CommercialContractConfirmed = new NotificationTypes("CommercialContractConfirmed");
        public static readonly NotificationTypes CommercialContractValidated = new NotificationTypes("CommercialContractValidated");
        public static readonly NotificationTypes CommercialContractEvaded = new NotificationTypes("CommercialContractEvaded");
        public static readonly NotificationTypes ConfOrdineRinnovo = new NotificationTypes("ConfOrdineRinnovo");
        public static readonly NotificationTypes ConfUpgradeOrdine = new NotificationTypes("ConfUpgradeOrdine");
        public static readonly NotificationTypes ConfPrimoUpgradeOrdine = new NotificationTypes("ConfPrimoUpgradeOrdine");
        public static readonly NotificationTypes ConfAttivazioneContratto = new NotificationTypes("ConfAttivazioneContratto");
        public static readonly NotificationTypes CommercialContractsAutoRenewExpirationInternal = new NotificationTypes("CommercialContractsAutoRenewExpirationInternal");
        public static readonly NotificationTypes CommercialContractsAutoRenewExpirationSummary = new NotificationTypes("CommercialContractsAutoRenewExpirationSummary");
        public static readonly NotificationTypes CommercialContractsExpirationInternal = new NotificationTypes("CommercialContractsExpirationInternal");
        public static readonly NotificationTypes CommercialContractsExpirationCustomer = new NotificationTypes("CommercialContractsExpirationCustomer");
        public static readonly NotificationTypes CommercialContractsRenewNotificationInternal = new NotificationTypes("CommercialContractsRenewNotificationInternal");
        public static readonly NotificationTypes CommercialContractsRenewNotificationCustomer = new NotificationTypes("CommercialContractsRenewNotificationCustomer");
        public static readonly NotificationTypes CommercialContractsExpiringCustomer_ServToDisable = new NotificationTypes("CommercialContractsExpiringCustomer_ServToDisable");
        public static readonly NotificationTypes CommercialContractsExpiredCustomer_ServToDisable = new NotificationTypes("CommercialContractsExpiredCustomer_ServToDisable");
        public static readonly NotificationTypes CommercialContractsExpiredInternal_ServToDisable = new NotificationTypes("CommercialContractsExpiredInternal_ServToDisable");
        public static readonly NotificationTypes CommercialContractsExpiredInternal_ServToDelete = new NotificationTypes("CommercialContractsExpiredInternal_ServToDelete");
        public static readonly NotificationTypes CommercialContractsExpiredInternal_CustToDelete = new NotificationTypes("CommercialContractsExpiredInternal_CustToDelete");
        public static readonly NotificationTypes RettificaEvasionExpDate = new NotificationTypes("RettificaEvasionExpDate");
        public static readonly NotificationTypes CambioListino = new NotificationTypes("CambioListino");

        //DCSERVICE
        public static readonly NotificationTypes CloudBackupActivated = new NotificationTypes("CloudBackupActivated");
        public static readonly NotificationTypes CloudBackupActivatedPassword = new NotificationTypes("CloudBackupActivatedPassword");
        public static readonly NotificationTypes CloudBackupUpgrade = new NotificationTypes("CloudBackupUpgrade");
        public static readonly NotificationTypes CloudBackupAvailableSpaceOverQuote = new NotificationTypes("CloudBackupAvailableSpaceOverQuote");
        public static readonly NotificationTypes CloudBackupAvailableSpaceOverQuoteFull = new NotificationTypes("CloudBackupAvailableSpaceOverQuoteFull");

        //DCSERVICE - VDSOPENSTACK
        public static readonly NotificationTypes ConfAttivazioneVDS = new NotificationTypes("ConfAttivazioneVDS");

        //DCSERVICE - LICENSEPLESK
        public static readonly NotificationTypes AttivaLicenzePleskSD = new NotificationTypes("AttivaLicenzePleskSD");

        //Sistemi_Pagamento
        public static readonly NotificationTypes Pagamento_Annullato_Ok = new NotificationTypes("Pagamento_Annullato_Ok");

        //CONNECTIVITY
        public static readonly NotificationTypes ConnectivitySaveOrderFirstPurchaseADSL = new NotificationTypes("ConnectivitySaveOrderFirstPurchaseADSL");
        public static readonly NotificationTypes ConnectivitySaveOrderFirstPurchaseFiber = new NotificationTypes("ConnectivitySaveOrderFirstPurchaseFiber");
        public static readonly NotificationTypes ConnectivityEnableAutoRecharge = new NotificationTypes("ConnectivityEnableAutoRecharge");
        public static readonly NotificationTypes ConnectivityDisableAutoRecharge = new NotificationTypes("ConnectivityDisableAutoRecharge");
        public static readonly NotificationTypes ConnectivityProvideMigrationCode = new NotificationTypes("ConnectivityProvideMigrationCode");
        public static readonly NotificationTypes RegMetodoPag = new NotificationTypes("RegMetodoPag");
        public static readonly NotificationTypes ModificaMetodoPag = new NotificationTypes("ModificaMetodoPag");
        public static readonly NotificationTypes RimozioneMetodoPagamento = new NotificationTypes("Rimozione_Metodo_Pagamento");

        public static readonly NotificationTypes Avviso_Pagamento_Automatico = new NotificationTypes("Avviso_Pagamento_Automatico");
        public static readonly NotificationTypes SDD_Avviso_Pagamento_Automatico = new NotificationTypes("SDD_Avviso_Pagamento_Automatico");
        public static readonly NotificationTypes AutoPagOK = new NotificationTypes("AutoPagOK");
        public static readonly NotificationTypes Aut_Pag_SDD_KO = new NotificationTypes("Aut_Pag_SDD_KO");
        public static readonly NotificationTypes AutoPagKO_1 = new NotificationTypes("AutoPagKO_1");
        public static readonly NotificationTypes AutoPagKO_2 = new NotificationTypes("AutoPagKO_2");
        public static readonly NotificationTypes AutoPagKO_3 = new NotificationTypes("AutoPagKO_3");
        public static readonly NotificationTypes AutoPagInstallazOK = new NotificationTypes("AutoPagInstallazOK");
        public static readonly NotificationTypes AutoPagInstallazKO = new NotificationTypes("AutoPagInstallazKO");
        public static readonly NotificationTypes AutoPagDissociatoNonAutorizzato = new NotificationTypes("AutoPagDissociatoNonAutorizzato");
        public static readonly NotificationTypes SospensioneLinea_1 = new NotificationTypes("SospensioneLinea_1");
        public static readonly NotificationTypes LineaDismessa = new NotificationTypes("LineaDismessa");
        public static readonly NotificationTypes LineaDismessaRecuperoInsoluto = new NotificationTypes("LineaDismessaRecuperoInsoluto");
        public static readonly NotificationTypes RiattivazioneLinea = new NotificationTypes("RiattivazioneLinea");
        public static readonly NotificationTypes ConfOrdine = new NotificationTypes("ConfOrdine");
        public static readonly NotificationTypes ConfPrimoOrdinePagato = new NotificationTypes("ConfPrimoOrdinePagato");
        public static readonly NotificationTypes Pagamento_Programmato = new NotificationTypes("Pagamento_Programmato");
        public static readonly NotificationTypes Pagamento_Ordine_Reg_Migraz = new NotificationTypes("Pagamento_Ordine_Reg_Migraz");
        public static readonly NotificationTypes Pagamento_Programmato_Migraz = new NotificationTypes("Pagamento_Programmato_Migraz");
        public static readonly NotificationTypes Attivazione_Fallita = new NotificationTypes("Attivazione_Fallita");
        public static readonly NotificationTypes Attivazione_Annullata = new NotificationTypes("Attivazione_Annullata");
        public static readonly NotificationTypes AttivazioneInCorso = new NotificationTypes("AttivazioneInCorso");
        public static readonly NotificationTypes ConfAppuntamentoAttivazione = new NotificationTypes("ConfAppuntamentoAttivazione");
        public static readonly NotificationTypes Conf_Appunt_Migraz = new NotificationTypes("Conf_Appunt_Migraz");
        public static readonly NotificationTypes Conf_Data_Migraz_No_router = new NotificationTypes("Conf_Data_Migraz_No_router");
        public static readonly NotificationTypes ModificaAppuntamentoAttivazione = new NotificationTypes("ModificaAppuntamentoAttivazione");
        public static readonly NotificationTypes InvioInformativaPrivacy = new NotificationTypes("InvioInformativaPrivacy");
        public static readonly NotificationTypes Richiesta_Documento = new NotificationTypes("Richiesta_Documento");
        public static readonly NotificationTypes DocumentoValido = new NotificationTypes("DocumentoValido");
        public static readonly NotificationTypes Documento_Valido_Migrazione = new NotificationTypes("Documento_Valido_Migrazione");
        public static readonly NotificationTypes DocumentoNonValido = new NotificationTypes("DocumentoNonValido");
        public static readonly NotificationTypes NuovaCopertura = new NotificationTypes("NuovaCopertura");
        public static readonly NotificationTypes Nuova_Copertura_FTTC = new NotificationTypes("Nuova_Copertura_FTTC");
        public static readonly NotificationTypes Sosp_Attivaz_B06 = new NotificationTypes("Sosp_Attivaz_B06");
        public static readonly NotificationTypes Sosp_Attivaz_D04 = new NotificationTypes("Sosp_Attivaz_D04");
        public static readonly NotificationTypes Sosp_Attivaz_D05 = new NotificationTypes("Sosp_Attivaz_D05");
        public static readonly NotificationTypes Sosp_Attivaz_D02 = new NotificationTypes("Sosp_Attivaz_D02");
        public static readonly NotificationTypes Sosp_Attivaz_D07 = new NotificationTypes("Sosp_Attivaz_D07");
        public static readonly NotificationTypes Sosp_Attivaz_D03 = new NotificationTypes("Sosp_Attivaz_D03");
        public static readonly NotificationTypes Sosp_Attivaz_D06 = new NotificationTypes("Sosp_Attivaz_D06");
        public static readonly NotificationTypes Sosp_Attivaz_D08 = new NotificationTypes("Sosp_Attivaz_D08");
        public static readonly NotificationTypes Sosp_Attivaz_D09 = new NotificationTypes("Sosp_Attivaz_D09");
        public static readonly NotificationTypes Sosp_Attivaz_D10 = new NotificationTypes("Sosp_Attivaz_D10");
        public static readonly NotificationTypes Sosp_Attivaz_D27 = new NotificationTypes("Sosp_Attivaz_D27");
        public static readonly NotificationTypes Sosp_Attivaz_D11 = new NotificationTypes("Sosp_Attivaz_D11");
        public static readonly NotificationTypes Sosp_Attivaz_C05 = new NotificationTypes("Sosp_Attivaz_C05");
        public static readonly NotificationTypes Sosp_Attivaz_C09 = new NotificationTypes("Sosp_Attivaz_C09");
        public static readonly NotificationTypes Sosp_Attivaz_C10 = new NotificationTypes("Sosp_Attivaz_C10");
        public static readonly NotificationTypes Sosp_Attivaz_C11 = new NotificationTypes("Sosp_Attivaz_C11");
        public static readonly NotificationTypes Sosp_Attivaz_C13 = new NotificationTypes("Sosp_Attivaz_C13");
        public static readonly NotificationTypes Sosp_Attivaz_D25 = new NotificationTypes("Sosp_Attivaz_D25");
        public static readonly NotificationTypes Sosp_Attivaz_D26 = new NotificationTypes("Sosp_Attivaz_D26");
        public static readonly NotificationTypes Sosp_Attivaz_C12 = new NotificationTypes("Sosp_Attivaz_C12");
        public static readonly NotificationTypes Sosp_Attivaz_C32 = new NotificationTypes("Sosp_Attivaz_C32");
        public static readonly NotificationTypes Sosp_Attivaz_C30 = new NotificationTypes("Sosp_Attivaz_C30");
        public static readonly NotificationTypes IPV4_Attivo = new NotificationTypes("IPV4_Attivo");
        public static readonly NotificationTypes IPV4_richiesta_Disattivazione = new NotificationTypes("IPV4_richiesta_Disattivazione");
        public static readonly NotificationTypes IPV4_Disattivato = new NotificationTypes("IPV4_Disattivato");
        public static readonly NotificationTypes Rinnovo_servizio = new NotificationTypes("Rinnovo_servizio");
        public static readonly NotificationTypes Richiesta_Bonus_Internet = new NotificationTypes("Richiesta_Bonus_Internet");
        public static readonly NotificationTypes Richiesta_Bonus_KO = new NotificationTypes("Richiesta_Bonus_KO");
        public static readonly NotificationTypes Sollecito_Verbale_Consegna = new NotificationTypes("Sollecito_Verbale_Consegna");
        public static readonly NotificationTypes Ricezione_Verbale_MISE = new NotificationTypes("Ricezione_Verbale_MISE");
        public static readonly NotificationTypes Fibra_Retention_1 = new NotificationTypes("Fibra_Retention_1");
        public static readonly NotificationTypes Invio_Codice_Sconto = new NotificationTypes("Invio_Codice_Sconto");
        public static readonly NotificationTypes Invio_Voucher_Code = new NotificationTypes("Invio_Voucher_Code");
        public static readonly NotificationTypes Codice_Voucher_Open_fiber = new NotificationTypes("Codice_Voucher_Open_fiber");
        public static readonly NotificationTypes XBoxGamePassCode = new NotificationTypes("XBoxGamePassCode");
        public static readonly NotificationTypes Sollecito_Restituzione_Router = new NotificationTypes("Sollecito_Restituzione_Router");
        public static readonly NotificationTypes Porta_un_amico = new NotificationTypes("Porta_un_amico");
        public static readonly NotificationTypes Attivazione_Cybersecurity_Plus = new NotificationTypes("Attivazione_Cybersecurity_Plus");
        public static readonly NotificationTypes Disattivazione_Cybersecurity_Plus = new NotificationTypes("Disattivazione_Cybersecurity_Plus");
        public static readonly NotificationTypes Attivazione_Assistenza_Casa = new NotificationTypes("Attivazione_Assistenza_Casa");
        public static readonly NotificationTypes Disattivazione_Assistenza_Casa = new NotificationTypes("Disattivazione_Assistenza_Casa");
        public static readonly NotificationTypes Provisioning_Survey = new NotificationTypes("Provisioning_Survey");
        public static readonly NotificationTypes SavedCartLink = new NotificationTypes("SavedCartLink");   

        #region Do Not Modify

        public string NotificationTypeCode { get; private set; }

        private NotificationTypes(string notificationTypeCode)
        {
            NotificationTypeCode = notificationTypeCode;
        }

        public override string ToString()
        {
            return NotificationTypeCode;
        }

        public override bool Equals(object obj)
        {
            NotificationTypes p = obj as NotificationTypes;
            if (ReferenceEquals(null, p))
            {
                return false;
            }
            return p.NotificationTypeCode == NotificationTypeCode;
        }

        public override int GetHashCode()
        {
            return NotificationTypeCode.GetHashCode();
        }

        public static explicit operator NotificationTypes(string n)
        {
            return new NotificationTypes(n);
        }

        public static implicit operator string(NotificationTypes n)
        {
            return n != null ? n.NotificationTypeCode : null;
        }

        public static bool operator ==(NotificationTypes n1, NotificationTypes n2)
        {
            if (ReferenceEquals(null, n1))
                return ReferenceEquals(null, n2);

            return n1.Equals(n2);
        }

        public static bool operator !=(NotificationTypes n1, NotificationTypes n2)
        {
            return !(n1 == n2);
        }

        /// <summary>
        /// Mimics a switch-case statement. For ex:
        /// switch(notificationType) {
        ///     case notificationType1:
        ///     case notificationType2:
        ///         ...
        ///         break;
        /// }
        ///
        /// becomes
        ///
        /// notificationType.Switch(switchConfig =>
        ///     switchConfig
        ///            .CaseWhen(notificationType1,
        ///                     notificationType2)
        ///                 .Do(() => ...));
        /// </summary>
        /// <param name="switchConfiguration">Action to configure switch-case. See example above.</param>
        public void Switch(Action<ISwitchConfiguration<NotificationTypes>> switchConfiguration)
        {
            var switchStatement = new SwitchStatement<NotificationTypes>(this);
            switchConfiguration(switchStatement);
            switchStatement.Evaluate();
        }

        #endregion

        //ACCOUNT
        public static readonly NotificationTypes CustomerRegistration = new NotificationTypes("CustomerRegistration");
        public static readonly NotificationTypes CustomerRegistrationSpidImport = new NotificationTypes("CustomerRegistrationSpidImport");
        public static readonly NotificationTypes CustomerDisconoscimento = new NotificationTypes("Disconoscimento");
        public static readonly NotificationTypes CreateLogin = new NotificationTypes("CreateLogin");

        //EXPIRING SERVICES
        public static readonly NotificationTypes ExpiringServices = new NotificationTypes("ExpiringServices");

        // STOP & GO
        public static readonly NotificationTypes StopGoActivationSms = new NotificationTypes("Pausa_Fibra_in_corso");
        public static readonly NotificationTypes StopGoActivationEmail = new NotificationTypes("Pausa_Fibra_Programmata");
        public static readonly NotificationTypes StopGoPeriodReactivated = new NotificationTypes("Pausa_Fibra_Refresh_12_mesi");
        public static readonly NotificationTypes StopGoFinished = new NotificationTypes("Pausa_Fibra_conclusa");
        //Requests
        public static readonly NotificationTypes InserimentoRichiesta = new NotificationTypes("InserimentoRichiesta");
        public static readonly NotificationTypes AccettazioneRichiestaNuovaEmail = new NotificationTypes("AccettazioneRichiestaNuovaEmail");
        public static readonly NotificationTypes AccettazioneRichiestaVecchiaEmail = new NotificationTypes("AccettazioneRichiestaVecchiaEmail");
        public static readonly NotificationTypes RifiutoRichiesta = new NotificationTypes("RifiutoRichiesta");

        // VOICE
        public static readonly NotificationTypes VoiceRechargeSms = new NotificationTypes("Ricarica_OK");
        public static readonly NotificationTypes VoiceNPProcessVerified = new NotificationTypes("Avvio_Portabilità");
        public static readonly NotificationTypes VoiceMNNPDocumentRejected = new NotificationTypes("Doc_Portabilità_KO");
        public static readonly NotificationTypes VoiceActivated = new NotificationTypes("Numero_Telefono_Attivo");

        // VOLTURE
        public static readonly NotificationTypes RichiestaVoltura = new NotificationTypes("RichiestaVoltura");
        public static readonly NotificationTypes ScadenzaVoltura = new NotificationTypes("ScadenzaVoltura");
        public static readonly NotificationTypes RifiutoVoltura = new NotificationTypes("RifiutoVoltura");
        public static readonly NotificationTypes ErroreVolturaCedente = new NotificationTypes("ErroreVolturaCedente");
        public static readonly NotificationTypes ErroreVolturaCessionario = new NotificationTypes("ErroreVolturaCessionario");
        public static readonly NotificationTypes AnnullamentoVoltura = new NotificationTypes("AnnullamentoVoltura");
        public static readonly NotificationTypes SendOTP = new NotificationTypes("SendOTP");
        public static readonly NotificationTypes ApprovazioneVoltura = new NotificationTypes("ApprovazioneVoltura");

        //SMS
        public static readonly NotificationTypes AvvisoDisattivazione = new NotificationTypes("AvvisoDisattivazione");
        public static readonly NotificationTypes PerditaCredito = new NotificationTypes("PerditaCredito");

        //CA-FC Comunicazione fine contratto e tacito rinnovo
        public static readonly NotificationTypes EndOfContract = new NotificationTypes("Rinnovo_servizio");

        //AGCOM Comunicazione delle condizioni economiche sottoscritte
        public static readonly NotificationTypes RiepilogoCondizioniEconomiche = new NotificationTypes("Riepilogo_condizioni_economiche");
        public static readonly NotificationTypes Delibera_Annuale = new NotificationTypes("Delibera_Annuale");

        //PIRACY SHIELD AGENT
        public static readonly NotificationTypes PSA_ItemListChangeDetected = new NotificationTypes("PSA_ItemListChangeDetected");
        public static readonly NotificationTypes PSA_ItemsBlockRevoked = new NotificationTypes("PSA_ItemsBlockRevoked");
        public static readonly NotificationTypes PSA_ItemsBlockInternalError = new NotificationTypes("PSA_ItemsBlockInternalError");
        public static readonly NotificationTypes PSA_ItemsBlockAgcomError = new NotificationTypes("PSA_ItemsBlockAgcomError");
        // ChangeDataOnlineREM 
        public static readonly NotificationTypes SuccessNewContact = new NotificationTypes("SuccessNewContact");
        public static readonly NotificationTypes SuccessOldContact = new NotificationTypes("SuccessOldContact");
        public static readonly NotificationTypes WaitingIdentification = new NotificationTypes("WaitingIdentification");
        public static readonly NotificationTypes WaitingDocumentation = new NotificationTypes("WaitingDocumentation");
        public static readonly NotificationTypes ProvideNewDocumentation = new NotificationTypes("ProvideNewDocumentation");
        public static readonly NotificationTypes IdentDvoWaiting = new NotificationTypes("IdentDvoWaiting");
    }
}
