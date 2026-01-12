SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Parameters]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[Parameters] (
        [NotificationID] [INT] NOT NULL, 
        [ParameterName] [VARCHAR] (50) NOT NULL, 
        [ParameterTypeID] [INT] NOT NULL, 
        [IsMandatory] [BIT] NOT NULL,
		[ToObfuscate] [BIT] NOT NULL,
        [CreatedOnUtc] [DATETIME] NOT NULL, 
        [CreatedBy] [NVARCHAR] (50) NOT NULL, 
        [ModifiedOnUtc] [DATETIME] NULL, 
        [ModifiedBy] [NVARCHAR] (50) NULL
		CONSTRAINT [PK_Parameters] PRIMARY KEY CLUSTERED ([NotificationID] ASC, [ParameterName] ASC) 
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]


	ALTER TABLE [dbo].[Parameters] WITH CHECK ADD CONSTRAINT [FK_Parameters_Notifications] FOREIGN KEY ([NotificationID])
	REFERENCES [dbo].[Notifications] ([NotificationID])
	ALTER TABLE [dbo].[Parameters] CHECK CONSTRAINT [FK_Parameters_Notifications]


	ALTER TABLE [dbo].[Parameters] WITH CHECK ADD CONSTRAINT [FK_Parameters_ParameterTypes] FOREIGN KEY ([ParameterTypeID])
	REFERENCES [dbo].[ParameterTypes] ([ParameterTypeID])
	ALTER TABLE [dbo].[Parameters] CHECK CONSTRAINT [FK_Parameters_ParameterTypes]

END
GO

COMMIT
GO
