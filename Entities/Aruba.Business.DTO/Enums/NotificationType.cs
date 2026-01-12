
namespace Aruba.Business.DTO.Enums
{
    public enum NotificationType
    {
        ServiceExpiration = 1,
        CustomerRegistration = 10,
        PasswordReset = 11,
        UsernameRemind,
        OrderRegistration,
        ContractsExpirationMonthSubtemplate,
        ContractsExpirationContractSubtemplate,
        ContractsExpiration,
        CreateLogin = 30,
        CreateLoginImport = 147,
        // CommercialContractsAutoRenewExpirationInternal = 39, //Moved to v2 as CommercialContractsAutoRenewExpirationInternal
        // CommercialContractsAutoRenewExpirationCustomer = 40, //Removed
        // CommercialContractsExpirationInternal = 41, //Moved to v2 as CommercialContractsExpirationInternal
        // CommercialContractsExpirationCustomer = 42, //Moved to v2 as CommercialContractsExpirationCustomer
        // CommercialContractsExpiredInternal_ServToDisable = 43, // Moved to v2 as CommercialContractsExpiredInternal_ServToDisable
        // CommercialContractsRenewNotificationInternal = 44, //Moved to v2 CommercialContractsRenewNotificationInternal
        // CommercialContractsRenewNotificationCustomer = 45, //Removed 
        CreatedCustomer = 46,
        CreatedAccount = 47,
        CreatedAccountImport = 146,
        CreatedAccountMailbox = 48,
        // CommercialContractsConfirmed = 52, //Moved to V2 as CommercialContractConfirmed
        // CommercialContractsValidated = 53, //Moved to V2 as CommercialContractValidated
        // CommercialContractsEvaded = 54, //Moved to V2 as CommercialContractEvaded
        // CommercialContractsExpiredInternal_ServToDelete = 55, // Moved to v2 CommercialContractsExpiredInternal_ServToDelete
        Cloud_Recharge_Order_Confirmation_Mail = 51,
        Cloud_Recharge_Order_Confirmation_Mail_Renew = 61,
        Cloud_Recharge_Order_Confirmation_Mail_FirstOrder_COUPON = 62,
        Cloud_Recharge_Order_Confirmation_Mail_Renew_COUPON = 63,
        CloudUserActivation = 79,
        CloudUserActivationWithPassword = 80,
        CloudPasswordReset = 81,
        CloudConfirmOrderPaid = 82,
        CloudOrderCancellation = 83,
        CloudOrderExpired = 84,
        CloudSendVoucher = 85,
        CloudResellerActivation = 86,
        CloudCreditLimitAlert = 87,
        CloudCreditLimitExausted = 88,
        CloudSendVoucherTellAFriend = 89,
        CloudSendFriendVoucherTellAFriend = 90,
        CloudSendVoucherAfterFriendRechargeTellAFriend = 91,
        CloudViesDailyReport = 96,
        CloudPasswordResetManageAccess = 97,
        CloudCustomerRegistration = 98,
        //ESecurity_Spid_FirstOrder = 70, //Moved to V2
        //ESecurity_Spid_FirstOrderImport = 148, //Moved to V2
        //ESecurity_Spid_UpsellingOTP = 115, //Moved To V2
        //ESecurity_Spid_UpsellingOTPImport = 149, //Moved to V2
        //ESecurity_Spid_UpsellingDeVisu = 117, //Moved To V2
        //ESecurity_SubConservation_FirstOrder = 72, //OBSOLETE: Moved to V2 (ServiceTypes.Conservazione + NotificationTypes.ConfPrimoOrdine)
        ESecurity_CreatedCustomer = 73,
        //ESecurity_Spid_ActivationLink = 76, //Moved to V2
        //ESecurity_SubConservation_PaymentReminder = 77, //OBSOLETE: Moved to V2 (ServiceTypes.Conservazione + NotificationTypes.SollecitoPag)
        //ESecurity_Spid_PaymentReminder = 78, //Moved to V2
        //ESecurity_Spid_PaymentReminder_Renew_Or_Upselling = 141, //Moved to V2

