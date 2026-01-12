USE [ArubaMessageBroker]
GO
 
BEGIN TRANSACTION

-- WFCustomerDocumentConservation
DECLARE @SchedulerID INT,
        @Name NVARCHAR(250) = 'CUSTOMER_DOCUMENT_CONSERVATION_PROCESS',
        @WorkflowClassAssembly VARCHAR(250) = 'Aruba.Workflow.ArubaWF',
        @WorkflowClassName VARCHAR(250) = 'Aruba.Workflow.ArubaWF.CustomerDocument.WFCustomerDocumentConservation',
        @InitialDate DATETIME = DATEADD(HOUR, 1, CAST(CAST(GETDATE() AS DATE) AS DATETIME)),
        @ExpiryDate DATETIME = NULL,
        @UM CHAR(2) = 'DD',
        @NextQuantity INT = 1,
        --
        @ConsoleID INT = 1,
        @CompanyID INT = 1,
        @BrandID INT = 2,
        @Login VARCHAR(64) = NULL,
        @Enabled BIT = 1,
        @IsRunning BIT = 0,
        --
        @MessageBrokerRequest NVARCHAR(MAX) = '{
            "IsAsync": false,
            "MessageId": null,
            "ParentMessageId": null,
            "WorkflowClassAssembly": null,
            "WorkflowClassName": null,
            "QueueConfigName": null,
            "WorkflowParameters": [{ 
                "Name": "ProcessDocumentConservationRequest",
                "Value": {
                    "$type": "Aruba.Business.DTO.ProcessDocumentConservationRequest, Aruba.Business.DTO"
                    }
            }],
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
                "Provider" : null,
                "ProviderLogin" : null,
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


-- WFDeleteCustomerDocument
DECLARE @SchedulerID INT,
        @Name NVARCHAR(250) = 'CUSTOMER_DOCUMENT_DELETE_PROCESS',
        @WorkflowClassAssembly VARCHAR(250) = 'Aruba.Workflow.ArubaWF',
        @WorkflowClassName VARCHAR(250) = 'Aruba.Workflow.ArubaWF.CustomerDocument.WFDeleteCustomerDocument',
        @InitialDate DATETIME = DATEADD(HOUR, 1, CAST(CAST(GETDATE() AS DATE) AS DATETIME)),
        @ExpiryDate DATETIME = NULL,
        @UM CHAR(2) = 'DD',
        @NextQuantity INT = 1,
        --
        @ConsoleID INT = 1,
        @CompanyID INT = 1,
        @BrandID INT = 2,
        @Login VARCHAR(64) = NULL,
        @Enabled BIT = 1,
        @IsRunning BIT = 0,
        --
        @MessageBrokerRequest NVARCHAR(MAX) = '{
            "IsAsync": false,
            "MessageId": null,
            "ParentMessageId": null,
            "WorkflowClassAssembly": null,
            "WorkflowClassName": null,
            "QueueConfigName": null,
            "WorkflowParameters": [{ 
                "Name": "ProcessDeleteCustomerDocumentRequest",
                "Value": {
                    "$type": "Aruba.Business.DTO.ProcessDeleteCustomerDocumentRequest, Aruba.Business.DTO",
                    "DaysAfterDelete": 365
                    }
            }],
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
                "Provider" : null,
                "ProviderLogin" : null,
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