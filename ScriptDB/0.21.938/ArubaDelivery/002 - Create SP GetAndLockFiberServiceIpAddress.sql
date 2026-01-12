USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetAndLockFiberServiceIpAddress')
    DROP PROCEDURE [dbo].[GetAndLockFiberServiceIpAddress]
GO

CREATE PROCEDURE [dbo].[GetAndLockFiberServiceIpAddress]
(
    @FiberServiceId INT,
    @IpAddressTypeId INT,
    @Geocode CHAR(2),
	@FreedBeforeUtc DATETIME
)
AS
BEGIN
	
	DECLARE @IpAddress VARCHAR(50)

	SELECT TOP 1 
		@IpAddress = IpAddress
	FROM FiberServiceIpAddresses
	WHERE 
		IpAddressTypeId = @IpAddressTypeId
		AND FiberServiceId = @FiberServiceId

	IF @IpAddress IS NULL
	BEGIN
		BEGIN TRANSACTION

        SELECT TOP 1
            @IpAddress = IpAddress
        FROM FiberServiceIpAddresses WITH(UPDLOCK, READPAST)
        WHERE 
            IpAddressTypeId = @IpAddressTypeId
            AND ISNULL(Geocode, '') = ISNULL(@Geocode, '')
			AND FiberServiceId IS NULL
			AND (@FreedBeforeUtc IS NULL OR FreedOnUtc IS NULL OR FreedOnUtc <= @FreedBeforeUtc)
		ORDER BY [Order]

		IF @IpAddress IS NOT NULL
		BEGIN
			UPDATE FiberServiceIpAddresses
			SET FiberServiceId = @FiberServiceId,
				FreedOnUtc = NULL
			WHERE IpAddress = @IpAddress AND FiberServiceId IS NULL

			IF @@ROWCOUNT = 0 
				SET @IpAddress = NULL
		END

		COMMIT
    END

    SELECT @IpAddress

END
