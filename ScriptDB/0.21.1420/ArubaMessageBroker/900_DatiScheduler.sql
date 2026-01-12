USE [ArubaMessageBroker]
GO

BEGIN TRANSACTION

-- WFSchedulerConnectivityAutoRenewAlertsAndActions
DECLARE @Name NVARCHAR(250) = 'CONNECTIVITY_AUTORENEW_ALERTS_AND_ACTIONS',
		@MessageBrokerRequest NVARCHAR(MAX) = '{
            "IsAsync": false,
            "MessageId": null,
            "ParentMessageId": null,
            "WorkflowClassAssembly": null,
            "WorkflowClassName": null,
            "QueueConfigName": null,
            "WorkflowParameters": [
                {
                    "Name": "SchedulerConnectivityAutoRenewAlertsAndActionsParameter",
                    "Value": {
                        "$type": "Aruba.Business.DTO.SchedulerConnectivityAutoRenewAlertsAndActionsParameter, Aruba.Business.DTO",
                        "Details": [
                            {
                                "DaysFromExpire": -14,
                                "CustomerNotificationCode": "SDD_Avviso_Pagamento_Automatico",
                                "ActionCode": null
                            },
                            {
                                "DaysFromExpire": -5,
                                "CustomerNotificationCode": "Avviso_Pagamento_Automatico",
                                "ActionCode": null
                            },
                            {
                                "DaysFromExpire": 1,
                                "CustomerNotificationCode": "AutoPagKO_1",
                                "ActionCode": null
                            },
                            {
                                "DaysFromExpire": 5,
                                "CustomerNotificationCode": "AutoPagKO_2",
                                "ActionCode": null
                            },
                            {
                                "DaysFromExpire": 10,
                                "CustomerNotificationCode": "AutoPagKO_2",
                                "ActionCode": null
                            },
                            {
                                "DaysFromExpire": 15,
                                "CustomerNotificationCode": "AutoPagKO_3",
                                "ActionCode": null
                            },
                            {
                                "DaysFromExpire": 20,
                                "CustomerNotificationCode": "AutoPagKO_3",
                                "ActionCode": null
                            },
                            {
                                "DaysFromExpire": 25,
                                "CustomerNotificationCode": "AutoPagKO_3",
                                "ActionCode": null
                            },
                            {
                                "DaysFromExpire": 30,
                                "CustomerNotificationCode": "AutoPagKO_3",
                                "ActionCode": null
                            },
                            {
                                "DaysFromExpire": 35,
                                "CustomerNotificationCode": "AutoPagKO_3",
                                "ActionCode": null
                            },
                            {
                                "DaysFromExpire": 40,
                                "CustomerNotificationCode": "AutoPagKO_3",
                                "ActionCode": null
                            },
                            {
                                "DaysFromExpire": 41,
                                "CustomerNotificationCode": "SospensioneLinea_1",
                                "ActionCode": "SUSPEND"
                            },
                            {
                                "DaysFromExpire": 51,
                                "CustomerNotificationCode": null,
                                "ActionCode": "DEACTIVATE"
                            }
                        ]
                    }
                }
            ],
            "ReferenceId": null,
            "ReferenceValue": null,
            "ClientIP": "127.0.0.1",
            "AppName": "Unit Test",
            "SessionID": "10e2bedc-6305-49da-a90d-d87b29f6a7fe",
            "RequestID": "ddf6fa80-c072-4218-a164-dbd128cdaa61",
            "Controller": null,
            "Action": null,
            "Version": "0.1.23",
            "UserContext": {
                "UserID": null,
                "UserName": "7423472@aruba.it",
                "UserStatus": 1,
                "Provider": null,
                "ProviderLogin": null,
                "SubjectID": null,
                "SubjectCode": "6487221",
                "SubjectTypeID": 4,
                "SubjectType": 4,
                "SubjectStatusID": 1,
                "CompanyID": 1,
                "CompanyCode": "ARUBA",
                "CompanyTypeID": 2,
                "CompanyType": 2,
                "CompanyStatusID": 1,
                "CompanyCompatibilityLevelId": 2,
                "CompanyCompatibilityLevel": 2,
                "CompanyCerberoCompanyId": 1,
                "ParentCompanyBrandID": null,
                "ParentCompanyBrandCode": null,
                "IDAnagraficaTechnorail": 6487221,
                "IDLoginTechnorail": 6691054,
                "UseCache": false
            },
            "Login": "7423472@aruba.it",
            "CompanyID": 1,
            "IsVolatile": null
        }' 

------- 

UPDATE Scheduler
SET MessageBrokerRequest = @MessageBrokerRequest
WHERE [Name] = @Name
GO



-- WFProcessFiberSddPaymentFailNotification
DECLARE @Name NVARCHAR(250) = 'CONNECTIVITY_NOTIFICATIONS_SDDPAYMENTFAIL',
        @MessageBrokerRequest NVARCHAR(MAX) = '{
            "IsAsync": false,
            "MessageId": null,
            "ParentMessageId": null,
            "WorkflowClassAssembly": null,
            "WorkflowClassName": null,
            "QueueConfigName": null,
            "WorkflowParameters": [
                {
                    "Name": "ProcessFiberSddPaymentFailNotificationParameter",
                    "Value": {
                        "$type": "Aruba.Business.DTO.ProcessFiberSddPaymentFailNotificationParameter, Aruba.Business.DTO",
                        "MinDaysAfterPaymentEnqueue": 10,
                        "MaxDaysAfterPaymentEnqueue": 30
                    }
                }
            ],
            "ReferenceId": null,
            "ReferenceValue": null,
            "ClientIP": "127.0.0.1",
            "AppName": "Scheduler",
            "SessionID": null,
            "RequestID": null,
            "Controller": null,
            "Action": null,
            "Version": null,
            "UserContext": {
                "UserID": 2,
                "UserName": "admin-cart@aruba.it",
                "UserStatus": 1,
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
        }'

------- 

UPDATE Scheduler
SET MessageBrokerRequest = @MessageBrokerRequest
WHERE [Name] = @Name
GO

COMMIT