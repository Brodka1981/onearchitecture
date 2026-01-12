USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AGBKA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AGBKA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CHAKA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CHAKA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CRDEA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CRDEA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FRAV1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FRAV1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ISAHA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ISAHA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MEBA1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MEBA1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PCAGA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PCAGA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PGCC1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PGCC1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PZAR1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PZAR1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RMACA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RMACA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RMCF1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RMCF1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SVBCA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SVBCA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TVATA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TVATA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'UDDIA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'UDDIA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VAAV1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VAAV1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VCBL1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VCBL1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VIEBA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VIEBA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VTAFA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VTAFA', @Kit = 'ARU_BG_002' END