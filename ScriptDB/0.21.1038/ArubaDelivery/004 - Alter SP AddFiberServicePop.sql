USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberServicePop')
    DROP PROCEDURE [dbo].[AddFiberServicePop]
GO

CREATE PROCEDURE [dbo].[AddFiberServicePop]
(
	@Pop VARCHAR(100),
	@FiberServiceConnectionTypeId INT = NULL,
	@ProvinceCode NVARCHAR(2) = NULL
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
	
	IF EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = @Pop)
	BEGIN
		SET @errorMessage = 'VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_POPALREADYEXIST|Specified POP already exists.|' + @Pop
		RAISERROR(@errorMessage, 16, 1);
		RETURN;
	END

	IF @FiberServiceConnectionTypeId IS NULL
		SET @FiberServiceConnectionTypeId = (SELECT FiberServiceConnectionTypeId FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH')

	INSERT INTO FiberServicePops (
		Pop,
		FiberServiceConnectionTypeId,
		ProvinceCode,
		CreatedOnUtc
	)
	VALUES (
		@Pop,
		@FiberServiceConnectionTypeId,
		@ProvinceCode,
        GETUTCDATE()
	)

END