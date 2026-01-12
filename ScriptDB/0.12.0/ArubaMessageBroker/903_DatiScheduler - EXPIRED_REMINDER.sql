
----------------------------------------------------------------
-- Da attivare in fase 2, commentata 2015-11-27-----------------
----------------------------------------------------------------





----set XACT_ABORT on
----begin tran
----go

----USE ArubaMessageBroker
----GO

------ COMMERCIALCONTRACTS_EXPIRED_REMINDER
------Check this params:
------ConsoleID	int = 9999,
------SchedulerID 9996 su dev
------uniqueContextCode
------daysInAdvance
----declare @dateNextDay datetime = cast(getdate()+1 as date) 

----declare @SchedulerID int,
----	@Name nvarchar(250) = 'COMMERCIALCONTRACTS_EXPIRED_REMINDER',
----	@WorkflowClassAssembly	varchar(250) = 'Aruba.Workflow.Operator',
----	@WorkflowClassName	varchar(250) = 'Aruba.Workflow.Operator.WFExpiredContractsAlert',
----	@InitialDate	datetime = DATEADD(minute,30, @dateNextDay),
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
----		"Name": "WFExpiredContractsAlert_Request",
----		"Value": {
----			"$type": "Aruba.Business.DTO.WFExpiredContractsAlert_Request,    Aruba.Business.DTO",
----			"uniqueContextCode": "Exped_T1",
----			"daysInAdvance": 2
----		}
----	}],
----	"ReferenceId": null,
----	"ReferenceValue": null,
----	"ClientIP": "127.0.0.1",
----	"AppName": "Unit Test",
----	"SessionID": "c5314300-6370-45b1-bec8-a3eac17369b6",
----	"RequestID": "604fe5ed-cfb9-4185-be40-681179e866e4",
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


