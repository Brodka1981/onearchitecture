USE [ArubaNotificationV2]

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='SmsProviderConfiguration')
BEGIN
CREATE TABLE [dbo].[SmsProviderConfiguration](
	[Id] [bigint] IDENTITY(1,1) NOT NULL  PRIMARY KEY,
	[Configuration] [varchar](max) NOT NULL,
	[CreatedOnUtc] [datetime] NOT NULL,
	)
PRINT 'Table SmsProviderConfiguration created'
END
GO