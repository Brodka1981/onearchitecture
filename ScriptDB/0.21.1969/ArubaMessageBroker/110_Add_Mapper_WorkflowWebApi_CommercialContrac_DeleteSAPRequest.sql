USE [ArubaMessageBroker]
GO

DECLARE @RC int
DECLARE @Controller varchar(50) = 'CommercialContract'
DECLARE @Action varchar(50) ='DeleteSAPRequest'
DECLARE @CompanyID INT =1
DECLARE @WorkflowClassAssembly varchar(250) ='Aruba.Workflow.Operator'
DECLARE @WorkflowClassName varchar(250) ='Aruba.Workflow.Operator.WFCommercialContractFromSAPDeleteRequest'

-- TODO: impostare qui i valori dei parametri.

EXECUTE @RC = [dbo].[USP_AddOrUpdate_MapperWebApiWorkflow] 
   @Controller
  ,@Action
  ,@CompanyID
  ,@WorkflowClassAssembly
  ,@WorkflowClassName
GO


