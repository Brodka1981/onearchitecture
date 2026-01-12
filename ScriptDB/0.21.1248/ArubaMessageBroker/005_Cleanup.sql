SET XACT_ABORT ON
BEGIN TRAN
GO

USE [ArubaMessageBroker]
GO

DELETE FROM MapperWebApiWorkflow WHERE Controller = 'FiberService' AND [Action] = 'FiberServiceVoiceActivate'
DELETE FROM MapperWebApiWorkflow WHERE Controller = 'FiberService' AND [Action] = 'FiberServiceVoiceStartDeactivation'
DELETE FROM MapperWebApiWorkflow WHERE Controller = 'FiberService' AND [Action] = 'FiberServiceVoiceDeactivate'

UPDATE MapperWebApiWorkflow
    SET [Action] = 'FiberServiceVoiceStartActivation'
    WHERE Controller ='FiberService' and [Action] = 'FiberServiceVoiceActivation'

COMMIT TRAN
