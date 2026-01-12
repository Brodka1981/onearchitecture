set XACT_ABORT on
begin tran
go
 
USE ArubaMessageBroker
GO
 
declare @SchedulerID int,
    @Name nvarchar(250) = 'EXPIRINGSERVICES_MAIN',
    @WorkflowClassAssembly  varchar(250) = 'Aruba.Workflow.Operator',
    @WorkflowClassName  varchar(250) = 'Aruba.Workflow.Operator.WFServiceExpiryNotificationMaster',
    @InitialDate    datetime = DATEADD(MI, 35, DATEADD(HOUR,3,CONVERT(VARCHAR(10), GETDATE(),110))), -- 03.35 
    @ExpiryDate datetime = null,
    @UM char(2) = 'HH',
    @NextQuantity   int = 1,
    --
    @ConsoleID  int = 1,
    @CompanyID  int = 1,
    @BrandID    int = 2,
    @Login  varchar(64) = null,
    @Enabled    bit = 0,
    @IsRunning  bit = 0,
    --
    @MessageBrokerRequest   nvarchar(max) = '{
		   "IsAsync":false,
		   "MessageId":null,
		   "ParentMessageId":null,
		   "WorkflowClassAssembly":null,
		   "WorkflowClassName":null,
		   "QueueConfigName":null,
		   "WorkflowParameters":[
			  {
				 "Name":"ServiceExpiryNotificationRequest",
				 "Value":{
					
				 }
			  }
		   ],
		   "ReferenceId":null,
		   "ReferenceValue":null,
		   "ClientIP":"127.0.0.1",
		   "AppName":"ExpiringServices_Scheduler",
		   "SessionID":"cb5c3466-6590-41c6-bc32-0954d9a10bc3",
		   "RequestID":"4997deee-81b9-490a-99e2-d92f58b39d50",
		   "Controller":null,
		   "Action":null,
		   "Version":"0.1.23",
		   "UserContext":{
			  "UserID":2,
			  "UserName":"admin-cart@aruba.it",
			  "UserStatus":1,
			  "Provider":null,
			  "ProviderLogin":null,
			  "SubjectID":null,
			  "SubjectCode":"ARUBA",
			  "SubjectTypeID":2,
			  "SubjectType":2,
			  "SubjectStatusID":1,
			  "CompanyID":1,
			  "CompanyCode":"ARUBA",
			  "CompanyTypeID":2,
			  "CompanyType":2,
			  "CompanyStatusID":1,
			  "CompanyCompatibilityLevelId":2,
			  "CompanyCompatibilityLevel":2,
			  "CompanyCerberoCompanyId":1,
			  "ParentCompanyBrandID":0,
			  "ParentCompanyBrandCode":"PLATFORM",
			  "IDAnagraficaTechnorail":null,
			  "IDLoginTechnorail":null,
			  "UseCache":false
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
        CompanyID = @CompanyID,
        BrandID = @BrandID,
        Login = @Login,
        MessageBrokerRequest = @MessageBrokerRequest
    where SchedulerID = @SchedulerID
end
go
 
commit tran

GO


