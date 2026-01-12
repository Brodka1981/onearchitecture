USE [ArubaMessageBroker]
GO

SET NOCOUNT ON;

SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

DECLARE @ID INT = NULL,
	@NextQuantity INT = 2,
        @Message VARCHAR(MAX) = '
{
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
				"OrderPaymentDeadlineDays": 6,
				"StartingDateTime": "2024-06-20T00:00:00",
				"MaxServicesToRevoke": 1000,
				"DayFromNoteToSkip": 8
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
}';

	SELECT @ID = SchedulerID 
	  FROM [ArubaMessageBroker].[dbo].[Scheduler] 
	 WHERE Name = 'ESECURITY_SPID_REVOKE_EXPIRED_SERVICES'

IF (@ID IS NULL OR @ID <= 0)
BEGIN
	PRINT 'ESECURITY_SPID_REVOKE_EXPIRED_SERVICES NOT FOUUND'
END			  

BEGIN TRAN

BEGIN TRY

	UPDATE [ArubaMessageBroker].[dbo].[Scheduler] 
	   SET MessageBrokerRequest = @Message , NextQuantity = @NextQuantity
	 WHERE SchedulerID = @ID

END TRY 
BEGIN CATCH

	PRINT CONCAT('ERROR: ' , ERROR_MESSAGE() )
	
	IF(@@TRANCOUNT > 0)
	BEGIN
		PRINT 'ROLLBACK'
		ROLLBACK
	END
	
END CATCH

IF(@@TRANCOUNT > 0)
BEGIN
	PRINT 'COMMIT'
	COMMIT
END