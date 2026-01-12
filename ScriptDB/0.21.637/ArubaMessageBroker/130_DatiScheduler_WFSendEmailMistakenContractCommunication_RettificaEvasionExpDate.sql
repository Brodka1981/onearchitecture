USE [ArubaMessageBroker]
GO

BEGIN TRANSACTION
-- WFSendEmailMistakenContractCommunication
DECLARE @SchedulerID INT,
		@Name NVARCHAR(250) = 'COMMERCIALCONTRACTS_RETTIFICAEVASIONEXPDATE',
		@WorkflowClassAssembly VARCHAR(250) = 'Aruba.Workflow.Operator',
		@WorkflowClassName VARCHAR(250) = 'Aruba.Workflow.Operator.WFSendEmailMistakenContractCommunication',
        @InitialDate DATETIME = DATEADD(HH, DATEPART(HH,DATEADD(HH,1,GETDATE())), CONVERT(DATETIME,(CONVERT(DATE, GETDATE())))),
        @ExpiryDate DATETIME = DATEADD(DD,1,DATEADD(HH, DATEPART(HH,DATEADD(HH,1,GETDATE())), CONVERT(DATETIME,(CONVERT(DATE, GETDATE()))))),
		@UM CHAR(2) = 'MI',
		@NextQuantity INT = 30,
		--
		@ConsoleID INT = 1,
		@CompanyID INT = 1,
		@BrandID INT = 2,
		@Login VARCHAR(64) = NULL,
		@Enabled BIT = 1,
		@IsRunning BIT = 0,
		--
		@MessageBrokerRequest NVARCHAR(MAX)=NULL,
		@MaxDate NVARCHAR(19)

		SET @MaxDate=CONVERT(NVARCHAR(4),DATEPART(YYYY,@ExpiryDate))+'-'+
					SUBSTRING(CONVERT(NVARCHAR(3),100+DATEPART(MM,@ExpiryDate)),2,2)+'-'+
					SUBSTRING(CONVERT(NVARCHAR(3),100+DATEPART(DD,@ExpiryDate)),2,2)+'T23:59:59'

		SET @MessageBrokerRequest= '{
			"IsAsync": false,
			"MessageId": null,
			"ParentMessageId": null,
			"WorkflowClassAssembly": null,
			"WorkflowClassName": null,
			"QueueConfigName": null,
			"WorkflowParameters": [
				{
					"Name": "WFSendEmailMistakenContractCommunication_Request",
					"Value": {
						"$type": "Aruba.Business.DTO.WFSendEmailMistakenContractCommunication_Request, Aruba.Business.DTO",
						"OperationType": "RettificaEvasionExpDate",
						"MaxCommunicationsToProcess": 200,
						"MinDateToProcess": "2019-06-01T00:00:00",
						"MaxDateToProcess": "'+@MaxDate+'"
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

IF NOT EXISTS (SELECT 1 FROM [ArubaMessageBroker].[dbo].[Scheduler] WHERE [Name] = @Name)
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
	SET @SchedulerID = (SELECT SchedulerID FROM [ArubaMessageBroker].[dbo].[Scheduler] WHERE [Name] = @Name)

	UPDATE Scheduler 
	SET WorkflowClassAssembly = @WorkflowClassAssembly,
		WorkflowClassName = @WorkflowClassName,
		ExpiryDate = @ExpiryDate,
		UM = @UM,
		NextQuantity = @NextQuantity,		
		CompanyID = @CompanyID,
		BrandID = @BrandID,
		Login = @Login,
		Enabled=@Enabled,
		MessageBrokerRequest = @MessageBrokerRequest
	WHERE SchedulerID = @SchedulerID
END
GO

COMMIT