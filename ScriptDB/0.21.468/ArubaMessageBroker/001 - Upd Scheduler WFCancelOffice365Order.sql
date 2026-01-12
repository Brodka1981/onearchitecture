set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

declare @SchedulerID int,
	@Name nvarchar(250) = 'OFFICE365_CANCEL_EXPIRED_ORDERS',
	
	@MessageBrokerRequest	nvarchar(max) = '{
	"IsAsync": false,
	"MessageId": null,
	"ParentMessageId": null,
	"WorkflowClassAssembly": null,
	"WorkflowClassName": null,
	"QueueConfigName": null,
	"WorkflowParameters": [{
		"Name": "WFCancelOffice365OrdersRequest",
		"Value": {
			"$type": "Aruba.Business.DTO.WFCancelOffice365OrdersRequest, Aruba.Business.DTO",
			"DaysFromOrder": 90
		}
	}],
	"ReferenceId": null,
	"ReferenceValue": null,
	"ClientIP": "127.0.0.1",
	"AppName": "Scheduler-Office365",
	"SessionID": "60855662-92a9-4330-a635-3174e9bc29e9",
	"RequestID": "92e2715f-f8fc-45b6-bd52-5c8881d91551",
	"Controller": null,
	"Action": null,
	"Version": "1.0",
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
select @SchedulerID = SchedulerID
from [ArubaMessageBroker].[dbo].[Scheduler]
where Name = @Name

update Scheduler set	
	MessageBrokerRequest = @MessageBrokerRequest, Enabled = 1
where SchedulerID = @SchedulerID

go

commit tran
