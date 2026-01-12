USE [ArubaRegistry]
GO

SET XACT_ABORT ON
GO


BEGIN TRANSACTION

DELETE OperationPermissions
FROM OperationPermissions OP
JOIN Operations O ON O.OperationID = OP.OperationID
WHERE O.ServiceName = 'FiberService' AND O.OperationName IN ('GetKits', 'GetRadiusProfiles')

DELETE FROM Operations
WHERE ServiceName = 'FiberService' AND OperationName IN ('GetKits', 'GetRadiusProfiles')

COMMIT
