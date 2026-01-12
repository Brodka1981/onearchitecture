USE [ArubaMessageBroker]
GO
DECLARE @SchedulerID INT = (SELECT MAX(SchedulerID)+1 FROM [dbo].[Scheduler]);

-- settare un nome
DECLARE @Name nvarchar(41) = 'CONNECTIVITY_ENDCONTRACT_SENDNOTIFICATION';

-- settare come da contesto
DECLARE @WorkflowClassAssembly varchar(250) = 'Aruba.Workflow.Connectivity';
DECLARE @WorkflowClassName varchar(250);

-- settare come da contesto
SET @WorkflowClassName = @WorkflowClassAssembly + '.EndContractCommunication.WFSendNotificationsToCustomer';
DECLARE @MessageBrokerRequest nvarchar(max) = '{
   "IsAsync":false,
   "MessageId":null,
   "ParentMessageId":null,
   "WorkflowClassAssembly":null,
   "WorkflowClassName":null,
   "QueueConfigName":null,
   "WorkflowParameters":[{
	  "Name":"EndContractCommunicationSendNotificationParameters",
	  "Value":{
	    "$type": "Aruba.Business.DTO.EndContractCommunicationSendNotificationParameters, Aruba.Business.DTO"
	  }
   }],
   "ReferenceId":null,
   "ReferenceValue":null,
   "ClientIP":"127.0.0.1",
   "AppName":"Unit Test",
   "SessionID":"34df42ed-591f-4f7c-be78-e66743e87825",
   "RequestID":"d243b6b0-ba18-4e5c-9cf6-8d1112d688f8",
   "Controller":null,
   "Action":null,
   "Version":"0.1.23",
   "UserContext":{
	  "UserID":null,
	  "UserName":"admin-cart@aruba.it",
	  "UserStatus":1,
	  "Provider":null,
	  "ProviderLogin":null,
	  "SubjectID":null,
	  "SubjectCode":"10843396",
	  "SubjectTypeID":4,
	  "SubjectType":4,
	  "SubjectStatusID":1,
	  "CompanyID":1,
	  "CompanyCode":"ARUBA",
	  "CompanyTypeID":2,
	  "CompanyType":2,
	  "CompanyStatusID":1,
	  "CompanyCompatibilityLevelId":2,
	  "CompanyCompatibilityLevel":2,
	  "CompanyCerberoCompanyId":1,
	  "ParentCompanyBrandID":null,
	  "ParentCompanyBrandCode":null,
	  "IDAnagraficaTechnorail":10843396,
	  "IDLoginTechnorail":10045807,
	  "UseCache":false
   },
   "Login":"admin-cart@aruba.it",
   "CompanyID":1,
   "IsVolatile":null
}';

DECLARE @ConsoleId INT = 1;
DECLARE @CompanyId INT = 1;
DECLARE @BrandId INT = 2;
DECLARE @Enabled bit = 1;

-- Ora/Minuti di inizio schedulazione
DECLARE @InitialDate DATETIME = CAST('2023-05-16 02:00' AS DATETIME);

-- 'MI' minuti (riferito a @NextQuantity)
DECLARE @UM char(2) = 'DD';

-- 10 minuti
DECLARE @NextQuantity INT = 1;
DECLARE @IsRunning bit = 0;

IF((SELECT COUNT(Name) FROM [dbo].[Scheduler] WHERE Name=@Name) = 0)
	INSERT INTO [dbo].[Scheduler] ([SchedulerID],[Name],[ConsoleID],[CompanyID],[BrandID],[WorkflowClassAssembly],[WorkflowClassName],[MessageBrokerRequest],[Enabled],[InitialDate],[UM],[NextQuantity],[IsRunning]) 
			VALUES (@SchedulerID, @Name, @ConsoleId, @CompanyId, @BrandId, @WorkflowClassAssembly, @WorkflowClassName, @MessageBrokerRequest, @Enabled, @InitialDate, @UM, @NextQuantity, @IsRunning)

GO