        //ESecurity_Spid_Anagraphical_Data_Update_Error = 128, //Moved to V2
        //ESecurity_SubConservation_OrderCancel = 92, //OBSOLETE: Moved to V2 (ServiceTypes.Conservazione + NotificationTypes.CancellazioneAC)
        //ESecurity_SubConservation_ScheduledOrderCancel = 93, //OBSOLETE: Moved to V2 (ServiceTypes.Conservazione + NotificationTypes.AnnullamentoAuto)
        //ESecurity_Spid_OrderCancel = 94, //Moved to V2
        //ESecurity_Spid_ScheduledOrderCancel = 95, //Moved to V2
        //ESecurity_Spid_DeVisu_Activation = 116, //Moved to V2
        //ESecurity_Spid_OTP_Delivered = 118, //Moved To V2
        SMS_Order_Saved_New_Profile_Client = 56,
        SMS_Order_Saved_Recharge_Client = 57,
        SMS_Order_Saved_Recharge_Retailer = 58,
        SMS_Send_Expiration_Alert = 64,
        SMS_Send_Activation_Code = 65,
        SMS_Send_Activation_Code_Reminder = 66,
        Internal_Payment_Notification = 67,
        CreatedAccountSms = 68,
        SMS_Send_Expired_Alert = 69,

        SMS_Activated_Autorecharge = 132,
        SMS_End_Migration = 133,
        SMS_Recharge_Reminder = 136,
        SMS_Documents_Request = 137,
        SMS_PaidOrderCancellation = 139,
        SMS_CheckMobytProfilesStatus = 155,

        Office365_Order_Saved = 24,
        Office365_Activation = 25,
        Office365_FirstPurchaseOrder = 99,
        Office365_RenewOrder = 100,
        Office365_UpgradeOrder = 101,
        Office365_Upgraded = 102,
        Office365_Suspended = 103,
        Office365_Reactivated = 104,

        SslCertificate_Mail_Installed = 105,
        SslCertificate_Mail_GeneratingErrorBlackList = 106,
        SslCertificate_Mail_Uninstalled = 107,
        SslCertificate_Mail_Revoked = 108,

        Office365_Expiring15Days = 109,
        Office365_Expiring7Days = 110,
        Office365_Expiring2Days = 111,
        Office365_Expired = 112,
        Unpaid_Order = 113,

        CloudCouponTryAndBuyAlreadySent = 119,
        CloudCouponTryAndBuyExistingOrder = 120,
        Office365_DnsConfiguration = 114,

        Office365_ChangePassword = 121,
        Office365_ActivatingError = 122,
        Office365_DnsConfiguration_Reminder = 123,
        CreatedCustomerCloud = 125,
        SslCertificate_Mail_Installed_Multi_Domain = 126,
        SslCertificate_Mail_Uninstalled_Multi_Domain = 127,
        SslCertificate_Mail_Renewed_Installed = 140,
        CloudAutoRechargeFailure = 129,
        SetCloudAutoRechargeFailure = 130,
        SetCloudAutoRechargeSuccess = 131,
        CloudAutoRechargeFailureCustomerCare = 134,
        CloudCreditLimitAlertWithAutoRecharge = 135,
        SMS_Deactivated_Autorecharge = 142,
        AccountRegistrationGDPRMail = 143,

        CommercialContractOceanoTechnorailOrdersSendingFailure = 144,


        CloudDeviceExpire = 145,

        DcService_AutoRenew_Set_OK = 150,
        DcService_AutoRenew_Set_KO = 151,
        DcService_AutoRenew_Make_KO = 152,
        DcService_DeviceExpire = 153,
        DcService_AutoRenew_UnSet_OK = 154,
        DcService_AutoRenew_NextAutoRenew_Reminder = 156,
        SMS_Trendoo_Send_Admin_Sms_Alert = 158,
        SMS_Trendoo_Check_Admin_Sms_Error = 159,
        Office365_Admin_Alert = 161,
    }
}