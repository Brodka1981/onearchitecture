set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

declare @dateNextDay datetime = getdate()

declare @SchedulerID int,
	@Name nvarchar(250) = 'MYDATACENTER_MAKE_AUTORENEWS',
	@WorkflowClassAssembly	varchar(250) = 'Aruba.Workflow.ArubaWF.DcServices',
	@WorkflowClassName	varchar(250) = 'Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFSchedulerMyDatacenterAutoRenew',
	@InitialDate	datetime = @dateNextDay,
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
        "Name": "SchedulerMyDatacenterAutoRenewParameter",
        "Value": {
            "$type": "Aruba.Business.DTO.SchedulerMyDatacenterAutoRenewParameter, Aruba.Business.DTO",
            "DaysBeforeExpire": 7,
            "DaysBeforeAutoRenewReminder": 10,
            "DaysBeforeExpireSdd": 15,
            "DaysBeforeAutoRenewReminderSdd": 5,
            "IsAsync": false
        }
    }],
	"ReferenceId": null,
	"ReferenceValue": null,
	"ClientIP": "127.0.0.1",
	"AppName": "Scheduler",
	"SessionID": "a20ef2d7-dad2-40c0-957e-ee533599bb6c",
	"RequestID": "d28a5d99-5e7d-4f56-a777-5d36d1ad11ec",
	"Controller": null,
	"Action": null,
	"Version": null,
	"UserContext": {
		"UserID": 49,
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
		"UseCache": false
	},
	"Login": "admin-cart@aruba.it",
	"CompanyID": 1
}
	'
	
-------	
select @SchedulerID = SchedulerID
from Scheduler
where Name = @Name

if @SchedulerID is null begin
	select @SchedulerID = MAX(SchedulerID)
	from Scheduler
	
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
		Enabled = @Enabled,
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


