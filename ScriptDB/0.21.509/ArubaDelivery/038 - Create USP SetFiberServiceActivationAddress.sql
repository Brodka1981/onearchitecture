USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceActivationAddress')
    DROP PROCEDURE [dbo].[SetFiberServiceActivationAddress]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceActivationAddress]
(
	@ServiceId INT,
	@BuildingId VARCHAR(150),
	@Address VARCHAR(150),
	@AddressNumber VARCHAR(20),
	@City VARCHAR(50),
	@ZipCode VARCHAR(5),
	@ProvinceCode VARCHAR(5)
)
AS
BEGIN

	UPDATE FiberServices
	SET ActivationBuildingId = @BuildingId,
		ActivationAddress = @Address,
		ActivationAddressNumber = @AddressNumber,
		ActivationCity = @City,
		ActivationZipCode = @ZipCode,
		ActivationProvinceCode = @ProvinceCode
	WHERE ServiceId = @ServiceId

END