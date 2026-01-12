USE [ArubaMessageBroker]
GO

DECLARE @SchedulerID INT = (SELECT MAX(SchedulerID)+1 FROM [dbo].[Scheduler]);
DECLARE @Name nvarchar(250) = 'CONNECTIVITY_STOP_GO_NOTIFICATION_REACTIVATION_PERIOD';
DECLARE @WorkflowClassAssembly varchar(250) = 'Aruba.Workflow.Connectivity';
DECLARE @WorkflowClassName varchar(250);
SET @WorkflowClassName = @WorkflowClassAssembly + '.WFNotifyStopGoToCustomer';
DECLARE @MessageBrokerRequest nvarchar(max) = '{
   "IsAsync":false,
   "MessageId":null,
   "ParentMessageId":null,
   "WorkflowClassAssembly":null,
   "WorkflowClassName":null,
   "QueueConfigName":null,
   "WorkflowParameters":[
      {
         "Name":"FiberServiceStopGoParameters",
         "Value":{
         	"$type": "Aruba.Business.DTO.FiberServiceStopGoParameters, Aruba.Business.DTO",
            "EventType":910,
            "SendEmail":true
         }
      }
   ],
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
DECLARE @InitialDate DATETIME = CAST('2021-10-22 00:00' AS DATETIME);
DECLARE	@UM	char(2) = 'DD';
DECLARE @NextQuantity INT =1;
DECLARE @IsRunning bit = 0;

IF((SELECT COUNT(Name) FROM [dbo].[Scheduler] WHERE Name=@Name) = 0)
	INSERT INTO [dbo].[Scheduler] ([SchedulerID],[Name],[ConsoleID],[CompanyID],[BrandID],[WorkflowClassAssembly],[WorkflowClassName],[MessageBrokerRequest],[Enabled],[InitialDate],[UM],[NextQuantity],[IsRunning]) 
			VALUES (@SchedulerID,@Name,@ConsoleId,@CompanyId,@BrandId,@WorkflowClassAssembly,@WorkflowClassName,@MessageBrokerRequest,@Enabled,@InitialDate,@UM,@NextQuantity,@IsRunning)


SET @SchedulerID = (SELECT MAX(SchedulerID)+1 FROM [dbo].[Scheduler]);
SET @Name = 'CONNECTIVITY_STOP_GO_PROCESS_RADIUS_FOR_ACTIVATE_OR_DEACTIVATE_FIBRA_BAND';
SET @WorkflowClassAssembly = 'Aruba.Workflow.Connectivity';
SET @WorkflowClassName = @WorkflowClassAssembly + '.WFProcessRadiusProvisioningForStopGo';
SET @MessageBrokerRequest = '{
	"IsAsync": false,
	"MessageId": null,
	"ParentMessageId": null,
	"WorkflowClassAssembly": null,
	"WorkflowClassName": null,
	"QueueConfigName": null,
	"WorkflowParameters": [{
		"Name": "RadiusProvisioningStopGoParameter",
		"Value": {
			"$type": "Aruba.Business.DTO.RadiusProvisioningStopGoParameter, Aruba.Business.DTO"
		}
	}],
	"ReferenceId": null,
	"ReferenceValue": null,
	"ClientIP": "127.0.0.1",
	"AppName": "Scheduler-Office365",
	"SessionID": "60855662-92a9-4330-a635-3174e9bc29e9",
	"RequestID": "92e2715f-f8fc-45b6-bd52-5c8881d91551",
	"Controller": null,
	"Action": null,
	"Version": "1.0",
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
}';

IF((SELECT COUNT(Name) FROM [dbo].[Scheduler] WHERE Name=@Name) = 0)
	INSERT INTO [dbo].[Scheduler] ([SchedulerID],[Name],[ConsoleID],[CompanyID],[BrandID],[WorkflowClassAssembly],[WorkflowClassName],[MessageBrokerRequest],[Enabled],[InitialDate],[UM],[NextQuantity],[IsRunning]) 
			VALUES (@SchedulerID,@Name,@ConsoleId,@CompanyId,@BrandId,@WorkflowClassAssembly,@WorkflowClassName,@MessageBrokerRequest,@Enabled,@InitialDate,@UM,@NextQuantity,@IsRunning)

GO
