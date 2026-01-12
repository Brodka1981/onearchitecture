use ArubaMessageBroker
if  NOT EXISTS(
	select * 
	from  ArubaMessageBroker.dbo.MapperWebApiWorkflow 
	where [Action] = 'CreateDossier'
)
	BEGIN
		Insert into ArubaMessageBroker.dbo.MapperWebApiWorkflow
		values('ChangeDataNoAuthOnline','CreateDossier',Null,'Aruba.Workflow.Operator','Aruba.Workflow.Operator.WFChangeDataNoAuthOnline.WFCreateDossier')
	END
Go
if  NOT EXISTS(
	select * 
	from  ArubaMessageBroker.dbo.MapperWebApiWorkflow 
	where [Action] = 'UpdateDossier'
)
	BEGIN
		Insert into ArubaMessageBroker.dbo.MapperWebApiWorkflow
		values('ChangeDataNoAuthOnline','UpdateDossier',Null,'Aruba.Workflow.Operator','Aruba.Workflow.Operator.WFChangeDataNoAuthOnline.WFUpdateDossier')
	END
Go
if  NOT EXISTS(
	select * 
	from  ArubaMessageBroker.dbo.MapperWebApiWorkflow 
	where [Action] = 'DeleteDossier'
)
	BEGIN
		Insert into ArubaMessageBroker.dbo.MapperWebApiWorkflow
		values('ChangeDataNoAuthOnline','DeleteDossier',Null,'Aruba.Workflow.Operator','Aruba.Workflow.Operator.WFChangeDataNoAuthOnline.WFDeleteDossier')
	END
Go
if  NOT EXISTS(
	select * 
	from  ArubaMessageBroker.dbo.MapperWebApiWorkflow 
	where [Action] = 'SetIdsTransactionStatus'
)
	BEGIN
		Insert into ArubaMessageBroker.dbo.MapperWebApiWorkflow
		values('ChangeDataNoAuthOnline','SetIdsTransactionStatus',Null,'Aruba.Workflow.Operator','Aruba.Workflow.Operator.WFChangeDataNoAuthOnline.WFSetIdsTransactionStatus')
	END