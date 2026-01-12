USE ArubaMessageBroker
GO

SET XACT_ABORT ON

BEGIN TRANSACTION

DECLARE @dateNextDay DATETIME = CAST(GETDATE() + 1 AS DATE) 

DECLARE @SchedulerID INT,
	@Name NVARCHAR(250) = 'SMS_ENCRYPTTRENDOOPASSWORDS',
	@WorkflowClassAssembly VARCHAR(250) = 'Aruba.Workflow.Sms',
	@WorkflowClassName VARCHAR(250) = 'Aruba.Workflow.Sms.WFEncryptTrendooPasswords',
	@InitialDate DATETIME = getdate(),
	@ExpiryDate DATETIME = dateadd(hh, 1, getdate()),
	@UM CHAR(2) = 'DD',
	@NextQuantity INT = 1,
	@ConsoleID INT = 1,
	@CompanyID INT = 1,
	@BrandID INT = 2,
	@Login VARCHAR(64) = NULL,
	@Enabled BIT = 1,
	@IsRunning BIT = 0,
	@MessageBrokerRequest NVARCHAR(MAX) = '
	{
		"IsAsync": false,
		"MessageId": null,
		"ParentMessageId": null,
		"WorkflowClassAssembly": null,
		"WorkflowClassName": null,
		"QueueConfigName": null,
		"WorkflowParameters": [{
			"Name": "Boolean",
			"Value": true
		}],
		"ReferenceId": null,
		"ReferenceValue": null,
		"ClientIP": "127.0.0.1",
		"AppName": "Unit Test",
		"SessionID": "a6e35146-b321-4806-a54a-ffe8cdd2262b",
		"RequestID": "d003c22b-58b6-4272-861c-41f042421c14",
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

SELECT @SchedulerID = SchedulerID
FROM [ArubaMessageBroker].[dbo].[Scheduler]
WHERE Name = @Name

IF @SchedulerID IS NULL
BEGIN
	SELECT @SchedulerID = MAX(SchedulerID)
	FROM [ArubaMessageBroker].[dbo].[Scheduler]
	
	SET @SchedulerID = ISNULL(@SchedulerID, 0) + 1
	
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
END
ELSE
BEGIN
	UPDATE Scheduler SET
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
	WHERE SchedulerID = @SchedulerID
END
GO

COMMIT
GO