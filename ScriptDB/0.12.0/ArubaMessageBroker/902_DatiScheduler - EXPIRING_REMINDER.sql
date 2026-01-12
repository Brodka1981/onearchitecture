
----------------------------------------------------------------
-- Da attivare in fase 2, commentata 2015-11-27-----------------
----------------------------------------------------------------





----set XACT_ABORT on
----begin tran
----go

----USE ArubaMessageBroker
----GO

------ COMMERCIALCONTRACTS_EXPIRING_REMINDER
------Check this params:
------ConsoleID	int = 999,
------daysInAdvance": 50
------SchedulerID 9995 su dev
------uniqueContextCode
------daysInAdvance
----declare @dateNextDay datetime = cast(getdate()+1 as date) 

----declare @SchedulerID int,
----	@Name nvarchar(250) = 'COMMERCIALCONTRACTS_EXPIRING_REMINDER',
----	@WorkflowClassAssembly	varchar(250) = 'Aruba.Workflow.Operator',
----	@WorkflowClassName	varchar(250) = 'Aruba.Workflow.Operator.WFExpiringContractsAlert',
----	@InitialDate	datetime = DATEADD(minute,15, @dateNextDay),
----	@ExpiryDate	datetime = null,
----	@UM	char(2) = 'DD',
----	@NextQuantity	int = 1,
----	--
----	@ConsoleID	int = 6,  ---1  verificare
----	@CompanyID	int = 1,
----	@BrandID	int = 2,
----	@Login	varchar(64) = null,
----	@Enabled	bit = 1,
----	@IsRunning	bit = 0,
----	--
----	@MessageBrokerRequest	nvarchar(max) = '
----	{
----	"IsAsync": false,
----	"MessageId": null,
----	"ParentMessageId": null,
----	"WorkflowClassAssembly": null,
----	"WorkflowClassName": null,
----	"QueueConfigName": null,
----	"WorkflowParameters": [{
----		"Name": "WFExpiringContractsAlert_Request",
----		"Value": {
----			"$type": "Aruba.Business.DTO.WFExpiringContractsAlert_Request,Aruba.Business.DTO",
----			"uniqueContextCode": "Exping_T1",
----			"daysInAdvance": 40
----		}
----	}],
----	"ReferenceId": null,
----	"ReferenceValue": null,
----	"ClientIP": "127.0.0.1",
----	"AppName": "Unit Test",
----	"SessionID": "d4f635d6-8b09-43f1-acfc-ce04354c31b5",
----	"RequestID": "82454b22-dd25-4dbe-9e92-b9272e0fcdde",
----	"Controller": null,
----	"Action": null,
----	"Version": "0.1.23",
----	"UserContext": {
----		"UserID": 2,
----		"UserName": "admin-cart@aruba.it",
----		"UserStatus": 1,
----		"SubjectID": 1,
----		"SubjectCode": "ARUBA",
----		"SubjectTypeID": 2,
----		"SubjectType": 2,
----		"SubjectStatusID": 1,
----		"CompanyID": 1,
----		"CompanyCode": "ARUBA",
----		"CompanyTypeID": 2,
----		"CompanyType": 2,
----		"CompanyStatusID": 1,
----		"CompanyCompatibilityLevelId": 2,
----		"CompanyCompatibilityLevel": 2,
----		"CompanyCerberoCompanyId": 1,
----		"ParentCompanyBrandID": 0,
----		"ParentCompanyBrandCode": "PLATFORM",
----		"IDAnagraficaTechnorail": null,
----		"IDLoginTechnorail": null,
----		"UseCache": false
----	},
----	"Login": "admin-cart@aruba.it",
----	"CompanyID": 1
----	}
----	'
	
-----------	
----select @SchedulerID = SchedulerID
----from [ArubaMessageBroker].[dbo].[Scheduler]
----where Name = @Name

----if @SchedulerID is null begin
----	select @SchedulerID = MAX(SchedulerID)
----	from [ArubaMessageBroker].[dbo].[Scheduler]
	
----	set @SchedulerID = isnull(@SchedulerID, 0) + 1
	
----	INSERT INTO Scheduler
----		(SchedulerID,
----		Name,
----		WorkflowClassAssembly,
----		WorkflowClassName,
----		InitialDate,
----		ExpiryDate,
----		UM,
----		NextQuantity,
----		ConsoleID,
----		CompanyID,
----		BrandID,
----		Login,
----		Enabled,
----		IsRunning,
----		MessageBrokerRequest)
----	VALUES
----		(@SchedulerID,
----		@Name,
----		@WorkflowClassAssembly,
----		@WorkflowClassName,
----		@InitialDate,
----		@ExpiryDate,
----		@UM,
----		@NextQuantity,
----		@ConsoleID,
----		@CompanyID,
----		@BrandID,
----		@Login,
----		@Enabled,
----		@IsRunning,
----		@MessageBrokerRequest)
----end
----else begin
----	update Scheduler set
----		WorkflowClassAssembly = @WorkflowClassAssembly,
----		WorkflowClassName = @WorkflowClassName,
----		--InitialDate = @InitialDate,
----		ExpiryDate = @ExpiryDate,
----		UM = @UM,
----		NextQuantity = @NextQuantity,		
----		CompanyID = @CompanyID,
----		BrandID = @BrandID,
----		Login = @Login,
----		MessageBrokerRequest = @MessageBrokerRequest
----	where SchedulerID = @SchedulerID
----end
----go

----commit
----go


