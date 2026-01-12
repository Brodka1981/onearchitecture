   use ArubaMessageBroker   

  IF NOT EXISTS (SELECT * FROM ArubaMessageBroker.dbo.[MapperWorkflowQueue]
                   WHERE WorkflowClassName = 'Aruba.Workflow.ArubaWF.DcServices.WFOrder.WFSendMailForCancelOrder')
   BEGIN
       INSERT INTO ArubaMessageBroker.dbo.[MapperWorkflowQueue]  (IsAsync, CompanyID, WorkflowClassAssembly, WorkflowClassName, configqueuename)
       VALUES (1, NULL, 'Aruba.Workflow.ArubaWF.DcServices', 'Aruba.Workflow.ArubaWF.DcServices.WFOrder.WFSendMailForCancelOrder', 'DcServicesAsync')
   END