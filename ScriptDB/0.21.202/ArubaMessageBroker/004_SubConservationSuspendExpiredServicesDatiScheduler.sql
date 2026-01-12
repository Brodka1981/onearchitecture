set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

declare @SchedulerID int,
	@Name nvarchar(250) = 'ESECURITY_SUBCONSERVATION_SUSPEND_EXPIRED',
	@WorkflowClassAssembly varchar(250) = 'Aruba.Workflow.ESecurity',
	@WorkflowClassName varchar(250) = 'Aruba.Workflow.ESecurity.SubConservation.WFSuspendSubConservationExpiredServices',
	@InitialDate datetime = CONVERT(DATETIME, CONVERT(DATE, GETDATE()) + CONVERT(DATETIME, '02:30:00')),
	@ExpiryDate	datetime = null,
	@UM	char(2) = 'HH',
	@NextQuantity int = 12,
	--
	@ConsoleID	int = 1,
	@CompanyID	int = 1,
	@BrandID	int = 2,
	@Login	varchar(64) = null,
	@Enabled	bit = 1,
	@IsRunning	bit = 0,
	--
	@MessageBrokerRequest nvarchar(max) = '
{
  "IsAsync": false,
  "MessageId": null,
  "ParentMessageId": null,
  "WorkflowClassAssembly": null,
  "WorkflowClassName": null,
  "QueueConfigName": null,
  "WorkflowParameters": [
    {
      "Name": "ProcessSubConservationServices",
      "Value": {
        "$type": "Aruba.Business.DTO.ProcessSubConservationServices, Aruba.Business.DTO",
        "Days": 0,
        "OperationResults": null
      }
    }
  ],
  "ReferenceId": null,
  "ReferenceValue": null,
  "ClientIP": "127.0.0.1",
  "AppName": "SubConservationSuspendExpired",
  "SessionID": "156e9c74-07d1-4678-a520-ce9895fe10f0",
  "RequestID": "0f454f96-63a4-4c9d-acc9-93ee4c617fd0",
  "Controller": null,
  "Action": null,
  "Version": "0.1.23",
  "UserContext": {
    "UserID": 2,
    "UserName": "admin-cart@aruba.it",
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
  "Login": "admin-cart@aruba.it",
  "CompanyID": 1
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
		CompanyID = @CompanyID,
		BrandID = @BrandID,
		Login = @Login,
		MessageBrokerRequest = @MessageBrokerRequest
	where SchedulerID = @SchedulerID
end
go

commit tran
