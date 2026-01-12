 USE [ArubaMessageBroker]
GO
 BEGIN
   IF NOT EXISTS (SELECT * FROM [ArubaMessageBroker].[dbo].[MapperWebApiWorkflow] 
                   WHERE Action = 'PutCustomerArea')
   BEGIN
       INSERT INTO [ArubaMessageBroker].[dbo].[MapperWebApiWorkflow] (Controller, Action, CompanyID, WorkflowClassAssembly, WorkflowClassName)
       VALUES ('Customer','PutCustomerArea',null,'Aruba.Workflow.ArubaWF','Aruba.Workflow.ArubaWF.WFCustomer.WFUpdateCustomer')
   END
END