SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaRegistry]
GO

 -- 12/07/2016 12:03:15 --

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

END
GO

COMMIT TRAN
