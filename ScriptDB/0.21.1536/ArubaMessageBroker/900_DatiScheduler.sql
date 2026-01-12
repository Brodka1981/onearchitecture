USE [ArubaMessageBroker]
GO

DECLARE @MessageBrokerRequest NVARCHAR(MAX) = '{
            "IsAsync": false,
            "MessageId": null,
            "ParentMessageId": null,
            "WorkflowClassAssembly": null,
            "WorkflowClassName": null,
            "QueueConfigName": null,
            "WorkflowParameters": [
                {
                    "Name": "SchedulerConnectivityAutoRenewParameter",
                    "Value": {
                        "$type": "Aruba.Business.DTO.SchedulerConnectivityAutoRenewParameter, Aruba.Business.DTO"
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

    UPDATE Scheduler 
    SET MessageBrokerRequest = @MessageBrokerRequest,
        InitialDate = '2020-12-22 04:05',
        NextDate = DATEADD(DAY, 1, DATEADD(HOUR, 4, DATEADD(MINUTE, 5, CAST(CAST(GETDATE() AS DATE) AS DATETIME))))
    WHERE [Name] = 'CONNECTIVITY_AUTORENEW' AND InitialDate <> '2020-12-22 04:05'
    