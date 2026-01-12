USE ArubaNotification
GO

DECLARE @Office365ServiceTypeId INT
SELECT @Office365ServiceTypeId = ServiceTypeID FROM ServiceTypes WHERE ServiceTypeName = 'SubConservation'

UPDATE Notification
   SET ServiceTypeID = @Office365ServiceTypeId
 WHERE Description LIKE '%SubConservation%'