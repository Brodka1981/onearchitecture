USE [ArubaRegistry]
GO


BEGIN TRANSACTION

DECLARE @operationsToDelete TABLE (OperationId INT)

INSERT INTO @operationsToDelete (
    OperationId
) 
SELECT
    OperationID
FROM Operations
WHERE ServiceName = 'FiberServiceOffer' AND OperationName = 'GetPurchaseContext'


DELETE FROM OperationPermissions WHERE OperationID IN (SELECT OperationId FROM @operationsToDelete)
DELETE FROM Operations WHERE OperationID IN (SELECT OperationId FROM @operationsToDelete)

COMMIT
