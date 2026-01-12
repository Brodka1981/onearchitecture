SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

ALTER TABLE [dbo].[DeliveryData] ALTER COLUMN [Recipient] [nvarchar](1000) NOT NULL

COMMIT
GO
