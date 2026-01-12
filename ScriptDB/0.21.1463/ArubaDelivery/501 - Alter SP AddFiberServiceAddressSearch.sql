USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberServiceAddressSearch')
    DROP PROCEDURE [dbo].[AddFiberServiceAddressSearch]
GO

CREATE PROCEDURE [dbo].[AddFiberServiceAddressSearch]
(
    @ProvinceCode VARCHAR(10) = NULL,
    @City VARCHAR(50) = NULL,
    @Address VARCHAR(100) = NULL,
    @AddressNumber VARCHAR(20) = NULL,
    @ZipCode VARCHAR(10) = NULL,
    @SearchResultSuccess BIT,
    @IPAddress VARCHAR(16),
    @EGONAddressNumberId BIGINT = NULL,
    @Login VARCHAR(50) = NULL,
    @PianetaFibraCovered BIT = NULL,
    @PianetaFibraRedirected BIT = NULL,
    @FiberServiceAddressesSearchId INT OUTPUT
)
AS
BEGIN

    INSERT INTO FiberServiceAddressesSearches (
        SearchDate,
        ProvinceCode,
        City,
        [Address],
        AddressNumber,
        ZipCode,
        SearchResultSuccess,
        IPAddress,
        EGONAddressNumberId,
        [Login],
        PianetaFibraCovered,
        PianetaFibraRedirected
    )
    VALUES (
        GETDATE(),
        @ProvinceCode,
        @City,
        @Address,
        @AddressNumber,
        @ZipCode,
        @SearchResultSuccess,
        @IPAddress,
        @EGONAddressNumberId,
        @Login,
        @PianetaFibraCovered,
        @PianetaFibraRedirected
    )

    SET @FiberServiceAddressesSearchId = SCOPE_IDENTITY()

END