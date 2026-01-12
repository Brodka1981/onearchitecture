set XACT_ABORT on
begin tran
go
 
USE ArubaMessageBroker
GO
 
-- SMS_SEND_ACTIVATIONCODE
--Check this params:
--ConsoleID int = 9999,
--SchedulerID 9996 su dev
 
--"MaxAttemps": 10
 
declare @dateNextDay datetime = cast(getdate()+1 as date) 
 
    declare @SchedulerID int;
    declare @Name nvarchar(250) = 'CLOUD_ACTIVATE_ORDERS';
    declare @WorkflowClassAssembly  varchar(250) = 'Aruba.Workflow.Cloud';
    declare @WorkflowClassName  varchar(250) = 'Aruba.Workflow.Cloud.WFActivateOrdersCloud';
    declare @InitialDate    datetime = getdate();
    declare @ExpiryDate datetime = null;
    declare @UM char(2) = 'MI';
    declare @NextQuantity   int = 5;
    --
    declare @ConsoleID  int = 1;  
    declare @CompanyID  int = 1;
    declare @BrandID    int = 2;
    declare @Login  varchar(64) = null;
    declare @Enabled    bit = 1;
    declare @IsRunning  bit = 0;
    --
    declare @ProcessOnlyLogins varchar(255) = '[]'
    declare @MessageBrokerRequest   nvarchar(max) = 
    '{
        "IsAsync" : false,
        "MessageId" : null,
        "ParentMessageId" : null,
        "WorkflowClassAssembly" : null,
        "WorkflowClassName" : null,
        "QueueConfigName" : null,
        "WorkflowParameters" : [{
                "Name" : "ActivateCloudOrders",
                "Value" : {
                    "$type" : "Aruba.Business.DTO.ActivateCloudOrders, Aruba.Business.DTO",
                    "NumberOfOrders" : 150,
                    "ProcessOnlyLogins" : ' + @ProcessOnlyLogins + ',
                    "ViesDelays" : "8,16,24"
                }
            }
        ],
        "ReferenceId" : null,
        "ReferenceValue" : null,
        "ClientIP": "127.0.0.1",
            "AppName": "Unit Test",
            "SessionID": "e12d1b58-7814-4652-8676-8d68a33f6094",
        "RequestID": "0db3e980-2c23-477c-8914-3cdc1d4958e9",
        "RequestID" : null,
        "Controller" : null,
        "Action" : null,
        "Version": "0.1.23",
        "UserContext" : {
            "UserID" : 2,
            "UserName" : "admin-cart@aruba.it",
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