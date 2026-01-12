USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[PSAProcessingStatuses] WHERE [Name] = 'Skipped' AND [PSAProcessingStatusId] = 11)
	BEGIN
		INSERT INTO [dbo].[PSAProcessingStatuses]
				   ([PSAProcessingStatusId], [Name])
			 VALUES
				   (11, 'Skipped')
	END