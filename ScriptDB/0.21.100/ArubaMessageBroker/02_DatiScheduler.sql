set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

declare @SchedulerID int,
	@Name nvarchar(250) = 'NOTIFICATIONSV2_APPROVE_TEMPLATE_DRAFTS',
	@WorkflowClassAssembly	varchar(250) = 'Aruba.Workflow.Notifications',
	@WorkflowClassName	varchar(250) = 'Aruba.Workflow.Notifications.Notifications.WFScheduledApproveNotificationTemplateDrafts',
	@InitialDate	datetime = CAST('2017-01-01 09:10' AS DATETIME), --getdate(),
	@ExpiryDate	datetime = null,
	@UM	char(2) = 'HH',
	@NextQuantity	int = 1,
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
			"Name" : "WFScheduledApproveNotificationTemplateDraftsInternal",
			"Value" : {
				"$type" : "Aruba.Business.Notifications.Model.DTO.WFScheduledApproveNotificationTemplateDraftsInternal, Aruba.Business.Notifications.Model"
			}
		}
	],
	"ReferenceId" : null,
	"ReferenceValue" : null,
	"ClientIP" : "127.0.0.1",
	"AppName" : "Unit Test",
	"SessionID" : "4edc34ae-54a8-4632-a400-fff91ef5ed49",
	"RequestID" : "48597afe-50bb-4bf4-ac2c-1b1578e5814e",
	"Controller" : null,
	"Action" : null,
	"Version" : "0.1.23",
	"UserContext" : {
		"UserID" : 23,
		"UserName" : "admin-infrastructure@aruba.it",
		"UserStatus" : 1,
		"Provider" : null,
		"ProviderLogin" : null,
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
	"Login" : "admin-infrastructure@aruba.it",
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
		--InitialDate = @InitialDate,
		ExpiryDate = @ExpiryDate,
		UM = @UM,
		NextQuantity = @NextQuantity,		
		CompanyID = @CompanyID,
		BrandID = @BrandID,
		Login = @Login,
		MessageBrokerRequest = @MessageBrokerRequest
	where SchedulerID = @SchedulerID
end
go

commit tran
