USE [ArubaMessageBroker]
GO

DECLARE @SchedulerID INT,
        @Name NVARCHAR(250) = 'ESECURITY_SPID_REVOKE_EXPIRED_SERVICES',
        @WorkflowClassAssembly VARCHAR(250) = 'Aruba.Workflow.ESecurity',
        @WorkflowClassName VARCHAR(250) = 'Aruba.Workflow.ESecurity.Spid.WFRevokeExpiredSpidService',
        @InitialDate DATETIME = DATEADD(MINUTE, 8 * 60 + 1, CAST(CAST(GETDATE() AS DATE) AS DATETIME)),
        @ExpiryDate DATETIME = NULL,
        @UM CHAR(2) = 'HH',
        @NextQuantity INT = 8,
        @ConsoleID INT = 1,
        @CompanyID INT = 1,
        @BrandID INT = 2,
        @Login VARCHAR(64) = NULL,
        @Enabled BIT = 1,
        @IsRunning BIT = 0,
        @MessageBrokerRequest NVARCHAR(MAX) = '{
            "IsAsync": false,
            "MessageId": null,
            "ParentMessageId": null,
            "WorkflowClassAssembly": null,
            "WorkflowClassName": null,
            "QueueConfigName": null,
            "WorkflowParameters": [
                {
                    "Name": "RevokeSpidServices",
                    "Value": {
                        "$type": "Aruba.Business.DTO.RevokeSpidServices, Aruba.Business.DTO",
                        "OrderPaymentDeadlineDays": 7,
                        "StartingDateTime": "2024-07-20T00:00:00"
                    }
                }
            ],
            "ReferenceId": null,
            "ReferenceValue": null,
            "ClientIP": "127.0.0.1",
            "AppName": "SpidRevokeExpiredServices",
            "SessionID": "bd5ecc61-db37-4b2f-a73e-da1df86c4760",
            "RequestID": "7fbcb120-af9c-4d17-998d-534b8e0cecf3",
            "Controller": null,
            "Action": null,
            "Version": "0.1.0",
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
        InitialDate = @InitialDate,
        ExpiryDate = @ExpiryDate,
        UM = @UM,
        NextQuantity = @NextQuantity,       
        CompanyID = @CompanyID,
        BrandID = @BrandID,
        [Login] = @Login,
        [Enabled] = @Enabled,
        MessageBrokerRequest = @MessageBrokerRequest
    WHERE SchedulerID = @SchedulerID

END
GO