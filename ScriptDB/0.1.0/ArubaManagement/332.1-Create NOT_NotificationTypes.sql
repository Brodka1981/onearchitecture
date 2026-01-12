USE [ArubaManagement]
GO
/****** Object:  Table [dbo].[NOTF_NotificationTypes]    Script Date: 2014-06-26 11:09:38 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NOTF_NotificationTypes]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[NOTF_NotificationTypes](
	[NotificationTypeID] [int] NOT NULL,
	[NotificationTypeDescription] [nvarchar](max) NOT NULL,
 CONSTRAINT [PK_NOTF_NotificationTypes] PRIMARY KEY CLUSTERED 
(
	[NotificationTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

END

GO
