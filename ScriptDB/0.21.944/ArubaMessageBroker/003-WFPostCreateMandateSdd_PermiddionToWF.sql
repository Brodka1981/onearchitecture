USE [ArubaMessageBroker]
GO

DECLARE @RC int
DECLARE @Controller varchar(50) = 'Payment'
DECLARE @Action varchar(50) ='PostCreateMandateSdd'
DECLARE @CompanyID INT =1
DECLARE @WorkflowClassAssembly varchar(250) ='Aruba.Workflow.ArubaWF'
DECLARE @WorkflowClassName varchar(250) ='Aruba.Workflow.ArubaWF.WFPayment.WFPostCreateMandateSdd'

-- TODO: impostare qui i valori dei parametri.

EXECUTE @RC = [dbo].[USP_AddOrUpdate_MapperWebApiWorkflow]
@Controller
,@Action
,@CompanyID
,@WorkflowClassAssembly
,@WorkflowClassName
GO