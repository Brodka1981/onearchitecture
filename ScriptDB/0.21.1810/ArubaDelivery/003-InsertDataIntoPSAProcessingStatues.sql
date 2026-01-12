USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[PSAProcessingStatuses] WHERE [Name] = 'Pending' AND [PSAProcessingStatusId] = 1)
	BEGIN
		INSERT INTO [dbo].[PSAProcessingStatuses]
				   ([PSAProcessingStatusId], [Name])
			 VALUES
				   (1, 'Pending')
	END

IF NOT EXISTS (SELECT * FROM [dbo].[PSAProcessingStatuses] WHERE [Name] = 'Processing' AND [PSAProcessingStatusId] = 2)
	BEGIN
		INSERT INTO [dbo].[PSAProcessingStatuses]
				   ([PSAProcessingStatusId], [Name])
			 VALUES
				   (2, 'Processing')
	END

IF NOT EXISTS (SELECT * FROM [dbo].[PSAProcessingStatuses] WHERE [Name] = 'Processed' AND [PSAProcessingStatusId] = 3)
	BEGIN
		INSERT INTO [dbo].[PSAProcessingStatuses]
				   ([PSAProcessingStatusId], [Name])
			 VALUES
				   (3, 'Processed')
	END

IF NOT EXISTS (SELECT * FROM [dbo].[PSAProcessingStatuses] WHERE [Name] = 'UnprocessedAlredyBlocked' AND [PSAProcessingStatusId] = 4)
	BEGIN
		INSERT INTO [dbo].[PSAProcessingStatuses]
				   ([PSAProcessingStatusId], [Name])
			 VALUES
				   (4, 'UnprocessedAlredyBlocked')
	END

IF NOT EXISTS (SELECT * FROM [dbo].[PSAProcessingStatuses] WHERE [Name] = 'UnprocessedUndefined' AND [PSAProcessingStatusId] = 5)
	BEGIN
		INSERT INTO [dbo].[PSAProcessingStatuses]
				   ([PSAProcessingStatusId], [Name])
			 VALUES
				   (5, 'UnprocessedUndefined')
	END

IF NOT EXISTS (SELECT * FROM [dbo].[PSAProcessingStatuses] WHERE [Name] = 'UnprocessedUnknow' AND [PSAProcessingStatusId] = 6)
	BEGIN
		INSERT INTO [dbo].[PSAProcessingStatuses]
				   ([PSAProcessingStatusId], [Name])
			 VALUES
				   (6, 'UnprocessedUnknow')
	END

IF NOT EXISTS (SELECT * FROM [dbo].[PSAProcessingStatuses] WHERE [Name] = 'AgcomSetStatusFailed' AND [PSAProcessingStatusId] = 7)
	BEGIN
		INSERT INTO [dbo].[PSAProcessingStatuses]
				   ([PSAProcessingStatusId], [Name])
			 VALUES
				   (7, 'AgcomSetStatusFailed')
	END

IF NOT EXISTS (SELECT * FROM [dbo].[PSAProcessingStatuses] WHERE [Name] = 'ArubaBlockItemFailed' AND [PSAProcessingStatusId] = 8)
	BEGIN
		INSERT INTO [dbo].[PSAProcessingStatuses]
				   ([PSAProcessingStatusId], [Name])
			 VALUES
				   (8, 'ArubaBlockItemFailed')
	END

IF NOT EXISTS (SELECT * FROM [dbo].[PSAProcessingStatuses] WHERE [Name] = 'Pending' AND [PSAProcessingStatusId] = 1)
	BEGIN
		INSERT INTO [dbo].[PSAProcessingStatuses]
				   ([PSAProcessingStatusId], [Name])
			 VALUES
				   (1, 'Pending')
	END

IF NOT EXISTS (SELECT * FROM [dbo].[PSAProcessingStatuses] WHERE [Name] = 'SuspensionRevoked' AND [PSAProcessingStatusId] = 9)
	BEGIN
		INSERT INTO [dbo].[PSAProcessingStatuses]
				   ([PSAProcessingStatusId], [Name])
			 VALUES
				   (9, 'SuspensionRevoked')
	END

IF NOT EXISTS (SELECT * FROM [dbo].[PSAProcessingStatuses] WHERE [Name] = 'FormalCheckFailed' AND [PSAProcessingStatusId] = 10)
	BEGIN
		INSERT INTO [dbo].[PSAProcessingStatuses]
				   ([PSAProcessingStatusId], [Name])
			 VALUES
				   (10, 'FormalCheckFailed')
	END

IF NOT EXISTS (SELECT * FROM [dbo].[PSAProcessingStatuses] WHERE [Name] = 'Pending' AND [PSAProcessingStatusId] = 1)
	BEGIN
		INSERT INTO [dbo].[PSAProcessingStatuses]
				   ([PSAProcessingStatusId], [Name])
			 VALUES
				   (1, 'Pending')
	END

IF NOT EXISTS (SELECT * FROM [dbo].[PSAProcessingStatuses] WHERE [Name] = 'Pending' AND [PSAProcessingStatusId] = 1)
	BEGIN
		INSERT INTO [dbo].[PSAProcessingStatuses]
				   ([PSAProcessingStatusId], [Name])
			 VALUES
				   (1, 'Pending')
	END