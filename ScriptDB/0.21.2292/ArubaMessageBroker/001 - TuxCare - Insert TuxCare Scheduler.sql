Use ArubaMessageBroker
GO

DECLARE @SchedulerCode nvarchar(50) = 'DCSERVICE_TUXCARE_DEQUEUER'
DECLARE @Brand int
DECLARE @Company int
DECLARE @SchedulerID int

SELECT @Brand = BrandId, @Company = OwnerSubjectId FROM ArubaCommSys.dbo.COMM_Brands where Name = 'Aruba'

IF NOT EXISTS (select 1 from Scheduler where Name = @SchedulerCode)
BEGIN

	select @SchedulerID = MAX(SchedulerID)
	from [ArubaMessageBroker].[dbo].[Scheduler]
	
	set @SchedulerID = isnull(@SchedulerID, 0) + 1

	INSERT INTO Scheduler(SchedulerID, Name, ConsoleID, CompanyID, BrandID, WorkflowClassAssembly, WorkflowClassName, MessageBrokerRequest, Enabled, InitialDate, UM, NextQuantity)
	VALUES(@SchedulerID, @SchedulerCode, 1, @Company, @Brand, 'Aruba.Workflow.ArubaWF.DcServices', 'Aruba.Workflow.ArubaWF.DcServices.WFProcessSDTuxCareELS', '{"IsAsync":false,"MessageId":null,"ParentMessageId":null,"WorkflowClassAssembly":null,"WorkflowClassName":null,"QueueConfigName":null,"WorkflowParameters":[{"Name":"ProcessSDTuxCareELSParameter","Value":{"$type":"Aruba.Business.DTO.ProcessSDTuxCareELSParameter, Aruba.Business.DTO","ELSCostTreshold":50.0}}],"ReferenceId":null,"ReferenceValue":null,"ClientIP":"127.0.0.1","AppName":"Scheduler","SessionID":null,"RequestID":null,"Controller":null,"Action":null,"Version":null,"UserContext": {"CompanyCerberoCompanyId": 1,"CompanyCode": "ARUBA","CompanyCompatibilityLevel": 2,"CompanyCompatibilityLevelId": 2,"CompanyID": 1,"CompanyStatusID": 1,"CompanyType": 2,"CompanyTypeID": 2,"IDAnagraficaTechnorail": null,"ParentCompanyBrandCode": "PLATFORM","ParentCompanyBrandID": 0,"SubjectCode": "ARUBA","SubjectID": 1,"SubjectStatusID": 1,"SubjectType": 2,"SubjectTypeID": 2,"UseCache": false,"UserID": 2,"UserName": "admin-cart@aruba.it","UserStatus": 1},"Login":"admin-cart@aruba.it","CompanyID":1,"IsVolatile":null}', 1, DATEADD(hour, 1, CAST(CAST(DATEADD(day, 1, GETDATE()) as DATE) AS DATETIME)), 'DD', 1)
END
GO