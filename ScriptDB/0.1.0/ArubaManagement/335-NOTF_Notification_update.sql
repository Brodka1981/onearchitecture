SET XACT_ABORT ON
BEGIN TRANSACTION

	DECLARE @serviceTypeID int

	IF EXISTS (SELECT * FROM [dbo].[NOTF_Notification] WHERE NotificationTypeID = 1 AND Description = 'Dedicated Server Expiration')
		BEGIN
			SET @serviceTypeID  = (SELECT ServiceTypeID FROM SERV_ServiceTypes WHERE ServiceTypeName = 'Dedicated Servers')
		
			UPDATE [dbo].[NOTF_Notification]
			SET ProductFamilyID = 4, ServiceTypeID = @serviceTypeID 
			WHERE NotificationTypeID = 1 AND Description = 'Dedicated Server Expiration'
		END
	
	IF EXISTS (SELECT * FROM [dbo].[NOTF_Notification] WHERE NotificationTypeID = 1 AND Description = 'Housing Expiration')
		BEGIN
			SET @serviceTypeID  = (SELECT ServiceTypeID FROM SERV_ServiceTypes WHERE ServiceTypeName = 'Housing')
			
			UPDATE [dbo].[NOTF_Notification]
			SET ProductFamilyID = 4, ServiceTypeID = @serviceTypeID 
			WHERE NotificationTypeID = 1 AND Description = 'Housing Expiration'
		END

	IF EXISTS (SELECT * FROM [dbo].[NOTF_Notification] WHERE NotificationTypeID = 1 AND Description = 'VPS Expiration')
		BEGIN
			SET @serviceTypeID  = (SELECT ServiceTypeID FROM SERV_ServiceTypes WHERE ServiceTypeName = 'VPS Servers')
			
			UPDATE [dbo].[NOTF_Notification]
			SET ProductFamilyID = 4, ServiceTypeID = @serviceTypeID 
			WHERE NotificationTypeID = 1 AND Description = 'VPS Expiration'
		END
		
COMMIT
GO