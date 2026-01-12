USE [ArubaNotification]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

INSERT INTO [ArubaNotification].[dbo].[DeliveryChannels] ([ID],[Name])
select 1, 'Mail' 
where not exists 
(select 1 from [ArubaNotification].[dbo].[DeliveryChannels] where [ArubaNotification].[dbo].[DeliveryChannels].[ID] = 1)
GO

INSERT INTO [ArubaNotification].[dbo].[DeliveryChannels] ([ID],[Name])
select 2, 'Sms' 
where not exists 
(select 1 from [ArubaNotification].[dbo].[DeliveryChannels] where [ArubaNotification].[dbo].[DeliveryChannels].[ID] = 2)
GO
SET ANSI_PADDING OFF
GO


