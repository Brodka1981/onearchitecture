USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FU_FW_FTTH_GPON') BEGIN EXEC [AddFiberServicePop] @Pop = 'FU_FW_FTTH_GPON', @FiberServiceConnectionTypeId = 2, @ProvinceCode = 'FU' END
IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PL_FW_FTTH_GPON') BEGIN EXEC [AddFiberServicePop] @Pop = 'PL_FW_FTTH_GPON', @FiberServiceConnectionTypeId = 2, @ProvinceCode = 'PL' END
IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'ZA_FW_FTTH_GPON') BEGIN EXEC [AddFiberServicePop] @Pop = 'ZA_FW_FTTH_GPON', @FiberServiceConnectionTypeId = 2, @ProvinceCode = 'ZA' END



IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FU_FW_FTTH_GPON' AND Kit = 'FWS9060116/b060/1/43') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FU_FW_FTTH_GPON', @Kit = 'FWS9060116/b060/1/43', @Port = '201' END
IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PL_FW_FTTH_GPON' AND Kit = 'FWS9060116/b060/1/43') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PL_FW_FTTH_GPON', @Kit = 'FWS9060116/b060/1/43', @Port = '201' END
IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ZA_FW_FTTH_GPON' AND Kit = 'FWS9060116/b060/1/43') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ZA_FW_FTTH_GPON', @Kit = 'FWS9060116/b060/1/43', @Port = '201' END



IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FU_FW_FTTH_GPON' AND Kit = 'FWS9060116/b060/1/43' AND Svlan = 38) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FU_FW_FTTH_GPON', @Kit = 'FWS9060116/b060/1/43', @Svlan = 38, @Priority = 10 END
IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PL_FW_FTTH_GPON' AND Kit = 'FWS9060116/b060/1/43' AND Svlan = 69) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PL_FW_FTTH_GPON', @Kit = 'FWS9060116/b060/1/43', @Svlan = 69, @Priority = 10 END
IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ZA_FW_FTTH_GPON' AND Kit = 'FWS9060116/b060/1/43' AND Svlan = 110) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ZA_FW_FTTH_GPON', @Kit = 'FWS9060116/b060/1/43', @Svlan = 110, @Priority = 10 END