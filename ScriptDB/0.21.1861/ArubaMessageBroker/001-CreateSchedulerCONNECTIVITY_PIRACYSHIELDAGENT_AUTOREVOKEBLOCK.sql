set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

declare @SchedulerID int,
	@Name nvarchar(250) = 'CONNECTIVITY_PIRACYSHIELDAGENT_AUTOREVOKEBLOCK',
	@WorkflowClassAssembly	varchar(250) = 'Aruba.Workflow.Connectivity',
	@WorkflowClassName	varchar(250) = 'Aruba.Workflow.Connectivity.WFPiracyShieldAgentAutoRevokeBlock',
	@InitialDate DATETIME = DATEADD(HOUR, 8, CAST(CAST(GETDATE() AS DATE) AS DATETIME)),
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
	@MessageBrokerRequest	nvarchar(max) = 
    		'{
			"Action": null,
			"AppName": "Scheduler",
			"ClientIP": "127.0.0.1",
			"CompanyID": 1,
			"Controller": null,
			"IsAsync": false,
			"Login": "admin-cart@aruba.it",
			"MessageId": null,
			"ParentMessageId": null,
			"QueueConfigName": null,
			"ReferenceId": null,
			"ReferenceValue": null,
			"RequestID": null,
			"SessionID": null,
			"UserContext": {
				"CompanyCerberoCompanyId": 1,
				"CompanyCode": "ARUBA",
				"CompanyCompatibilityLevel": 2,
				"CompanyCompatibilityLevelId": 2,
				"CompanyID": 1,
				"CompanyStatusID": 1,
				"CompanyType": 2,
				"CompanyTypeID": 2,
				"IDAnagraficaTechnorail": null,
				"ParentCompanyBrandCode": "PLATFORM",
				"ParentCompanyBrandID": 0,
				"SubjectCode": "ARUBA",
				"SubjectID": 1,
				"SubjectStatusID": 1,
				"SubjectType": 2,
				"SubjectTypeID": 2,
				"UseCache": false,
				"UserID": 49,
				"UserName": "admin-cart@aruba.it",
				"UserStatus": 1
			},
			"Version": null,
			"WorkflowClassAssembly": null,
			"WorkflowClassName": null,
			"WorkflowParameters": [{
                "Name": "PiracyShieldAgentAutoRevokeBlockParameter",
                "Value": {
                    "$type": "Aruba.Business.DTO.PiracyShieldAgentAutoRevokeBlockParameter, Aruba.Business.DTO"
                }
            }],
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


