USE [ArubaRegistry]
GO

SET XACT_ABORT ON
GO

BEGIN TRANSACTION

DELETE OperationPermissions
FROM OperationPermissions OP
JOIN Operations O ON O.OperationID = OP.OperationID
WHERE O.ServiceName = 'FiberVlanManagement' AND O.OperationName IN ('GetPopsPassive', 'ImportPopsPassive')

DELETE FROM Operations
WHERE ServiceName = 'FiberVlanManagement' AND OperationName IN ('GetPopsPassive', 'ImportPopsPassive')

COMMIT TRANSACTION