set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO
declare @date datetime = (SELECT CAST( GETDATE() AS Date ))
set @date = (select dateadd(HOUR, 1, (dateadd(day, 1, @date))))

---- WFProcessOffice365Renew
declare @SchedulerID int,
	@Name nvarchar(250) = 'SMS_DISABLE_AUTORENEW_FOR_PF',
	@WorkflowClassAssembly	varchar(250) = 'Aruba.Workflow.Sms',
	@WorkflowClassName	varchar(250) = 'Aruba.Workflow.Sms.WFDisableFPSmsAutomaticRenewal',
	@InitialDate	datetime = @date, 
	@ExpiryDate	datetime = null,
	@UM	char(2) = 'DD',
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
	"IsAsync": false,
	"MessageId": null,
	"ParentMessageId": null,
	"WorkflowClassAssembly": null,
	"WorkflowClassName": null,
	"QueueConfigName": null,
	"WorkflowParameters": [
		{
			"Name": "SmsDisableAutoRenew",
			"Value": {
				"$type": "Aruba.Business.DTO.SmsDisableAutoRenew, Aruba.Business.DTO"
			}
		}
	],
	"ReferenceId": null,
	"ReferenceValue": null,
	"ClientIP": "127.0.0.1",
	"AppName": "Unit Test",
	"SessionID": "9958c32a-fd9b-4541-bad8-6d1f2574bbcc",
	"RequestID": "0fc50ba2-8bdc-40c4-81be-6692400264e2",
	"Controller": null,
	"Action": null,
	"Version": "0.1.23",
	"UserContext": {
		"UserID": 6,
		"UserName": "admin-intranet@aruba.it",
		"UserStatus": 1,
		"Provider": null,
		"ProviderLogin": null,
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
	"Login": "admin-intranet@aruba.it",
	"CompanyID": 1,
	"IsVolatile": null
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
		ConsoleID = @ConsoleID,
		CompanyID = @CompanyID,
		BrandID = @BrandID,
		Login = @Login,
		MessageBrokerRequest = @MessageBrokerRequest,
		Enabled = @Enabled
	where SchedulerID = @SchedulerID
end
go





commit
go


