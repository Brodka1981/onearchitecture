USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberCompleteAddress_OF_FTTH')
    DROP PROCEDURE [dbo].[GetFiberCompleteAddress_OF_FTTH]
GO

CREATE PROCEDURE [dbo].[GetFiberCompleteAddress_OF_FTTH]
(
    @EgonAddressNumberId BIGINT,
    @BuildingId VARCHAR(200)
)
AS
BEGIN

    SELECT 
        FCAN.EGONAddressNumberId,
        FCAN.BuildingId,
        FCA.IstatCityId,
        FCA.AddressPlaceName,
        FCA.AddressName,
        FCAN.AddressNumber,
        FBS.NumDaysSLA,
        FA.Code AS AreaCode,
        FCAN.POP,
        CONVERT(BIT, (CASE WHEN FTTHXGSPON_C.Pop IS NULL THEN 0 ELSE 1 END)) AS IsXgspon
    FROM FiberCityAddressNumbers FCAN
    JOIN FiberCityAddresses FCA ON FCA.EGONAddressId = FCAN.EGONAddressId
    LEFT JOIN FiberBuildingStates FBS ON FBS.AreaId = FCAN.AreaId AND FBS.BuildingStateId = FCAN.BuildingStateId 
    LEFT JOIN FiberAreas FA ON FA.AreaId = FCAN.AreaId
    LEFT JOIN OF_FTTHXGSPON_Coverage FTTHXGSPON_C ON FTTHXGSPON_C.Pop = FCAN.POP
    WHERE (@EgonAddressNumberId IS NULL OR FCAN.EGONAddressNumberId = @EgonAddressNumberId)
        AND (@BuildingId IS NULL OR FCAN.BuildingId = @BuildingId)

END