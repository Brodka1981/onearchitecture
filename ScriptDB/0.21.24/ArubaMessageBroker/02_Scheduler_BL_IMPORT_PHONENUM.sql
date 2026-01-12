set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- WFCheckReverseDnsQueues
declare @SchedulerID int,
	@Name nvarchar(250) = 'BLACKLIST_IMPORT_PHONE_NUMERS',
	@WorkflowClassAssembly	varchar(250) = 'Aruba.Workflow.ArubaWF',
	@WorkflowClassName	varchar(250) = 'Aruba.Workflow.ArubaWF.WFBlacklist.WFEnqueueBlacklistImportOperation',
	@InitialDate	datetime = getdate(),
	@ExpiryDate	datetime = null,
	@UM	char(2) = 'HH',
	@NextQuantity	int = 6,
	--
	@ConsoleID	int = 1,
	@CompanyID	int = 1,
	@BrandID	int = 2,
	@Login	varchar(64) = null,
	@Enabled	bit = 1,
	@IsRunning	bit = 0,
	--
	@MessageBrokerRequest	nvarchar(max) = '{
	"IsAsync" : false,
	"MessageId" : null,
	"ParentMessageId" : null,
	"WorkflowClassAssembly" : null,
	"WorkflowClassName" : null,
	"QueueConfigName" : null,
	"WorkflowParameters" : [{
			"Name" : "EnqueueBlacklistImportOperationInternal",
			"Value" : {
				"$type": "Aruba.Business.DTO.Blacklist.EnqueueBlacklistImportOperationInternal, Aruba.Business.DTO",
				"ServiceUrl": "http://monitor01.computing.cloud.it/api/free_sms/free_sms.php?json",
				"ServiceUser": "ImportService"
			}
		}
	],
	"ReferenceId" : null,
	"ReferenceValue" : null,
	"ClientIP" : "127.0.0.1",
	"AppName" : "Unit Test",
	"SessionID" : "85450f78-4c04-43f8-a2ff-8de548c1876c",
	"RequestID" : "ee74d322-62eb-4bb4-88cf-55e8a7e05d2e",
	"Controller" : null,
	"Action" : null,
	"Version" : "0.1.23",
	"UserContext" : {
		"UserID" : 2,
		"UserName" : "admin-cart@aruba.it",
		"UserStatus" : 1,
		"SubjectID" : 1,
		"SubjectCode" : "ARUBA",
		"SubjectTypeID" : 2,
		"SubjectType" : 2,
		"SubjectStatusID" : 1,
		"CompanyID" : 1,
		"CompanyCode" : "ARUBA",
		"CompanyTypeID" : 2,
		"CompanyType" : 2,
		"CompanyStatusID" : 1,
		"CompanyCompatibilityLevelId" : 2,
		"CompanyCompatibilityLevel" : 2,
		"CompanyCerberoCompanyId" : 1,
		"ParentCompanyBrandID" : 0,
		"ParentCompanyBrandCode" : "PLATFORM",
		"IDAnagraficaTechnorail" : null,
		"IDLoginTechnorail" : null,
		"UseCache" : false
	},
	"Login" : "admin-cart@aruba.it",
	"CompanyID" : 1
}'
	
-------	
select @SchedulerID = SchedulerID
from [ArubaMessageBroker].[dbo].[Scheduler]
where Name = @Name

if @SchedulerID is null begin
	select @SchedulerID = MAX(SchedulerID)
	from [ArubaMessageBroker].[dbo].[Scheduler]
	
	set @SchedulerID = isnull(@SchedulerID, 0) + 1
	
	INSERT INTO Scheduler
		(SchedulerID,
		Name,
		WorkflowClassAssembly,
		WorkflowClassName,
		InitialDate,
		ExpiryDate,
		UM,
		NextQuantity,
		ConsoleID,
		CompanyID,
		BrandID,
		Login,
		Enabled,
		IsRunning,
		MessageBrokerRequest)
	VALUES
		(@SchedulerID,
		@Name,
		@WorkflowClassAssembly,
		@WorkflowClassName,
		@InitialDate,
		@ExpiryDate,
		@UM,
		@NextQuantity,
		@ConsoleID,
		@CompanyID,
		@BrandID,
		@Login,
		@Enabled,
		@IsRunning,
		@MessageBrokerRequest)
end
else begin
	update Scheduler set
		WorkflowClassAssembly = @WorkflowClassAssembly,
		WorkflowClassName = @WorkflowClassName,
		InitialDate = @InitialDate,
		ExpiryDate = @ExpiryDate,
		UM = @UM,
		NextQuantity = @NextQuantity,
		--ConsoleID = @ConsoleID,
		CompanyID = @CompanyID,
		BrandID = @BrandID,
		Login = @Login,
		MessageBrokerRequest = @MessageBrokerRequest
	where SchedulerID = @SchedulerID
end
go

commit
go


