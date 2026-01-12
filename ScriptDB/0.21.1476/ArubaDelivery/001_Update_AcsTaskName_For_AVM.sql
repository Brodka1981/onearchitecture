USE [ArubaDelivery]
GO

UPDATE [dbo].[FiberServiceRouterTasks]
SET AcsTaskName='Intranet_VoipReconfigAVMReq'
WHERE FiberServiceRouterTaskCode ='SetupVoip' AND FiberServiceRouterVendor='AVM'
GO
