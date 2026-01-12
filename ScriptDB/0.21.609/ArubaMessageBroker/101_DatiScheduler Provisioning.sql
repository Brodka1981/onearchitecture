set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- WFCheckReverseDnsQueues
declare @SchedulerID int,
	@Name nvarchar(250) = 'DCSERVICE_CLOUDBACKUP_PROVISIONING',
	@WorkflowClassAssembly	varchar(250) = 'Aruba.Workflow.ArubaWF.DcServices',
	@WorkflowClassName	varchar(250) = 'Aruba.Workflow.ArubaWF.DcServices.WFDcServiceCloudBackupProvisioning',
	@InitialDate	datetime = getdate(),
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
	@MessageBrokerRequest	nvarchar(max) = 
	'{
	   "IsAsync":false,
	   "MessageId":null,
	   "ParentMessageId":null,
	   "WorkflowClassAssembly":null,
	   "WorkflowClassName":null,
	   "QueueConfigName":null,
	   "WorkflowParameters":[
		  {
			 "Name":"DcServiceCloudBackupProvisioningParameter",
			 "Value":{
				"$type":"Aruba.Business.DTO.DcServiceCloudBackupProvisioningParameter, Aruba.Business.DTO",
				"NumMaxRetryProvisioning":30,
				"NumMaxRecordsToProvisioning":30
			 }
		  }
	   ],
	   "ReferenceId":null,
	   "ReferenceValue":null,
	   "ClientIP":null,
	   "AppName":null,
	   "SessionID":null,
	   "RequestID":null,
	   "Controller":null,
	   "Action":null,
	   "Version":null,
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
	   "Login":"admin-cart@aruba.it",
	   "CompanyID":1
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


