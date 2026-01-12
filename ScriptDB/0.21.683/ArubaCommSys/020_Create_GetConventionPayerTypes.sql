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
    WHERE name = 'GetConventionPayerTypes' and [type] = 'P'
     )
    OR
    EXISTS (
    SELECT 1
    FROM SYS.procedures
    WHERE name = 'GetConventionPayerTypes'
) 
BEGIN
    DROP PROCEDURE [dbo].[GetConventionPayerTypes]
END
GO

CREATE PROCEDURE [dbo].[GetConventionPayerTypes]
    (
    @ConventionPayerTypeID INT = NULL
)
AS
BEGIN

    SET NOCOUNT ON

    SELECT
        [ConventionPayerTypeID],
        [Name]
    FROM [ArubaCommSys].[dbo].[COMM_ConventionPayerTypes]
    WHERE (@ConventionPayerTypeID IS NULL OR @ConventionPayerTypeID = ConventionPayerTypeID)

END
GO
