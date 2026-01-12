USE [ArubaRegistry]
GO

DELETE FROM OperationPermissions WHERE OperationID = (SELECT OperationID FROM Operations WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceActivate')
DELETE FROM OperationPermissions WHERE OperationID = (SELECT OperationID FROM Operations WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceStartDeactivation')
DELETE FROM OperationPermissions WHERE OperationID = (SELECT OperationID FROM Operations WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceDeactivate')

DELETE FROM Operations WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceActivate'
DELETE FROM Operations WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceStartDeactivation'
DELETE FROM Operations WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceDeactivate'

IF EXISTS (SELECT 1 FROM Operations WHERE ServiceName='FiberService' AND OperationName = 'FiberServiceVoiceActivation')
BEGIN
	DELETE FROM OperationPermissions WHERE OperationID = (SELECT OperationID FROM Operations WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceStartActivation')
	DELETE FROM Operations WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceStartActivation'
END

UPDATE Operations
    SET OperationName = 'FiberServiceVoiceStartActivation'
    WHERE ServiceName ='FiberService' and OperationName = 'FiberServiceVoiceActivation'
