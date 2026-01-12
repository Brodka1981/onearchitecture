USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AGBKA' AND Kit = 'ARU_BG_002' AND Svlan = 2636) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AGBKA', @Kit = 'ARU_BG_002', @Svlan = 2636, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CHAKA' AND Kit = 'ARU_BG_002' AND Svlan = 2635) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CHAKA', @Kit = 'ARU_BG_002', @Svlan = 2635, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CRDEA' AND Kit = 'ARU_BG_002' AND Svlan = 2205) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CRDEA', @Kit = 'ARU_BG_002', @Svlan = 2205, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FRAV1' AND Kit = 'ARU_BG_002' AND Svlan = 2155) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FRAV1', @Kit = 'ARU_BG_002', @Svlan = 2155, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ISAHA' AND Kit = 'ARU_BG_002' AND Svlan = 2631) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ISAHA', @Kit = 'ARU_BG_002', @Svlan = 2631, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MEBA1' AND Kit = 'ARU_BG_002' AND Svlan = 2197) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MEBA1', @Kit = 'ARU_BG_002', @Svlan = 2197, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PCAGA' AND Kit = 'ARU_BG_002' AND Svlan = 2133) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PCAGA', @Kit = 'ARU_BG_002', @Svlan = 2133, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PGCC1' AND Kit = 'ARU_BG_002' AND Svlan = 2153) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PGCC1', @Kit = 'ARU_BG_002', @Svlan = 2153, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PZAR1' AND Kit = 'ARU_BG_002' AND Svlan = 2220) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PZAR1', @Kit = 'ARU_BG_002', @Svlan = 2220, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RMACA' AND Kit = 'ARU_BG_002' AND Svlan = 2191) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RMACA', @Kit = 'ARU_BG_002', @Svlan = 2191, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RMCF1' AND Kit = 'ARU_BG_002' AND Svlan = 2166) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RMCF1', @Kit = 'ARU_BG_002', @Svlan = 2166, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SVBCA' AND Kit = 'ARU_BG_002' AND Svlan = 2169) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SVBCA', @Kit = 'ARU_BG_002', @Svlan = 2169, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TVATA' AND Kit = 'ARU_BG_002' AND Svlan = 2183) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TVATA', @Kit = 'ARU_BG_002', @Svlan = 2183, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'UDDIA' AND Kit = 'ARU_BG_002' AND Svlan = 2189) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'UDDIA', @Kit = 'ARU_BG_002', @Svlan = 2189, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VAAV1' AND Kit = 'ARU_BG_002' AND Svlan = 2234) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VAAV1', @Kit = 'ARU_BG_002', @Svlan = 2234, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VCBL1' AND Kit = 'ARU_BG_002' AND Svlan = 2655) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VCBL1', @Kit = 'ARU_BG_002', @Svlan = 2655, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VIEBA' AND Kit = 'ARU_BG_002' AND Svlan = 2633) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VIEBA', @Kit = 'ARU_BG_002', @Svlan = 2633, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VTAFA' AND Kit = 'ARU_BG_002' AND Svlan = 2190) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VTAFA', @Kit = 'ARU_BG_002', @Svlan = 2190, @Priority = 10 END