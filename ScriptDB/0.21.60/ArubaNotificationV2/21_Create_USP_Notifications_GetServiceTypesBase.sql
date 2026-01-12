SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetServiceTypesBase')
	DROP PROCEDURE [dbo].[USP_Notifications_GetServiceTypesBase]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetServiceTypesBase]
	@UserName NVARCHAR(50) = NULL,
	@CheckScope BIT = 0
AS
BEGIN

	SELECT [ServiceTypeID], [ServiceTypeCode]
	  FROM [ServiceTypes]
	WHERE (@CheckScope = 0 OR [ServiceTypeID] IN (SELECT [ServiceTypeID] FROM [ServiceTypeUsers] WHERE [Username] = @UserName))

END
GO

COMMIT TRAN
GO
