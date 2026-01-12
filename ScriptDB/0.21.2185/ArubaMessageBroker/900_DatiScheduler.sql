USE [ArubaMessageBroker]
GO
 
BEGIN TRANSACTION

DECLARE @SchedulerID INT,
        @Name NVARCHAR(250) = 'OFFICE365_MIGRATION_DISABLE_AUTORECHARGE',
        @WorkflowClassAssembly VARCHAR(250) = 'Aruba.Workflow.Office365',
        @WorkflowClassName VARCHAR(250) = 'Aruba.Workflow.Office365.Schedulers.WFDisableMigratedOffice365AutoRecharge',
        @InitialDate DATETIME = GETDATE(),
        @ExpiryDate DATETIME = DATEADD(MONTH, -1, CAST(CAST(GETDATE() AS DATE) AS DATETIME)),
        @NextDate DATETIME = DATEADD(YEAR, 100, CAST(CAST(GETDATE() AS DATE) AS DATETIME)),
        @UM CHAR(2) = 'YY',
        @NextQuantity INT = 100,
        --
        @ConsoleID INT = 1,
        @CompanyID INT = 1,
        @BrandID INT = 2,
        @Login VARCHAR(64) = NULL,
        @Enabled BIT = 0,
        @IsRunning BIT = 0,
        --
        @MessageBrokerRequest NVARCHAR(MAX) = '{
            "IsAsync": false,
            "MessageId": null,
            "ParentMessageId": null,
            "WorkflowClassAssembly": null,
            "WorkflowClassName": null,
            "QueueConfigName": null,
            "WorkflowParameters": [
                {
                    "Name": "DisableMigratedOffice365AutoRecharge",
                    "Value": {
                        "$type": "Aruba.Business.DTO.DisableMigratedOffice365AutoRecharge, Aruba.Business.DTO"
                    }
                }
            ],
            "ReferenceId": null,
            "ReferenceValue": null,
            "ClientIP": "127.0.0.1",
            "AppName": "Scheduler",
            "SessionID": null,
            "RequestID": null,
            "Controller": null,
            "Action": null,
            "Version": null,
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
        }'
     
------- 
 
IF NOT EXISTS (SELECT 1 FROM Scheduler WHERE [Name] = @Name)
BEGIN

    SELECT @SchedulerID = MAX(SchedulerID)
    FROM Scheduler
     
    SET @SchedulerID = ISNULL(@SchedulerID, 0) + 1
     
    INSERT INTO Scheduler (
        SchedulerID,
        [Name],
        WorkflowClassAssembly,
        WorkflowClassName,
        InitialDate,
        NextDate,
        ExpiryDate,
        UM,
        NextQuantity,
        ConsoleID,
        CompanyID,
        BrandID,
        [Login],
        [Enabled],
        IsRunning,
        MessageBrokerRequest
    )
    VALUES (
        @SchedulerID,
        @Name,
        @WorkflowClassAssembly,
        @WorkflowClassName,
        @InitialDate,
        @NextDate,
        @ExpiryDate,
        @UM,
        @NextQuantity,
        @ConsoleID,
        @CompanyID,
        @BrandID,
        @Login,
        @Enabled,
        @IsRunning,
        @MessageBrokerRequest
    )

END
ELSE
BEGIN

    SET @SchedulerID = (SELECT SchedulerID FROM Scheduler WHERE [Name] = @Name)
 
    UPDATE Scheduler 
    SET WorkflowClassAssembly = @WorkflowClassAssembly,
        WorkflowClassName = @WorkflowClassName,
	    [Enabled] = @Enabled,
        NextDate = @NextDate,
        ExpiryDate = @ExpiryDate,
        UM = @UM,
        NextQuantity = @NextQuantity,       
        CompanyID = @CompanyID,
        BrandID = @BrandID,
        [Login] = @Login,
        MessageBrokerRequest = @MessageBrokerRequest
    WHERE SchedulerID = @SchedulerID

END
GO

COMMIT