SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaRegistry]
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetUsers')
	DROP PROCEDURE [dbo].[USP_Notifications_GetUsers]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetUsers]

AS
BEGIN

	SET NOCOUNT ON


    SELECT [Username]           
      FROM [Users]
	 WHERE [StatusId] = 1 /* Active */
	 ORDER BY [Username]

END
GO

COMMIT TRAN
GO
