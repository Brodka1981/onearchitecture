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
    WHERE name = 'GetConventionCompanies' and [type] = 'P'
     )
    OR
    EXISTS (
    SELECT 1
    FROM SYS.procedures
    WHERE name = 'GetConventionCompanies'
) 
BEGIN
    DROP PROCEDURE [dbo].[GetConventionCompanies]
END
GO

CREATE PROCEDURE [dbo].[GetConventionCompanies]
    (
    @ConventionID INT = NULL,
    @ConventionPayerTypeID INT = NULL
)
AS
BEGIN

    SET NOCOUNT ON

            SELECT CV.ConventionID
                , CP.[ConventionCompanyID]
                , U.[ConventionPayerTypeID]
                , [CustomerTypeID]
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
              FROM [ArubaCommSys].[dbo].[COMM_Conventions] AS CV
        INNER JOIN [ArubaCommSys].[dbo].[COMM_ConventionsCompanies] AS U
                ON CV.ConventionID = U.ConventionID
        INNER JOIN [ArubaCommSys].[dbo].[COMM_ConventionCompany] AS CP
                ON CP.ConventionCompanyID = U.ConventionCompanyID
             WHERE (@ConventionID IS NULL OR @ConventionID = CV.ConventionID)
               AND (@ConventionPayerTypeID IS NULL OR @ConventionPayerTypeID = U.ConventionPayerTypeID)

END
GO
