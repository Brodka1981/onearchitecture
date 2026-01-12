-------------------------------------------------------------------------
-- Email disabiltate, sendMailTo... = false , 2015-11-27-----------------
--------------riattivare mail per fase 2---------------------------------
-------------------------------------------------------------------------

			--"uniqueContextCode": "Expnew_T1",
			--"daysInAdvance": 0,
			--"sendMailToCustomer": false,
			--"sendMailToSellers": false,
			--"sendMailToOperators": false




set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- COMMERCIALCONTRACTS_AUTORENEW
--Check this params:
--ConsoleID	int = 99999,
--SchedulerID 9997 su dev
--uniqueContextCode":"Reday1",
--daysInAdvance":0,
--sendMailToCustomer":true,
--sendMailToSellers":true,
--sendMailToOperators":true}
declare @dateNextDay datetime = cast(getdate()+1 as date) 

declare @SchedulerID int,
	@Name nvarchar(250) = 'COMMERCIALCONTRACTS_AUTORENEW',
	@WorkflowClassAssembly	varchar(250) = 'Aruba.Workflow.Operator',
	@WorkflowClassName	varchar(250) = 'Aruba.Workflow.Operator.WFAutoRenewExpiringContracts',
	@InitialDate	datetime = DATEADD(minute,45, @dateNextDay),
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
	@MessageBrokerRequest	nvarchar(max) = '
	{
	"IsAsync": false,
	"MessageId": null,
	"ParentMessageId": null,
	"WorkflowClassAssembly": null,
	"WorkflowClassName": null,
	"QueueConfigName": null,
	"WorkflowParameters": [{
		"Name": "WFAutoRenewExpiringContracts_Request",
		"Value": {
			"$type": "Aruba.Business.DTO.WFAutoRenewExpiringContracts_Request, Aruba.Business.DTO",
			"uniqueContextCode": "Expnew_T1",
			"daysInAdvance": 0,
			"sendMailToCustomer": false,
			"sendMailToSellers": false,
			"sendMailToOperators": false
		}
	}],
	"ReferenceId": null,
	"ReferenceValue": null,
	"ClientIP": "127.0.0.1",
	"AppName": "Unit Test",
	"SessionID": "1bbc2257-313a-45f4-a268-ad77a0d71688",
	"RequestID": "dd7ad3c8-d3a2-4e46-9fc2-1a51cf0828e5",
	"Controller": null,
	"Action": null,
	"Version": "0.1.23",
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
	}
	'
	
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

commit
go


