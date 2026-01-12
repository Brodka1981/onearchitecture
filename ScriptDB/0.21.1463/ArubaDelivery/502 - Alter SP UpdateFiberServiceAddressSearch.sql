USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'UpdateFiberServiceAddressSearch')
    DROP PROCEDURE [dbo].[UpdateFiberServiceAddressSearch]
GO

CREATE PROCEDURE [dbo].[UpdateFiberServiceAddressSearch]
(
    @FiberServiceAddressesSearchesId INT,
    @ContactFormId INT = NULL,
    @Login VARCHAR(50) = NULL,
    @OrderId INT = NULL,
    @PianetaFibraRedirected BIT = NULL
)
AS
BEGIN

    UPDATE FiberServiceAddressesSearches
    SET ContactFormId = ISNULL(@ContactFormId, ContactFormId),
        [Login] = ISNULL(@Login, [Login]),
        OrderId = ISNULL(@OrderId, OrderId),
        PianetaFibraRedirected = ISNULL(@PianetaFibraRedirected, PianetaFibraRedirected)
    WHERE FiberServiceAddressesSearchesId = @FiberServiceAddressesSearchesId

END