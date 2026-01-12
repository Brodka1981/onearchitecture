USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AQALA' AND Kit = 'ARU_BG_002' AND Svlan = 3503) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AQALA', @Kit = 'ARU_BG_002', @Svlan = 3503, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ARAKA' AND Kit = 'ARU_AR_001' AND Svlan = 922) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ARAKA', @Kit = 'ARU_AR_001', @Svlan = 922, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CRCHA' AND Kit = 'ARU_BG_002' AND Svlan = 2942) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CRCHA', @Kit = 'ARU_BG_002', @Svlan = 2942, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FMAR1' AND Kit = 'ARU_BG_002' AND Svlan = 2943) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FMAR1', @Kit = 'ARU_BG_002', @Svlan = 2943, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PAAFA' AND Kit = 'ARU_BG_002' AND Svlan = 2738) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PAAFA', @Kit = 'ARU_BG_002', @Svlan = 2738, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PACHA' AND Kit = 'ARU_BG_002' AND Svlan = 2950) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PACHA', @Kit = 'ARU_BG_002', @Svlan = 2950, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TNAJA' AND Kit = 'ARU_BG_002' AND Svlan = 2175) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TNAJA', @Kit = 'ARU_BG_002', @Svlan = 2175, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'UDEY1' AND Kit = 'ARU_BG_002' AND Svlan = 3441) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'UDEY1', @Kit = 'ARU_BG_002', @Svlan = 3441, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'UDFDA' AND Kit = 'ARU_BG_002' AND Svlan = 2972) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'UDFDA', @Kit = 'ARU_BG_002', @Svlan = 2972, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VRCBA' AND Kit = 'ARU_BG_002' AND Svlan = 2974) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VRCBA', @Kit = 'ARU_BG_002', @Svlan = 2974, @Priority = 10 END