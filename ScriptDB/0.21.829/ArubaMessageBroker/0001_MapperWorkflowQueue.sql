use ArubaMessageBroker
go

declare @WorkflowClassAssembly varchar(max) = 'Aruba.Workflow.ArubaWF.Delivery'
declare @WorkflowClassName varchar(max) = 'Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFRenewSslCertificates'
declare @IsAsync bit = null
declare @ConfigQueueName varchar(max) = 'DeliverySslScheduler'


if (select count(*)
	from [MapperWorkflowQueue]  
	where [WorkflowClassName] =  @WorkflowClassName) = 0 	

	begin

		insert into [MapperWorkflowQueue]( 
			[WorkflowClassAssembly],
			[WorkflowClassName] ,
			[IsAsync],
			[ConfigQueueName])
		values(@WorkflowClassAssembly,
			@WorkflowClassName,
			@IsAsync,
			@ConfigQueueName)
	end
else
	begin

	update[MapperWorkflowQueue]
		set IsAsync = @IsAsync,
		ConfigQueueName = @ConfigQueueName
		where [WorkflowClassName] = @WorkflowClassName

	end

set @WorkflowClassName  = 'Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFRevokeSslCertificateOnSchedule'

if (select count(*)
	from [MapperWorkflowQueue]  
	where [WorkflowClassName] =  @WorkflowClassName) = 0 	

	begin

		insert into [MapperWorkflowQueue]( 
			[WorkflowClassAssembly],
			[WorkflowClassName] ,
			[IsAsync],
			[ConfigQueueName])
		values(@WorkflowClassAssembly,
			@WorkflowClassName,
			@IsAsync,
			@ConfigQueueName)
	end
else
	begin

	update[MapperWorkflowQueue]
		set IsAsync = @IsAsync,
		ConfigQueueName = @ConfigQueueName
		where [WorkflowClassName] = @WorkflowClassName

	end


set @WorkflowClassName  = 'Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFUninstallAndRevokeSslCertificate'

if (select count(*)
	from [MapperWorkflowQueue]  
	where [WorkflowClassName] =  @WorkflowClassName) = 0 	

	begin

		insert into [MapperWorkflowQueue]( 
			[WorkflowClassAssembly],
			[WorkflowClassName] ,
			[IsAsync],
			[ConfigQueueName])
		values(@WorkflowClassAssembly,
			@WorkflowClassName,
			@IsAsync,
			@ConfigQueueName)
	end
else
	begin

	update[MapperWorkflowQueue]
		set IsAsync = @IsAsync,
		ConfigQueueName = @ConfigQueueName
		where [WorkflowClassName] = @WorkflowClassName

	end

go
