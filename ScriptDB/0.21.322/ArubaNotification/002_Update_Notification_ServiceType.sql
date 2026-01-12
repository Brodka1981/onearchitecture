USE [ArubaNotification]
GO

UPDATE Notification
   SET ServiceTypeID = (SELECT ServiceTypeID FROM ServiceTypes WHERE ServiceTypeName = 'SSL DV Certificate')
 WHERE NotificationTypeID IN
  (
	SELECT NotificationTypeID
	FROM NotificationTypes
	where NotificationTypeDescription like '%SSL%'
  )
GO


