SET XACT_ABORT ON
BEGIN TRANSACTION

/*

- Add mapper: PutNotificationQueue

*/

-------------------------------------------- Update MapperWebApiWorkflow -------------------------------------------- 

IF NOT EXISTS (SELECT * FROM [MapperWebApiWorkflow]  WHERE 1=1
	AND [Controller] = 'Notifications'  
	AND [Action] = 'PutNotificationQueue'
	AND [CompanyID] = 1
	AND [WorkflowClassAssembly] = 'Aruba.Workflow.Notifications'
	AND [WorkflowClassName] = 'Aruba.Workflow.Notifications.Notifications.WFPutNotificationQueue'
	)
BEGIN PRINT 'Insert WFPutNotificationQueue in [MapperWebApiWorkflow]'
	INSERT INTO [dbo].[MapperWebApiWorkflow](
	[Controller], 
	[Action], 
	[CompanyID], 
	[WorkflowClassAssembly], 
	[WorkflowClassName]) 
	VALUES
	(
		'Notifications',
		'PutNotificationQueue',
		1,
		'Aruba.Workflow.Notifications',
		'Aruba.Workflow.Notifications.Notifications.WFPutNotificationQueue'
	)
END
ELSE
	BEGIN PRINT 'WFPutNotificationQueue already exists in table [MapperWebApiWorkflow]'
END



COMMIT
GO
-- SELECT * FROM [MapperWorkflowQueue] WHERE  WorkflowClassName LIKE '%Aruba.Workflow.Notifications.Notifications.WFSendNotification%'