USE [ArubaDelivery] 
GO 

SET ANSI_NULLS ON 
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_SPID_GetIdentificationTypeStatistics')
    DROP PROCEDURE [dbo].[USP_SPID_GetIdentificationTypeStatistics]
GO

CREATE PROCEDURE [dbo].[USP_SPID_GetIdentificationTypeStatistics]
(
	@StartDate DATETIME,
	@EndDate DATETIME
)
AS
BEGIN
	SET NOCOUNT ON
	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED

    -- ### PROVIDING A FAUX SCHEMA ###
    -- Entity Framework need a faux schema when you are working with temp tables (also if you select each field at the end of SP, like the follow)
    -- More info http://stackoverflow.com/questions/16593473/ef-cant-infer-return-schema-from-stored-procedure-selecting-from-a-temp-table
    -- THE FOLLOWING MUST BE EQUALS TO TEMP TABLE DEFINITION
    IF 1 = 2 
    BEGIN
            SELECT
            cast(null as datetime) as CreationDate,
            cast(0 as int) as IdentityServiceTypeId,
            cast(0 as int) as IdentificationTypeId,
            cast(null as NVARCHAR(150)) as Description,
            cast(0 as int) as Count
            WHERE 1 = 2
    END

    DECLARE @ResultTable TABLE(
        CreationDate DATETIME NOT NULL,
        IdentityServiceTypeId INT NOT NULL,
        IdentificationTypeId INT NOT NULL,
        Description NVARCHAR(150),
        Count INT NOT NULL
    )

    INSERT INTO @ResultTable (
        CreationDate,
        IdentityServiceTypeId,
        IdentificationTypeId,
        Description,
        Count
    )
    SELECT CAST(S.CreatedOnUtc AS DATE) AS CreationDate,IdentityServiceTypeId,SIT.Id as IdentificationTypeId, SIT.Description, count(*) as Count
    FROM [ArubaDelivery].[dbo].[SpidIdentityServices] AS SIS
    INNER JOIN [ArubaDelivery].[dbo].[SpidIdentificationTypes] AS SIT ON SIS.IdentificationTypeId = SIT.Id
    INNER JOIN [ArubaDelivery].[dbo].Services AS S ON SIS.ServiceId = S.ServiceID
    and CreatedOnUtc between @StartDate and @EndDate
    GROUP BY CAST(S.CreatedOnUtc AS DATE), SIT.Id ,IdentityServiceTypeId, SIT.Description
   
    SELECT * 
    FROM @ResultTable
    ORDER BY CreationDate, Description
END

GO