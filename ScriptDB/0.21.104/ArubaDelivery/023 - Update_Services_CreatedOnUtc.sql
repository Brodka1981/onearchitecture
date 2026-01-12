USE ArubaDelivery
GO

SET XACT_ABORT ON
BEGIN TRAN

IF EXISTS (select * from sys.columns where Name = N'CreatedOnUtc' and Object_ID = Object_ID(N'Office365Services'))
BEGIN
	DECLARE @queryServices NVARCHAR(1000) = N'
	UPDATE s
	SET s.CreatedOnUtc = o.CreatedOnUtc
	FROM Services s
	INNER JOIN Office365Services o ON s.ServiceID = o.ServiceID
	WHERE s.ServiceID = o.ServiceID'
	EXECUTE sp_executesql @queryServices
END

UPDATE Services
SET CreatedOnUtc = (
						SELECT CASE
						WHEN ActivatedOnUtc IS NOT NULL Then ActivatedOnUtc
						WHEN DeactivatedOnUtc IS NOT NULL Then DeactivatedOnUtc
						WHEN SuspendedOnUtc IS NOT NULL Then SuspendedOnUtc
						WHEN ExpiresOnUtc IS NOT NULL Then ExpiresOnUtc
						WHEN DeletedOnUtc IS NOT NULL Then DeletedOnUtc
						ELSE GETUTCDATE()
						END AS MinimumDate
					)
WHERE ProvisioningTypeID <> 3


COMMIT
GO