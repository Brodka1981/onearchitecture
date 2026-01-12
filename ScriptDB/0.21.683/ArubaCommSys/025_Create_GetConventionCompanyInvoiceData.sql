USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF 
 EXISTS (
    SELECT 1
    FROM SYS.objects
    WHERE name = 'GetConventionCompanyInvoiceData' and [type] = 'P'
     )
    OR
    EXISTS (
    SELECT 1
    FROM SYS.procedures
    WHERE name = 'GetConventionCompanyInvoiceData'
) 
BEGIN
    DROP PROCEDURE [dbo].[GetConventionCompanyInvoiceData]
END
GO

CREATE PROCEDURE [dbo].[GetConventionCompanyInvoiceData](
    @ConventionCompanyID INT = NULL
)
AS
BEGIN

    SET NOCOUNT ON

    SELECT
        [ConventionCompanyInvoiceDataID]
      , [BusinessName]
      , [Address]
      , [PostalCode]
      , [City]
      , [Province]
      , [State]
      , [Phone]
      , [Fax]
      , [Email]
      , [EmailPec]
      , [FiscalCode]
      , [VATNumber]
      , [SDICode]
      , [FiscalTypeID]
      , [ConventionCompanyID]
    FROM [ArubaCommSys].[dbo].[COMM_ConventionCompanyInvoiceData]
    WHERE ( @ConventionCompanyID IS NULL OR @ConventionCompanyID = ConventionCompanyID)


END
GO
