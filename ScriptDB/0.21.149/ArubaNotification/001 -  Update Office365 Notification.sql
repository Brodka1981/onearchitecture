USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
		
	  UPDATE Notification
	  SET ServiceTypeID = 32
	  WHERE Description IN
	  (
		'Office365 Customer DNS Configuration',
		'Office365 Change Password',
		'Office365 Activating Error',
		'Office365 Customer DNS Configuration Reminder'
	  )

COMMIT TRANSACTION
GO