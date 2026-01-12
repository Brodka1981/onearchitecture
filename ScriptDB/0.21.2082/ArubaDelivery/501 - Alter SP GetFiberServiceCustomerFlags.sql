USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceCustomerFlags')
    DROP PROCEDURE [dbo].[GetFiberServiceCustomerFlags]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceCustomerFlags]
(
    @CustomerId INT = NULL,
    @VatNumber NVARCHAR(50) = NULL,
    @FiscalCode NVARCHAR(50) = NULL
)
AS
BEGIN

    SELECT FC.FlagId
    FROM FiberServiceFlaggedCustomers FC
    WHERE
        (FC.CustomerId IS NOT NULL OR FC.VatNumber IS NOT NULL OR FC.FiscalCode IS NOT NULL) -- we don't want any flag to be applied for all customers (possibly by a mistake)
        AND (FC.CustomerId IS NULL OR FC.CustomerId = @CustomerId)
        AND (FC.VatNumber IS NULL OR LTRIM(RTRIM(FC.VatNumber)) = @VatNumber)
        AND (FC.FiscalCode IS NULL OR @FiscalCode LIKE LTRIM(RTRIM(FC.FiscalCode)))
        AND (FC.ActiveToUtc IS NULL OR FC.ActiveToUtc >= GETUTCDATE())

END