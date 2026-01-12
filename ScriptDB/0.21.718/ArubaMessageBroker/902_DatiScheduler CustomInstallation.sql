USE [ArubaMessageBroker]
GO
 
BEGIN TRANSACTION
 
-- WFSchedulerConnectivityAutoRenew
DECLARE @SchedulerID INT,
        @Name NVARCHAR(250) = 'CONNECTIVITY_FIBER_PROCESS_CUSTOM_INSTALLATION_ORDER',
        @WorkflowClassAssembly VARCHAR(250) = 'Aruba.Workflow.Connectivity',
        @WorkflowClassName VARCHAR(250) = 'Aruba.Workflow.Connectivity.WFProcessFiberCustomInstallationOrder',
        @InitialDate DATETIME = DATEADD(HOUR, 3, CAST(CAST(GETDATE() AS DATE) AS DATETIME)),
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
		   "IsAsync":false,
		   "MessageId":null,
		   "ParentMessageId":null,
		   "WorkflowClassAssembly":null,
		   "WorkflowClassName":null,
		   "QueueConfigName":null,
		   "WorkflowParameters":[
			  {
				 "Name":"ProcessFiberCustomInstallationOrderParameter",
				 "Value":{
					"$type":"Aruba.Business.DTO.ProcessFiberCustomInstallationOrderParameter, Aruba.Business.DTO"
				 }
			  }
		   ],
		   "ReferenceId":null,
		   "ReferenceValue":null,
		   "ClientIP":"127.0.0.1",
		   "AppName":"Unit Test",
		   "SessionID":"2db866a5-9abf-4a06-a2b1-5e80f225f40f",
		   "RequestID":"3b8b466e-9d23-4610-8bd2-9726468f87b9",
		   "Controller":null,
		   "Action":null,
		   "Version":"0.1.23",
		   "UserContext":{
			  "UserID":null,
			  "UserName":"7423472@aruba.it",
			  "UserStatus":1,
			  "Provider":null,
			  "ProviderLogin":null,
			  "SubjectID":null,
			  "SubjectCode":"6487221",
			  "SubjectTypeID":4,
			  "SubjectType":4,
			  "SubjectStatusID":1,
			  "CompanyID":1,
			  "CompanyCode":"ARUBA",
			  "CompanyTypeID":2,
			  "CompanyType":2,
			  "CompanyStatusID":1,
			  "CompanyCompatibilityLevelId":2,
			  "CompanyCompatibilityLevel":2,
			  "CompanyCerberoCompanyId":1,
			  "ParentCompanyBrandID":null,
			  "ParentCompanyBrandCode":null,
			  "IDAnagraficaTechnorail":6487221,
			  "IDLoginTechnorail":6691054,
			  "UseCache":false
		   },
		   "Login":"7423472@aruba.it",
		   "CompanyID":1,
		   "IsVolatile":null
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