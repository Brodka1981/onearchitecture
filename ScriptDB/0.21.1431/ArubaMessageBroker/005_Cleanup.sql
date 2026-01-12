SET XACT_ABORT ON
BEGIN TRAN
GO

USE [ArubaMessageBroker]
GO

DELETE MapperWebApiWorkflow WHERE Controller ='FiberService' and [Action] = 'FiberServiceVoiceNPCancelActivation'

UPDATE MapperWebApiWorkflow
    SET [Action] = 'FiberServiceVoiceForceActivation',
        WorkflowClassName = 'Aruba.Workflow.Connectivity.WFFiberServiceVoiceForceActivation'
    WHERE Controller ='FiberService' and [Action] = 'FiberServiceVoiceNPForceActivation'

COMMIT TRAN
