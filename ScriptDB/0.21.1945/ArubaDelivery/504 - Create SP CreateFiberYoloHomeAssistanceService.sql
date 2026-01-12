USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateFiberYoloHomeAssistanceService')
    DROP PROCEDURE [dbo].[CreateFiberYoloHomeAssistanceService]
GO

CREATE PROCEDURE [dbo].[CreateFiberYoloHomeAssistanceService]
(
    @AdditionalServiceId INT,
    @EgonAddressId BIGINT,
    @ProvinceCode VARCHAR(5),
    @ZipCode VARCHAR(5),
    @CityName VARCHAR(50),
    @AddressName VARCHAR(150),
    @AddressNumber VARCHAR(20),
    @AddressNumberExtension VARCHAR(20)
)
AS
BEGIN

    INSERT INTO FiberYoloHomeAssistanceServices (
        AdditionalServiceId,
        EgonAddressId,
        ProvinceCode,
        ZipCode,
        CityName,
        AddressName,
        AddressNumber,
        AddressNumberExtension
    )
    VALUES (
        @AdditionalServiceId,
        @EgonAddressId,
        @ProvinceCode,
        @ZipCode,
        @CityName,
        @AddressName,
        @AddressNumber,
        @AddressNumberExtension
    )

END