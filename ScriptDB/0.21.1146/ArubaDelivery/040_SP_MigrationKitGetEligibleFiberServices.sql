USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'MigrationKitGetEligibleFiberServices')
    DROP PROCEDURE [dbo].[MigrationKitGetEligibleFiberServices]
GO

CREATE PROCEDURE [dbo].[MigrationKitGetEligibleFiberServices]
	@ProviderId INT,
	@ServiceId INT = NULL,
	@ServiceStatus INT = NULL,
	@RegionId INT = NULL,
	@ProvinceCode VARCHAR(64) = NULL,
	@PopFilterType INT,
	@PopFilter VARCHAR(100) = NULL,
	@Kit VARCHAR(100) = NULL,
	@Svlan INT = NULL,
	@Cvlan INT = NULL
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT DISTINCT
		FSCT.FiberServiceProviderId, FS.ServiceId, S.OrderID, FS.ConnectivityServiceStatusId,
		R.RegionID, P.Code AS ProvinceCode,
		FS.Pop, FS.Kit, FS.Svlan, FS.Cvlan,
		FSKP.Kit AS DefaultKit

	FROM FiberServices FS
	JOIN Services S ON S.ServiceID = FS.ServiceId
	JOIN FiberServicePops FSP ON FSP.Pop = FS.Pop
	JOIN FiberServiceConnectionTypes FSCT ON FSCT.FiberServiceConnectionTypeId = FSP.FiberServiceConnectionTypeId
	JOIN ArubaCommSys.dbo.CUST_Provinces P ON P.Code = SUBSTRING(FSP.Pop, 1, 2)
	JOIN ArubaCommSys.dbo.CUST_Regions R ON R.RegionID = P.RegionID
	JOIN FiberServiceKitsProvisioning FSKP ON FSKP.ProvinceCode = P.Code 
	JOIN FiberServiceKits FSK ON FSK.Pop = FS.Pop AND FSK.Kit = FS.Kit

	LEFT JOIN MigrationKitLines MKLINE ON MKLINE.FiberServiceId = FS.ServiceID
	LEFT JOIN MigrationKitLists MKL ON MKL.MigrationKitListId = MKLINE.MigrationKitListId AND MKL.IsDeleted = 0
	LEFT JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceWorkOrderId = MKLINE.WorkOrderId

	WHERE FSCT.FiberServiceProviderId = @ProviderId
		AND (@ServiceId IS NULL OR FS.ServiceId = @ServiceId)
		AND (@ServiceStatus IS NULL OR FS.ConnectivityServiceStatusId = @ServiceStatus)
		AND (@RegionId IS NULL OR R.RegionID = @RegionId)
		AND (@ProvinceCode IS NULL OR P.Code = @ProvinceCode)
		AND (@PopFilter IS NULL OR ((@PopFilterType = 0 AND FS.Pop LIKE REPLACE(@PopFilter, '_', '!_')+'%' ESCAPE '!') OR (@PopFilterType = 1 AND FS.Pop LIKE '%'+REPLACE(@PopFilter, '_', '!_')+'%' ESCAPE '!')))
		AND (@Kit IS NULL OR FS.Kit LIKE '%'+REPLACE(@Kit, '_', '!_')+'%' ESCAPE '!')
		AND (@Svlan IS NULL OR FS.Svlan = @Svlan)
		AND (@Cvlan IS NULL OR FS.Cvlan = @Cvlan)

	ORDER BY FS.ServiceId
	
END

GO

--EXEC [MigrationKitGetEligibleFiberServices] @ProviderId=1, @PopFilterType=1, @PopFilter='_'