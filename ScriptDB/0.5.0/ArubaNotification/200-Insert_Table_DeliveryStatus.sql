USE [ArubaNotification]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

INSERT INTO [ArubaNotification].[dbo].[DeliveryStatus] ([ID],[Name])
select 1, 'Queued' 
where not exists 
(select 1 from [ArubaNotification].[dbo].[DeliveryStatus] where [ArubaNotification].[dbo].[DeliveryStatus].[ID] = 1)
GO

INSERT INTO [ArubaNotification].[dbo].[DeliveryStatus] ([ID],[Name])
select 2, 'Delivering' 
where not exists 
(select 1 from [ArubaNotification].[dbo].[DeliveryStatus] where [ArubaNotification].[dbo].[DeliveryStatus].[ID] = 2)
GO

INSERT INTO [ArubaNotification].[dbo].[DeliveryStatus] ([ID],[Name])
select 3, 'Delivered' 
where not exists 
(select 1 from [ArubaNotification].[dbo].[DeliveryStatus] where [ArubaNotification].[dbo].[DeliveryStatus].[ID] = 3)
GO

INSERT INTO [ArubaNotification].[dbo].[DeliveryStatus] ([ID],[Name])
select 4, 'Failed' 
where not exists 
(select 1 from [ArubaNotification].[dbo].[DeliveryStatus] where [ArubaNotification].[dbo].[DeliveryStatus].[ID] = 4)
GO

SET ANSI_PADDING OFF
GO


