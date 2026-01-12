USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[SpidIdentificationTypes] WHERE [Code] = 'SPID_IDENTIFICATION_REMOTE_SIGNATURE')
	INSERT INTO [dbo].[SpidIdentificationTypes]
           ([Id]
           ,[Code]
           ,[Description])
     VALUES
           (6
           ,'SPID_IDENTIFICATION_REMOTE_SIGNATURE'
           ,'SPID Identity Remote Signature')
GO