SET XACT_ABORT ON
BEGIN TRAN

USE ArubaNotification
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[InternalPaymentNotification]') AND type in (N'U'))
BEGIN
	CREATE TABLE [dbo].[InternalPaymentNotification](
		[InternalPaymentNotificationID] [int] IDENTITY(1,1) NOT NULL,
		[PaymentID] [int] NOT NULL,
		[IsProcessing] [bit] NOT NULL,
		[MailSent] [bit] NOT NULL,
		[MailDate] [datetime] NULL,
	 CONSTRAINT [PK_InternalPaymentNotification] PRIMARY KEY CLUSTERED 
	(
		[InternalPaymentNotificationID] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]



	ALTER TABLE [dbo].[InternalPaymentNotification] ADD  CONSTRAINT [DF_InternalPaymentNotification_IsProcessing]  DEFAULT ((0)) FOR [IsProcessing]
	ALTER TABLE [dbo].[InternalPaymentNotification] ADD  CONSTRAINT [DF_InternalPaymentNotification_MailSent]  DEFAULT ((0)) FOR [MailSent]

END
GO

COMMIT
GO