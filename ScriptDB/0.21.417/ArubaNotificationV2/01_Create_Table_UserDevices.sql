SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserDevices]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[UserDevices] (
		[UserDeviceID] [int] IDENTITY(1,1) NOT NULL,
		[ServiceTypeID] [int] NOT NULL,
		[User] [nvarchar] (50) NOT NULL,
		[DeviceID] [nvarchar](255) NOT NULL,
		[ExternalReference] [nvarchar] (50) NULL,
		[OsType] [nvarchar](50) NOT NULL,
		[OsVersion] [nvarchar](50) NOT NULL,
		[LanguageID] [int] NOT NULL,
		[Connected] [bit] NOT NULL,
		[LastAccessDateUtc] [datetime] NOT NULL,
		[AppVersion] [nvarchar](50) NULL,
		[UserAgent] [nvarchar](max) NULL,
		[CreatedOnUtc] [DATETIME] NOT NULL, 
        [CreatedBy] [NVARCHAR] (50) NOT NULL, 
        [ModifiedOnUtc] [DATETIME] NULL, 
        [ModifiedBy] [NVARCHAR] (50) NULL,
		CONSTRAINT [PK_UserDevices] PRIMARY KEY CLUSTERED ([UserDeviceID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY],
		CONSTRAINT [UK_UserDevices] UNIQUE NONCLUSTERED ([ServiceTypeID] ASC, [User] ASC, [DeviceID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]


	ALTER TABLE [dbo].[UserDevices] WITH CHECK ADD CONSTRAINT [FK_UserDevices_ServiceTypes] FOREIGN KEY ([ServiceTypeID])
	REFERENCES [dbo].[ServiceTypes] ([ServiceTypeID])
	ALTER TABLE [dbo].[UserDevices] CHECK CONSTRAINT [FK_UserDevices_ServiceTypes]

	ALTER TABLE [dbo].[UserDevices] WITH CHECK ADD CONSTRAINT [FK_UserDevices_Languages] FOREIGN KEY ([LanguageID])
	REFERENCES [dbo].[Languages] ([LanguageID])
	ALTER TABLE [dbo].[UserDevices] CHECK CONSTRAINT [FK_UserDevices_Languages]

END
GO

COMMIT
GO
