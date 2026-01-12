USE [ArubaCommSys] 
GO 

SET ANSI_NULLS ON 
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetConventionPriceList')
    DROP PROCEDURE [dbo].[GetConventionPriceList]
GO


CREATE PROCEDURE [dbo].[GetConventionPriceList]
(
    @ConventionCode VARCHAR(50), 
    @ConventionValidityDate DATETIME,
    @errorDesc NVARCHAR(MAX) OUT,
    @returnValue INT OUT
)
AS
BEGIN

    SET NOCOUNT ON

    IF @ConventionCode IS NULL 
    BEGIN
        SET @errorDesc = 'ConventionCode is required.'
        SET @returnValue = -1
        RETURN
    END

    SELECT c.ConventionCode
           ,cpl.ConventionID
           ,p.[PriceListElementID]
           ,p.[Price]
           ,p.[MaxDurationPeriods]
           ,p.[DurationPeriods]
           ,p.[PeriodTypeID]
           ,p.[PricingTypeID]
           ,p.[ProductID]
           ,a.ProductCode
           ,p.[StatusID]
           ,p.[PriceListID]
           ,p.[ModifierCallback]
           ,p.[ValidityBeginUtc]
           ,p.[ValidityEndUtc]
    from COMM_PriceListElements p
            inner join COMM_ConventionPriceList cpl on cpl.PriceListID = p.PriceListID
            inner join COMM_Conventions c on c.ConventionID = cpl.ConventionID
            inner join COMM_Products a on a.ProductID = p.ProductID
    where c.ConventionCode = @ConventionCode
        and (@ConventionValidityDate IS NULL OR @ConventionValidityDate BETWEEN c.ActivatedOnUtc AND c.ExpiresOnUtc)

    SET @returnValue = 1

END
GO