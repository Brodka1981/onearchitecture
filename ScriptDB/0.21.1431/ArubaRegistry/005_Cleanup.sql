SET XACT_ABORT ON
BEGIN TRAN
GO

USE [ArubaRegistry]
GO

DELETE OperationPermissions WHERE OperationID = (SELECT OperationID FROM Operations WHERE ServiceName ='FiberService' and OperationName = 'FiberServiceVoiceNPCancelActivation')
DELETE Operations WHERE ServiceName ='FiberService' and OperationName = 'FiberServiceVoiceNPCancelActivation'

DELETE OperationPermissions WHERE OperationID = (SELECT OperationID FROM Operations WHERE ServiceName ='FiberService' and OperationName = 'FiberServiceVoiceNPForceActivation')
DELETE Operations WHERE ServiceName ='FiberService' and OperationName = 'FiberServiceVoiceNPForceActivation'

COMMIT TRAN
