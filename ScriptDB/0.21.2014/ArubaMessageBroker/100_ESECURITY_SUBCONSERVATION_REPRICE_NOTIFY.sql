USE [ArubaMessageBroker]
GO

SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

declare 
	@SchedulerID int,
	@Name nvarchar(250) = 'ESECURITY_SUBCONSERVATION_REPRICE_NOTIFY',
	@WorkflowClassAssembly	varchar(250) = 'Aruba.Workflow.ESecurity',
	@WorkflowClassName	varchar(250) = ' Aruba.Workflow.ESecurity.SubConservation.WFAutoRenewRepricingReminder',
	@InitialDate datetime = cast(convert(date,getutcdate()) as varchar(10)) + ' 01:50:00.000',
	@ExpiryDate	datetime = null,
	@UM	char(2) = 'DD',
	@NextQuantity	int = 1,
	--
	@ConsoleID	int = 1,
	@CompanyID	int = 1,
	@BrandID	int = 2,
	@Login	varchar(64) = null,
	@Enabled	bit = 1,
	@IsRunning	bit = 0,
	--
	@MessageBrokerRequest	nvarchar(max) = '
	{
	"IsAsync" : false,
	"MessageId" : null,
	"ParentMessageId" : null,
	"WorkflowClassAssembly" : null,
	"WorkflowClassName" : null,
	"QueueConfigName" : null,
	"WorkflowParameters" : [{
			"Name" : "AutoRenewRepricingReminderSetup",
			"Value" : {
				"$type" : "Aruba.Business.DTO.AutoRenewRepricingReminderSetup, Aruba.Business.DTO",
				"DayReminder": 37,
				"TemplateMail": "AutoRenew-Repricing-37",
				"Language": "it",
				"ServiceStatues": [ 2 ],
				"RepriceDate": "2024-11-11",
			}
		}
	],
	"ReferenceId" : null,
	"ReferenceValue" : null,
	"ClientIP" : "127.0.0.1",
	"AppName" : "Unit Test",
	"SessionID" : "10a590fc-87ce-4c34-911b-cf9a27df7261",
	"RequestID" : "b42ef926-0d9e-4757-ad29-dd89ecfd26e1",
	"Controller" : null,
	"Action" : null,
	"Version" : "0.1",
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
	"Login" : "admin-cart@aruba.it",
	"CompanyID" : 1
}';


select @SchedulerID = SchedulerID
from [ArubaMessageBroker].[dbo].[Scheduler]
where Name = @Name

-- START TRANSACTION
PRINT 'START TRANSACTION'
BEGIN TRAN

BEGIN TRY

if @SchedulerID is null begin

	PRINT 'INSERT'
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
	VALUES(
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
		@MessageBrokerRequest)

			select * from [ArubaMessageBroker].[dbo].[Scheduler] WHERE SchedulerID = @SchedulerID

end
else begin
	
	PRINT 'UPDATE'
	update Scheduler set
		WorkflowClassName = @WorkflowClassName,
		ExpiryDate = @ExpiryDate,
		UM = @UM,
		NextQuantity = @NextQuantity,
		InitialDate = @InitialDate,
		Enabled = @Enabled,
		MessageBrokerRequest = @MessageBrokerRequest
	where SchedulerID = @SchedulerID
END

	IF(@@TRANCOUNT > 0)
	BEGIN
		PRINT 'COMMIT'		
		COMMIT

	END
	

END TRY
BEGIN CATCH

	IF(@@TRANCOUNT > 0)
	BEGIN
		PRINT 'ROLLBACK'
		PRINT 'ERROR :' + ERROR_MESSAGE()
		ROLLBACK
	END

END CATCH

--select * from [ArubaMessageBroker].[dbo].[Scheduler] WHERE Name = @Name