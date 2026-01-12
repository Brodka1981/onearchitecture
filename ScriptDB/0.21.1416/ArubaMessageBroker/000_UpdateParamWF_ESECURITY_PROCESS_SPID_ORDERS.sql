USE ArubaMessageBroker
GO

DECLARE @Name nvarchar(100) = 'ESECURITY_PROCESS_SPID_ORDERS',
 @MessageBrokerRequest nvarchar(max) = '{
	"IsAsync": false,
	"MessageId": null,
	"ParentMessageId": null,
	"WorkflowClassAssembly": null,
	"WorkflowClassName": null,
	"QueueConfigName": null,
	"WorkflowParameters": [
		{
			"Name": "ProcessSpidOrders",
			"Value": {
				"$type": "Aruba.Business.DTO.ProcessSpidOrders, Aruba.Business.DTO",
				"AfterDaysToBlock": 4
			}
		}
	],
	"ReferenceId": null,
	"ReferenceValue": null,
	"ClientIP": "127.0.0.1",
	"AppName": "ESECURITY_PROCESS_SPID_ORDERS",
	"SessionID": "4edc34ae-54a8-4632-a400-fff91ef5ed49",
	"RequestID": "48597afe-50bb-4bf4-ac2c-1b1578e5814e",
	"Controller": null,
	"Action": null,
	"Version": "0.1.23",
	"UserContext": {
		"UserID": 23,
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
}';

IF ( EXISTS(SELECT 1 FROM [dbo].[Scheduler] WHERE Name= @Name) )
BEGIN

	UPDATE [dbo].[Scheduler] 
	SET [MessageBrokerRequest] = @MessageBrokerRequest
	WHERE  Name= @Name		

PRINT('UPDATED');
END
GO