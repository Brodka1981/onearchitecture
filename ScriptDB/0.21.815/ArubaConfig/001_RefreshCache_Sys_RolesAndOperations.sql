USE [ArubaConfig]
GO

DECLARE @RC int

EXECUTE @RC = [dbo].[RefreshCache_Sys_RolesAndOperations] 
GO
