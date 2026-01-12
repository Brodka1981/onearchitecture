USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='SpidIdentitySubAccount' and xtype='U') 
BEGIN

	CREATE TABLE [dbo].[SpidIdentitySubAccount](
		[ServiceId] [int] NOT NULL,
		[CodiceFiscale] [varchar](20) NULL,
		[PartitaIva] [varchar](50) NULL,
		[Nome] [varchar](100) NULL,
		[CognomeRs] [varchar](255) NOT NULL,
	 CONSTRAINT [PK_SpidIdentitySubAccount] PRIMARY KEY CLUSTERED ([ServiceId] ASC))
	
	ALTER TABLE [dbo].[SpidIdentitySubAccount]  WITH CHECK ADD  CONSTRAINT [FK_SpidIdentitySubAccount_Services] FOREIGN KEY([ServiceId])
	REFERENCES [dbo].[Services] ([ServiceID])
	

	ALTER TABLE [dbo].[SpidIdentitySubAccount] CHECK CONSTRAINT [FK_SpidIdentitySubAccount_Services]
	
	
END
GO
