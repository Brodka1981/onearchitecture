USE ArubaNotification
DECLARE @DEBUG INT = 0;

BEGIN TRANSACTION
	BEGIN TRY
	
	DECLARE @NotificationsTemp TABLE(
		NotificationID INT,
		LanguageID INT,
		ChannelID INT
	)

	INSERT @NotificationsTemp(NotificationID, LanguageID, ChannelID)
	(
		SELECT nt.NotificationID, nt.LanguageID, nt.ChannelID
		FROM Notification n 
		INNER JOIN NotificationTemplate nt ON n.NotificationID = nt.NotificationID
		INNER JOIN DeliveryChannels c ON nt.ChannelID = c.ID
		WHERE (n.Description LIKE 'Cloud%' OR n.Description like 'SetCloudAutoRecharge%' OR n.Description = 'Customer Created Cloud')
		AND nt.TemplateContent like '%Copyright ©%'
	)

	IF(@DEBUG = 1)
	BEGIN
		SELECT * FROM @NotificationsTemp
		
		SELECT n.NotificationID, n.NotificationTypeID, n.Description, nt.TemplateTitle, nt.TemplateContent, c.Name, nt.LanguageID, STUFF(TemplateContent, PATINDEX('%Copyright ©20%', TemplateContent), LEN('Copyright ©2019'), 'Copyright ©2019')
		FROM Notification n 
		INNER JOIN NotificationTemplate nt ON n.NotificationID = nt.NotificationID
		INNER JOIN DeliveryChannels c ON nt.ChannelID = c.ID
		INNER JOIN @NotificationsTemp ntt on n.NotificationID = ntt.NotificationID AND nt.ChannelID = ntt.ChannelID AND nt.LanguageID = ntt.LanguageID
	END
	
	MERGE NotificationTemplate T
	USING @NotificationsTemp S ON T.NotificationID = S.NotificationID AND T.ChannelID = S.ChannelID AND T.LanguageID = S.LanguageID
	WHEN MATCHED THEN
		UPDATE SET TemplateContent = STUFF(TemplateContent, PATINDEX('%Copyright ©20%', TemplateContent), LEN('Copyright ©2019'), 'Copyright ©2019');

	IF(@DEBUG = 1)
	BEGIN
		SELECT n.NotificationID, n.NotificationTypeID, n.Description, nt.TemplateTitle, nt.TemplateContent, c.Name, nt.LanguageID
		FROM Notification n 
		INNER JOIN NotificationTemplate nt ON n.NotificationID = nt.NotificationID
		INNER JOIN DeliveryChannels c ON nt.ChannelID = c.ID
		INNER JOIN @NotificationsTemp ntt on n.NotificationID = ntt.NotificationID AND nt.ChannelID = ntt.ChannelID AND nt.LanguageID = ntt.LanguageID
	END

	END TRY
	BEGIN CATCH
		ROLLBACK TRANSACTION
		DECLARE @ErrorMessage NVARCHAR(4000);
		DECLARE @ErrorSeverity INT;
		DECLARE @ErrorState INT;

		SELECT
			@ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE();

		RAISERROR(@ErrorMessage,
					@ErrorSeverity,
					@ErrorState)
		RETURN
	END CATCH
IF(@DEBUG = 1)
	ROLLBACK TRANSACTION
ELSE
	COMMIT TRANSACTION