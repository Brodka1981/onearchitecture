SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NotificationEvents]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[NotificationEvents] (
		[NotificationEventID] [INT] IDENTITY(1, 1) NOT NULL, 
		[ServiceTypeCode] [VARCHAR] (50) NOT NULL, 
		[NotificationTypeCode] [VARCHAR] (50) NOT NULL,
		[Priority] [INT] NOT NULL,
		[MaxRetries] [INT] NOT NULL,
		[CompanyID] [INT] NULL,
		[CustomerID] [INT] NULL,
		[OrderID] [INT] NULL,
		[ServiceID] [INT] NULL,
		[CustomInfo] [NVARCHAR] (MAX) NULL,
		[CreatedOnUtc] [DATETIME] NOT NULL,
		[CreatedBy] [NVARCHAR] (50) NOT NULL,
		CONSTRAINT [PK_NotificationEvents] PRIMARY KEY CLUSTERED ([NotificationEventID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]

END
GO

COMMIT
GO
