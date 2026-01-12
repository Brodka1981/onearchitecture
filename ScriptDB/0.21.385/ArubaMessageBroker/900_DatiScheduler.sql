USE [ArubaMessageBroker]
GO

BEGIN TRANSACTION

-- UPDATE WFSendOrdersOceanoTechnorail
DECLARE 
		@MessageBrokerRequest NVARCHAR(MAX) = '{
			"IsAsync": false,
			"MessageId": null,
			"ParentMessageId": null,
			"WorkflowClassAssembly": null,
			"WorkflowClassName": null,
			"QueueConfigName": null,
			"WorkflowParameters": [
				{
					"Name": "WFSendOrdersOceanoTechnorail_Request",
					"Value": {
						"$type": "Aruba.Business.DTO.WFSendOrdersOceanoTechnorail_Request, Aruba.Business.DTO",
						"MaxOrdersToProcess": 400,
						"MinDateToProcess": "2018-06-01T00:00:00",
						"ProcessingLatencyDays": 3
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

UPDATE Scheduler 
SET MessageBrokerRequest = @MessageBrokerRequest
WHERE SchedulerID = (SELECT SchedulerID FROM [ArubaMessageBroker].[dbo].[Scheduler] WHERE [Name] = 'COMMERCIALCONTRACTS_SENDORDERSOCEANOTECHNORAIL')

GO

COMMIT