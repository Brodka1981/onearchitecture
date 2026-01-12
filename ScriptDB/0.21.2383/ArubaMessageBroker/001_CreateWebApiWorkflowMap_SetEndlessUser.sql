SET XACT_ABORT ON
BEGIN TRAN
GO 

USE [ArubaMessageBroker]
GO

-- @Controller, @Action, @CompanyID, @WorkflowClassAssembly, @WorkflowClassName
EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'AdminCloud', 'SetEndlessUsers', null, 'Aruba.Workflow.Cloud', 'Aruba.Workflow.Cloud.WFSetEndlessUser'

COMMIT
GO
