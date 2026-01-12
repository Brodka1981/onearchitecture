USE ArubaDelivery

SET XACT_ABORT ON

DECLARE @services TABLE (ServiceId INT, LoginId INT, LastCustomerDocumentId INT)

INSERT INTO @services
SELECT 
	FS.ServiceId, 
	S.LoginID,
	(
		SELECT TOP 1
			SCD.ServiceCustomerDocumentId
		FROM ServiceCustomerDocuments SCD
		WHERE 
			SCD.LoginId = S.LoginId
			AND SCD.ServiceCustomerDocumentStatusId NOT IN (1, 6, 7)
			AND (CASE WHEN EXISTS (SELECT 1 FROM ServiceCustomerDocumentFiles SCDF WHERE SCDF.ServiceCustomerDocumentFileTypeId = 2 AND SCDF.ServiceCustomerDocumentId = SCD.ServiceCustomerDocumentId) THEN 1 ELSE 0 END) = 0 -- non-MISE
		ORDER BY ServiceCustomerDocumentId DESC
	) AS LastCustomerDocumentId
FROM FiberServices FS
JOIN Services S ON S.ServiceID = FS.ServiceId
JOIN FiberServiceTypes FT ON FT.Id = FS.FiberServiceType
JOIN ConnectivityServiceStatuses CSS ON CSS.ConnectivityServiceStatusId = FS.ConnectivityServiceStatusId
WHERE FT.Code NOT IN ('FIBER_MISE_ALL') 
	AND CSS.[Name] IN ('WaitingForIdentityDocument', 'WaitingForIdentityDocumentValidation', 'IdentityDocumentValidationFailed')
	AND FS.ServiceCustomerDocumentId IS NULL

-- just for the debug purposes
DECLARE @debugResults TABLE (ServiceId INT, LoginId INT, DocumentId INT, DocumentStatus INT, DocumentExpirationDate DATETIME, AssignedNow BIT, IsAlreadyAssigned BIT)

INSERT INTO @debugResults
SELECT ServiceId, LoginId, NULL, NULL, NULL, NULL, NULL
FROM @services
WHERE LastCustomerDocumentId IS NULL

DECLARE @serviceId INT
DECLARE @loginId INT
DECLARE @documentId INT

BEGIN TRANSACTION

DECLARE serviceCursor CURSOR FOR
SELECT ServiceId, LoginId, LastCustomerDocumentId FROM @services WHERE LastCustomerDocumentId IS NOT NULL

OPEN serviceCursor
FETCH NEXT FROM serviceCursor INTO @serviceId, @loginId, @documentId

WHILE @@FETCH_STATUS = 0
BEGIN

	DECLARE @documentStatus INT = (
		SELECT ServiceCustomerDocumentStatusId
		FROM ServiceCustomerDocuments
		WHERE ServiceCustomerDocumentId = @documentId
	)

	DECLARE @documentExpirationDate DATETIME = (
		SELECT CAST(ExpirationDateOnUtc AS DATE)
		FROM ServiceCustomerDocuments
		WHERE ServiceCustomerDocumentId = @documentId
	)

	DECLARE @documentAssigned BIT = (
		SELECT CASE WHEN COUNT(1) > 0 THEN 1 ELSE 0 END
		FROM FiberServices 
		WHERE ServiceCustomerDocumentId = @documentId
	)

	DECLARE @result BIT

	IF @documentAssigned = 0 AND (@documentStatus = 2 OR @documentStatus = 3 AND @documentExpirationDate >= CAST(GETDATE() AS DATE)) -- not already assigned and waiting for validation or already valid
	BEGIN
		SET @result = 1

		UPDATE FiberServices SET ServiceCustomerDocumentId = @documentId WHERE ServiceId = @serviceId -- assign

		UPDATE ServiceCustomerDocumentRelatedServices SET ServiceCustomerDocumentId = @documentId WHERE ServiceTypeId = 38 AND ServiceId = @serviceId
		IF @@ROWCOUNT = 0
			INSERT INTO ServiceCustomerDocumentRelatedServices VALUES (@documentId, 38, @serviceId, 0, GETUTCDATE())
	END
	ELSE
	BEGIN
		SET @result = 0

		UPDATE FiberServices SET ConnectivityServiceStatusId = 9 WHERE ServiceId = @serviceId -- wait for new document
	END

	INSERT INTO @debugResults VALUES (@serviceId, @loginId, @documentId, @documentStatus, @documentExpirationDate, @result, @documentAssigned)

	FETCH NEXT FROM serviceCursor INTO @serviceId, @loginId, @documentId
END

CLOSE serviceCursor
DEALLOCATE serviceCursor

-- SELECT * FROM @debugResults ORDER BY LoginId
-- ROLLBACK

COMMIT
