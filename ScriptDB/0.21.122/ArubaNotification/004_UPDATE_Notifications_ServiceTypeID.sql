USE ArubaNotification
GO

DECLARE @Office365ServiceTypeId INT
SELECT @Office365ServiceTypeId = ServiceTypeID FROM ServiceTypes WHERE ServiceTypeName = 'Office365'

UPDATE Notification
   SET ServiceTypeID = @Office365ServiceTypeId
 WHERE Description LIKE '%Office365%'