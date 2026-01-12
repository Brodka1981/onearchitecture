USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServicePopByProvinceCode')
    DROP PROCEDURE [dbo].[GetFiberServicePopByProvinceCode]
GO

CREATE PROCEDURE [dbo].[GetFiberServicePopByProvinceCode]
(	
	@FiberServiceConnectionTypeId INT,
	@ProvinceCode NVARCHAR(2)
)
AS
BEGIN

	SELECT Pop
	FROM FiberServicePops
	WHERE FiberServiceConnectionTypeId = @FiberServiceConnectionTypeId AND ProvinceCode = @ProvinceCode

END