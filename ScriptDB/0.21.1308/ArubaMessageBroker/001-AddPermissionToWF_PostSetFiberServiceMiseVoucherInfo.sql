USE [ArubaMessageBroker]
GO

DECLARE @RC int
DECLARE @Controller varchar(50) = 'FiberService'
DECLARE @Action varchar(50) ='PostSetFiberServiceMiseVoucherInfo'
DECLARE @CompanyID INT =1
DECLARE @WorkflowClassAssembly varchar(250) ='Aruba.Workflow.Connectivity'
DECLARE @WorkflowClassName varchar(250) ='Aruba.Workflow.Connectivity.WFUpdateFiberServiceMiseVoucherInfo'

-- TODO: impostare qui i valori dei parametri.

EXECUTE @RC = [dbo].[USP_AddOrUpdate_MapperWebApiWorkflow]
@Controller
,@Action
,@CompanyID
,@WorkflowClassAssembly
,@WorkflowClassName
GO