SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaCommSys]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_CLOUD_SaveState')
	DROP PROCEDURE [dbo].[USP_CLOUD_SaveState]
GO
-- =============================================
-- Author:		Massimo Fabbris
-- Create date:2019-10-31
-- Description:	
-- =============================================
CREATE PROCEDURE dbo.USP_CLOUD_SaveState 
	@Key VARCHAR (100),
	@State NVARCHAR (MAX)
AS
BEGIN

	IF NOT EXISTS(SELECT * FROM [CUST_CLOUD_States] WHERE [Key] = @Key)
	BEGIN

		INSERT INTO [CUST_CLOUD_States] ([Key],[State],[LastUpdateOnUtc])
		VALUES(@Key, @State, GETUTCDATE());

	END
	ELSE
	BEGIN 

		UPDATE [CUST_CLOUD_States]
			SET [State] = @State
			,[LastUpdateOnUtc] = GETUTCDATE()
		WHERE [Key] = @Key

	END

END
GO

COMMIT TRAN
GO