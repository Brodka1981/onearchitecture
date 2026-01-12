USE [ArubaMessageBroker]
GO

DECLARE @MaxSchedulerID INT;

DELETE FROM [dbo].[Scheduler] 
WHERE [Name] = 'CONNECTIVITY_DOCUMENT_EXPIRED'
AND [WorkflowClassName] = 'Aruba.Workflow.Connectivity.WFNotifyFiberDocumentExpiredToOperator';

DELETE FROM [dbo].[Scheduler] 
WHERE [Name] = 'DOCUMENT_NOT_UPLOADED_FOR_MORE_THAN_3_MONTHS'
AND [WorkflowClassName] = 'Aruba.Workflow.Connectivity.WFNotifyFiberDocumentExpiredToOperator';

DELETE FROM [dbo].[Scheduler] 
WHERE [Name] = 'ORDER_CANCELLATION_DOCUMENT_NOT_UPLOADED_FOR_MORE_THAN_3_MONTHS'
AND [WorkflowClassName] = 'Aruba.Workflow.Connectivity.WFNotifyFiberDocumentExpiredToOperator';

DELETE FROM [dbo].[Scheduler] 
WHERE [Name] = 'CONNECTIVITY_ORDER_CANCELLATION_DOCUMENT_NOT_UPLOADED'
AND [WorkflowClassName] = 'Aruba.Workflow.Connectivity.WFNotifyFiberDocumentExpiredToOperator';

SELECT @MaxSchedulerID = MAX([SchedulerID]) + 1 FROM [Scheduler];

INSERT INTO [dbo].[Scheduler]
           ([SchedulerID]
           ,[Name]
           ,[ConsoleID]
           ,[CompanyID]
           ,[BrandID]
           ,[Login]
           ,[WorkflowClassAssembly]
           ,[WorkflowClassName]
           ,[MessageBrokerRequest]
           ,[Enabled]
           ,[InitialDate]
           ,[NextDate]
           ,[ExpiryDate]
           ,[LastExecutionDate]
           ,[UM]
           ,[NextQuantity]
           ,[IsRunning]
           ,[CurrentSchedulerExecutionsID]
           ,[DeltaTryExecutionQuantity]
           ,[DeltaTryExecutionUM]
           ,[UpdateDate]
           ,[FilterConsoleHostIP]
           ,[FilterConsoleHostName])
     VALUES
           (@MaxSchedulerID
           ,'CONNECTIVITY_ORDER_CANCELLATION_DOCUMENT_NOT_UPLOADED'
           ,1
           ,1
           ,2
           ,NULL
           ,'Aruba.Workflow.Connectivity'
           ,'Aruba.Workflow.Connectivity.WFNotifyFiberDocumentExpiredToOperator'
           ,'{
            "IsAsync": false,
            "MessageId": null,
            "ParentMessageId": null,
            "WorkflowClassAssembly": null,
            "WorkflowClassName": null,
            "QueueConfigName": null,
			"WorkflowParameters": [
                {
                    "Name": "FiberDocumentExpiredParameter",
                    "Value": {
                        "$type": "Aruba.Business.DTO.FiberDocumentExpiredParameter, Aruba.Business.DTO",
                        "ReminderCode": "CancelOrderWaitingForDoc"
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
                "UserName": "admin-infrastructure@aruba.it",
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
            "Login": "admin-infrastructure@aruba.it",
            "CompanyID": 1
        }'
           ,1
           ,GETDATE()
           ,GETDATE()
           ,NULL
           ,GETDATE()
           ,'DD'
           ,1
           ,0
           ,0
           ,NULL
           ,NULL
           ,GETDATE()
           ,NULL
           ,NULL)
GO


