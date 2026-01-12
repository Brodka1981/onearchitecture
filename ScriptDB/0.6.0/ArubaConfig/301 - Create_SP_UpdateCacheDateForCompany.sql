USE [ArubaConfig]
GO
SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateCacheDateForCompany')
    DROP PROCEDURE dbo.[UpdateCacheDateForCompany]
GO

CREATE PROCEDURE [dbo].[UpdateCacheDateForCompany]
	@CacheName varchar(50), 
	@CompanyCode varchar(50),
	@CacheDate datetime
AS
BEGIN
	if exists (select * from CacheManager where CompanyCode = @CompanyCode and CacheName = @CacheName)
	
		update CacheManager
		   set CacheDate = @CacheDate
		 where CompanyCode = @CompanyCode
		   and CacheName = @CacheName
	else
		insert into CacheManager(CacheName,CompanyCode,BrandCode,CacheDate)
		values (@CacheName,@CompanyCode,null,@CacheDate)
	
END

GO
COMMIT
GO
