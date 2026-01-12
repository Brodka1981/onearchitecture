USE [ArubaMessageBroker]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Scheduler] 
                   WHERE Name = 'CONNECTIVITY_ANONYMIZE_CONTACT_DATA')
   BEGIN

DECLARE @MaxSchedulerID INT;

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
           ,'CONNECTIVITY_ANONYMIZE_CONTACT_DATA'
           ,1
           ,1
           ,2
           ,NULL
           ,'Aruba.Workflow.Connectivity'
           ,'Aruba.Workflow.Connectivity.WFProcessFiberAnonymizeContactData'
           ,'{
            "IsAsync": false,
            "MessageId": null,
            "ParentMessageId": null,
            "WorkflowClassAssembly": null,
            "WorkflowClassName": null,
            "QueueConfigName": null,
			"WorkflowParameters": [
				{
					"Name": "ProcessFiberAnonymizeContactDataParameters",
					"Value": {
						"$type": "Aruba.Business.DTO.ProcessFiberAnonymizeContactDataParameters, Aruba.Business.DTO"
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
END


