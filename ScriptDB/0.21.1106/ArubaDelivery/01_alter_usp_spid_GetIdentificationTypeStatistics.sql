USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_SPID_GetIdentificationTypeStatistics]    Script Date: 10/03/2022 14:32:14 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


ALTER PROCEDURE [dbo].[USP_SPID_GetIdentificationTypeStatistics]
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
            cast(0 as int) as Count,
			cast(null as int) as IDTipoUtenteAnagrafica
            WHERE 1 = 2
    END

    DECLARE @ResultTable TABLE(
        CreationDate DATETIME NOT NULL,
        IdentityServiceTypeId INT NOT NULL,
        IdentificationTypeId INT NOT NULL,
        Description NVARCHAR(150),
        Count INT NOT NULL,
		IDTipoUtenteAnagrafica INT
    )

    INSERT INTO @ResultTable (
        CreationDate,
        IdentityServiceTypeId,
        IdentificationTypeId,
        Description,
        Count,
		IDTipoUtenteAnagrafica
    )

    
select T.CreationDate,IdentityServiceTypeId,IdentificationTypeId,Description,SUM(Count) as Count, IDTipoUtenteAnagrafica
FROM (
SELECT CAST(S.CreatedOnUtc AS DATE) AS CreationDate,IdentityServiceTypeId,SIT.Id as IdentificationTypeId, SIT.Description, count(*) as Count,
A.CodiceFiscale,A.Nome,A.PartitaIva,
IsNull(A.IDTipoUtenteAnagrafica,dbo.fn_CalculateItalianAnagraficaUserType(A.CodiceFiscale,A.PartitaIva,A.Nome)) as IDTipoUtenteAnagrafica
	FROM [ArubaDelivery].[dbo].[SpidIdentityServices] AS SIS
    INNER JOIN [ArubaDelivery].[dbo].[SpidIdentificationTypes] AS SIT ON SIS.IdentificationTypeId = SIT.Id
    INNER JOIN [ArubaDelivery].[dbo].Services AS S ON SIS.ServiceId = S.ServiceID
	INNER JOIN [SQLDBARUBA1].technorail.dbo.Anagrafica as A
	 ON S.CustomerID = A.IDAnagrafica
    and  CAST(CreatedOnUtc AS DATE) between @StartDate and @EndDate
	GROUP BY CAST(S.CreatedOnUtc AS DATE), SIT.Id ,IdentityServiceTypeId, SIT.Description,A.IDTipoUtenteAnagrafica,A.CodiceFiscale,A.Nome,A.PartitaIva
	
	) as T
	group by CreationDate,IdentityServiceTypeId,IdentificationTypeId,Description,IDTipoUtenteAnagrafica

	   
    SELECT * 
    FROM @ResultTable
    ORDER BY CreationDate, Description
END
GO


