USE [ArubaDelivery]
GO

/****** Object:  Table [dbo].[ServiceExpiryNotificationHistory]    Script Date: 07/04/2021 14:44:56 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ServiceExpiryNotificationHistoryExecutionDetail')
BEGIN

	CREATE TABLE [dbo].[ServiceExpiryNotificationHistoryExecutionDetail](
		[ServiceExpiryNotificationHistoryExecutionDetailID] [int] IDENTITY(1,1) NOT NULL,
		[ServiceExpiryNotificationHistoryID] INT NOT NULL,
		[HasErrors] BIT NOT NULL,
		[ExecutionDate] DATETIME NOT NULL
	 CONSTRAINT [PK_ServiceExpiryNotificationHistoryExecutionDetail] PRIMARY KEY CLUSTERED 
	(
		[ServiceExpiryNotificationHistoryExecutionDetailID] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

END

GO


