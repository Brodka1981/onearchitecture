USE [ArubaMessageBroker]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

declare @SchedulerID int
declare @Name nvarchar(250) = 'PLESKLICENSES_MAPELSLICENSES'
declare @WorkflowClassAssembly	varchar(250) = 'Aruba.Workflow.Operator'
declare @WorkflowClassName	varchar(250) = 'Aruba.Workflow.Operator.WFPleskLicensesELS'
declare @InitialDate datetime = DATEADD(HOUR, 2, DATEADD(MINUTE, 30,  CAST (DATEADD(DAY, 1, CAST(GETDATE() AS DATE)) AS DATETIME)))
declare @ExpiryDate	datetime = null
declare @UM	char(2) = 'DD'
declare @NextQuantity	int = 1
declare @ConsoleID	int = 1
declare @CompanyID	int = 1
declare @BrandID	int = 2
declare @Login	varchar(64) = null
declare @Enabled	bit = 1
declare @IsRunning	bit = 0
declare @MessageBrokerRequest	nvarchar(max) = 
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
        "UserID": 2,
        "UserName": "admin-cart@aruba.it",
        "UserStatus": 1
    },
    "Version": null,
    "WorkflowClassAssembly": null,
    "WorkflowClassName": null,
    "WorkflowParameters": [
        {
            "Name": "WFPleskLicensesELS_Request",
            "Value":
            {
                "$type": "Aruba.Business.DTO.WFPleskLicensesELS_Request, Aruba.Business.DTO",
                "MaxDataToProcess": null
            }
        }
    ]
}'
		
select @SchedulerID = SchedulerID from [ArubaMessageBroker].[dbo].[Scheduler] where Name = @Name

if @SchedulerID is null 
begin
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
else 
begin
	update Scheduler set
		WorkflowClassAssembly = @WorkflowClassAssembly,
		WorkflowClassName = @WorkflowClassName,
		Enabled = @Enabled,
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


