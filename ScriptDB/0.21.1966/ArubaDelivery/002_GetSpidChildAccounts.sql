USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' and name = 'GetSpidChildAccounts')
	DROP PROCEDURE [dbo].[GetSpidChildAccounts]
GO

CREATE PROCEDURE [dbo].[GetSpidChildAccounts]
	@ParentSpidId NVARCHAR(100),
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
AS

BEGIN
	IF @ParentSpidId IS NULL OR @ParentSpidId = ''
	BEGIN
		SET @errorDesc = 'ParentSpidId is required.'
		SET @returnValue = -1
		RETURN
	END

	SELECT
	ServiceID, Nome, ParentIdentityId 
	FROM [dbo].[SpidIdentitySubAccount]
	WHERE [ParentIdentityId] = @ParentSpidId

	SET @returnValue = 1
END
GO