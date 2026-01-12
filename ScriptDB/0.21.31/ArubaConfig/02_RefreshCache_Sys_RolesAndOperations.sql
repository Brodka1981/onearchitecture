USE [ArubaConfig]
go

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'RefreshCache_Sys_RolesAndOperations')
	DROP PROCEDURE [dbo].[RefreshCache_Sys_RolesAndOperations]
GO

CREATE PROCEDURE [dbo].[RefreshCache_Sys_RolesAndOperations]
AS
BEGIN
	
	update CacheManager set
		CacheDate = getdate()
	where CacheName = 'Sys_RolesAndOperations'

END
GO

COMMIT TRAN
GO
