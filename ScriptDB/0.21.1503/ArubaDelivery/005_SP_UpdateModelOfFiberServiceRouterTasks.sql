USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT * FROM  dbo.FiberServiceRouterTasks WHERE FiberServiceRouterModel = 'ZTE-H3140')
    UPDATE dbo.FiberServiceRouterTasks SET FiberServiceRouterModel = 'H3140' WHERE FiberServiceRouterModel = 'ZTE-H3140'
    
IF EXISTS (SELECT * FROM  dbo.FiberServiceRouterTasks WHERE FiberServiceRouterModel = 'ZTE-H3600')
    UPDATE dbo.FiberServiceRouterTasks SET FiberServiceRouterModel = 'H3600' WHERE FiberServiceRouterModel = 'ZTE-H3600'

GO