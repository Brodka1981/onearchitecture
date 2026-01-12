SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetParameterTypes')
	DROP PROCEDURE [dbo].[USP_Notifications_GetParameterTypes]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetParameterTypes]
AS
BEGIN

	SELECT [ParameterTypeID], [TypeName]
	  FROM [ParameterTypes]

END
GO

COMMIT TRAN
GO
