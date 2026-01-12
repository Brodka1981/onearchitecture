USE [ArubaConfig]
GO
SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCacheManager')
    DROP PROCEDURE dbo.[GetCacheManager]
GO

CREATE PROCEDURE [dbo].[GetCacheManager]
	@CacheName varchar(50), 
	@CompanyCode varchar(50), 
	@BrandCode varchar(50)	
AS
BEGIN

	select * 
	  from CacheManager
	 where (CacheName = @CacheName or @CacheName is null)
	   and (CompanyCode = @CompanyCode or CompanyCode is null)
	   and (BrandCode = @BrandCode or BrandCode is null)
	 order by CacheName, CompanyCode, BrandCode

END

GO
COMMIT
GO
