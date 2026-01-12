USE [ArubaMessageBroker]

GO

DECLARE @RC INT
DECLARE @Controller VARCHAR(50) = 'Customer'
DECLARE @Action VARCHAR(50) ='PostSimpleCustomer'
DECLARE @CompanyID INT =1
DECLARE @WorkflowClassAssembly VARCHAR(250) ='Aruba.Workflow.ArubaWF'
DECLARE @WorkflowClassName VARCHAR(250) ='Aruba.Workflow.ArubaWF.WFCustomer.WFRegisterSimpleCustomer'

EXECUTE @RC = [dbo].[Usp_addorupdate_mapperwebapiworkflow]
  @Controller,
  @Action,
  @CompanyID,
  @WorkflowClassAssembly,
  @WorkflowClassName

GO
