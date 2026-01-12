USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberServiceKit')
    DROP PROCEDURE [dbo].[AddFiberServiceKit]
GO

CREATE PROCEDURE [dbo].[AddFiberServiceKit]
(	
	@Pop VARCHAR(100),
	@Kit VARCHAR(100),
	@Port VARCHAR(10) = NULL
)
AS
BEGIN

	DECLARE @errorMessage NVARCHAR(MAX)

	IF ISNULL(@Pop, '') = ''
	BEGIN
		SET @errorMessage = 'VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_POPNOTSPECIFIED|No POP specified.'
		RAISERROR(@errorMessage, 16, 1);
		RETURN;
	END

	IF ISNULL(@Kit, '') = ''
	BEGIN
		SET @errorMessage = 'VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_KITNOTSPECIFIED|No Kit specified.'
		RAISERROR(@errorMessage, 16, 1);
		RETURN;
	END
	
	IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = @Pop)
	BEGIN
		SET @errorMessage = 'VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_POPNOTEXIST|Specified POP does not exist.|' + @Pop
		RAISERROR(@errorMessage, 16, 1);
		RETURN;
	END
	
	IF EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = @Pop AND Kit = @Kit)
	BEGIN
		SET @errorMessage = 'VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_KITALREADYEXIST|Specified Kit already exists.|' + @Pop + '|' + @Kit
		RAISERROR(@errorMessage, 16, 1);
		RETURN;
	END

	INSERT INTO FiberServiceKits (
		Pop,
		Kit,
		[Port],
		CreatedOnUtc
	)
	VALUES (
		@Pop,
		@Kit,
		@Port,
		GETUTCDATE()
	)

END