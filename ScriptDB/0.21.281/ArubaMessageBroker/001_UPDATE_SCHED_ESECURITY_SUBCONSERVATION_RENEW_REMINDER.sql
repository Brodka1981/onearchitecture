SET XACT_ABORT ON
BEGIN TRAN
GO

USE [ArubaMessageBroker]
GO

DECLARE @SchedulerID INT,
	@Name NVARCHAR(250) = 'ESECURITY_SUBCONSERVATION_RENEW_REMINDER',
	@WorkflowClassAssembly VARCHAR(250) = 'Aruba.Workflow.ESecurity',
	@WorkflowClassName VARCHAR(250) = 'Aruba.Workflow.ESecurity.WFOrder.WFServiceRenewRemainder',
	@InitialDate DATETIME = '2017-10-06 00:30:00.000',
	@ExpiryDate	DATETIME = null,
	@UM	CHAR(2) = 'DD',
	@NextQuantity INT = 1,
	--
	@ConsoleID	INT = 1,
	@CompanyID	INT = 1,
	@BrandID	INT = 2,
	@Login	VARCHAR(64) = null,
	@Enabled	BIT = 1,
	@IsRunning	BIT = 0,
	--
	@MessageBrokerRequest NVARCHAR(max) = '
{
			  "IsAsync": false,
			  "MessageId": null,
			  "ParentMessageId": null,
			  "WorkflowClassAssembly": null,
			  "WorkflowClassName": null,
			  "QueueConfigName": null,
			  "WorkflowParameters": [
				{
				  "Name": "RenewRemainderSetup",
				  "Value": {
					"$type" : "Aruba.Business.DTO.RenewRemainderSetup, Aruba.Business.DTO",
					"ClassOfServiceID": 24,
					"PerformPec" : false,
					"Intervals": [
					  {
						"Days": 60,
						"IsExpired": false,
						"OverrideStatuses": null
					  },
					  {
						"Days": 45,
						"IsExpired": false,
						"OverrideStatuses": null
					  },
					  {
						"Days": 30,
						"IsExpired": false,
						"OverrideStatuses": null
					  },
					  {
						"Days": 15,
						"IsExpired": false,
						"OverrideStatuses": null
					  },
					  {
						"Days": 7,
						"IsExpired": false,
						"OverrideStatuses": null
					  },
					  {
						"Days": 2,
						"IsExpired": false,
						"OverrideStatuses": null
					  },		 
					  {
						"Days": 20,
						"IsExpired": true,
						"OverrideStatuses": null
					  },
					  {
						"Days": 45,
						"IsExpired": true,
						"OverrideStatuses": null
					  }
					],
					"RenewRemainders": null
				  }
				}
			  ],
			  "ReferenceId": null,
			  "ReferenceValue": null,
			  "ClientIP": "127.0.0.1",
			  "AppName": "SubConservationRenewRemainder",
			  "SessionID": "FCCE0430-FC69-4B3A-B485-703F86495F17",
			  "RequestID": "8E349041-957D-47BD-8390-97287A3630BC",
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
	
-------	

SELECT @SchedulerID = SchedulerID
  FROM [ArubaMessageBroker].[dbo].[Scheduler]
 WHERE Name = @Name

IF @SchedulerID IS NULL 
BEGIN
	SELECT @SchedulerID = MAX(SchedulerID)
	FROM [ArubaMessageBroker].[dbo].[Scheduler]
	
	SET @SchedulerID = isnull(@SchedulerID, 0) + 1
	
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

COMMIT TRAN
