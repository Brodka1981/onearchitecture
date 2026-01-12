USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AQALA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AQALA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ARAKA' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ARAKA', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CRCHA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CRCHA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FMAR1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FMAR1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PAAFA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PAAFA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PACHA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PACHA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TNAJA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TNAJA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'UDEY1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'UDEY1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'UDFDA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'UDFDA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VRCBA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VRCBA', @Kit = 'ARU_BG_002' END