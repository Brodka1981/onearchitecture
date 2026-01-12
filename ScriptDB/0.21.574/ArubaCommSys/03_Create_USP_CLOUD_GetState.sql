SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaCommSys]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_CLOUD_GetState')
	DROP PROCEDURE [dbo].[USP_CLOUD_GetState]
GO
-- =============================================
-- Author:		Massimo Fabbris
-- Create date:2019-10-31
-- Description:	
-- =============================================
CREATE PROCEDURE dbo.USP_CLOUD_GetState
	@Key VARCHAR (100)

AS
BEGIN

		SELECT 
			[StateID], 
			[Key],
			[State],
			[LastUpdateOnUtc]
		FROM [dbo].[CUST_CLOUD_States]
			WHERE [Key] = @Key

END
GO

COMMIT TRAN
GO