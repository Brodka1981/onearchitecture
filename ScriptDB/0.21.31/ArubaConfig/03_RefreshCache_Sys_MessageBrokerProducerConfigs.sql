USE [ArubaConfig]
go

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'RefreshCache_Sys_MessageBrokerProducerConfigs')
	DROP PROCEDURE [dbo].[RefreshCache_Sys_MessageBrokerProducerConfigs]
GO

CREATE PROCEDURE [dbo].[RefreshCache_Sys_MessageBrokerProducerConfigs]
AS
BEGIN
	
	update CacheManager set
		CacheDate = getdate()
	where CacheName = 'Sys_MessageBrokerProducerConfigs'

END
GO

COMMIT TRAN
GO
