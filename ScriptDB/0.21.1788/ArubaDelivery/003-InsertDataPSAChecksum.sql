USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[PSAFileChecksum] WHERE [Type] = 'fqdn')
	BEGIN
		INSERT INTO [dbo].[PSAFileChecksum]
				   ([Type], [Checksum], [LastUpdateOnUtc])
			 VALUES
				   ('fqdn', NULL, GETUTCDATE())
	END

IF NOT EXISTS (SELECT * FROM [dbo].[PSAFileChecksum] WHERE [Type] = 'ipv4')
	BEGIN
		INSERT INTO [dbo].[PSAFileChecksum]
				   ([Type], [Checksum], [LastUpdateOnUtc])
			 VALUES
				   ('ipv4', NULL, GETUTCDATE())
	END

IF NOT EXISTS (SELECT * FROM [dbo].[PSAFileChecksum] WHERE [Type] = 'ipv6')
	BEGIN
		INSERT INTO [dbo].[PSAFileChecksum]
				   ([Type], [Checksum], [LastUpdateOnUtc])
			 VALUES
				   ('ipv6', NULL, GETUTCDATE())
	END