USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SIBJ1' AND Kit = 'ARU_AR_001' AND Svlan = 667) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SIBJ1', @Kit = 'ARU_AR_001', @Svlan = 667, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TRBCA' AND Kit = 'ARU_BG_002' AND Svlan = 638) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TRBCA', @Kit = 'ARU_BG_002', @Svlan = 638, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PTAI1' AND Kit = 'ARU_AR_001' AND Svlan = 391) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PTAI1', @Kit = 'ARU_AR_001', @Svlan = 391, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PTAB1' AND Kit = 'ARU_AR_001' AND Svlan = 450) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PTAB1', @Kit = 'ARU_AR_001', @Svlan = 450, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LIAO1' AND Kit = 'ARU_AR_001' AND Svlan = 642) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LIAO1', @Kit = 'ARU_AR_001', @Svlan = 642, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'GRAN1' AND Kit = 'ARU_AR_001' AND Svlan = 435) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'GRAN1', @Kit = 'ARU_AR_001', @Svlan = 435, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'GRAKA' AND Kit = 'ARU_AR_001' AND Svlan = 389) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'GRAKA', @Kit = 'ARU_AR_001', @Svlan = 389, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'GRAG1' AND Kit = 'ARU_AR_001' AND Svlan = 430) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'GRAG1', @Kit = 'ARU_AR_001', @Svlan = 430, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ARAY1' AND Kit = 'ARU_AR_001' AND Svlan = 640) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ARAY1', @Kit = 'ARU_AR_001', @Svlan = 640, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ARAWA' AND Kit = 'ARU_AR_001' AND Svlan = 333) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ARAWA', @Kit = 'ARU_AR_001', @Svlan = 333, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FI_06' AND Kit = 'ARU_AR_001' AND Svlan = 387) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FI_06', @Kit = 'ARU_AR_001', @Svlan = 387, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VTCAA' AND Kit = 'ARU_BG_002' AND Svlan = 639) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VTCAA', @Kit = 'ARU_BG_002', @Svlan = 639, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VRCT1' AND Kit = 'ARU_BG_002' AND Svlan = 3557) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VRCT1', @Kit = 'ARU_BG_002', @Svlan = 3557, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VRAN1' AND Kit = 'ARU_BG_002' AND Svlan = 372) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VRAN1', @Kit = 'ARU_BG_002', @Svlan = 372, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VIDE1' AND Kit = 'ARU_BG_002' AND Svlan = 3210) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VIDE1', @Kit = 'ARU_BG_002', @Svlan = 3210, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VICVA' AND Kit = 'ARU_BG_002' AND Svlan = 371) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VICVA', @Kit = 'ARU_BG_002', @Svlan = 371, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VICJ1' AND Kit = 'ARU_BG_002' AND Svlan = 3209) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VICJ1', @Kit = 'ARU_BG_002', @Svlan = 3209, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VIBG1' AND Kit = 'ARU_BG_002' AND Svlan = 370) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VIBG1', @Kit = 'ARU_BG_002', @Svlan = 370, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VIAGA' AND Kit = 'ARU_BG_002' AND Svlan = 369) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VIAGA', @Kit = 'ARU_BG_002', @Svlan = 369, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VCBVA' AND Kit = 'ARU_BG_002' AND Svlan = 427) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VCBVA', @Kit = 'ARU_BG_002', @Svlan = 427, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VAAJ1' AND Kit = 'ARU_BG_002' AND Svlan = 3207) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VAAJ1', @Kit = 'ARU_BG_002', @Svlan = 3207, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'UDCMA' AND Kit = 'ARU_BG_002' AND Svlan = 368) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'UDCMA', @Kit = 'ARU_BG_002', @Svlan = 368, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'UDAIA' AND Kit = 'ARU_BG_002' AND Svlan = 306) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'UDAIA', @Kit = 'ARU_BG_002', @Svlan = 306, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'UDAGA' AND Kit = 'ARU_BG_002' AND Svlan = 367) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'UDAGA', @Kit = 'ARU_BG_002', @Svlan = 367, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LOARA' AND Kit = 'ARU_BG_002' AND Svlan = 3181) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LOARA', @Kit = 'ARU_BG_002', @Svlan = 3181, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TPAT1' AND Kit = 'ARU_BG_002' AND Svlan = 359) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TPAT1', @Kit = 'ARU_BG_002', @Svlan = 359, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TPAS1' AND Kit = 'ARU_BG_002' AND Svlan = 352) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TPAS1', @Kit = 'ARU_BG_002', @Svlan = 352, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TOKH1' AND Kit = 'ARU_BG_002' AND Svlan = 426) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TOKH1', @Kit = 'ARU_BG_002', @Svlan = 426, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TOKA1' AND Kit = 'ARU_BG_002' AND Svlan = 3206) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TOKA1', @Kit = 'ARU_BG_002', @Svlan = 3206, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TOGX1' AND Kit = 'ARU_BG_002' AND Svlan = 3205) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TOGX1', @Kit = 'ARU_BG_002', @Svlan = 3205, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TOFQ1' AND Kit = 'ARU_BG_002' AND Svlan = 3204) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TOFQ1', @Kit = 'ARU_BG_002', @Svlan = 3204, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TOFFA' AND Kit = 'ARU_BG_002' AND Svlan = 421) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TOFFA', @Kit = 'ARU_BG_002', @Svlan = 421, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TOCT1' AND Kit = 'ARU_BG_002' AND Svlan = 420) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TOCT1', @Kit = 'ARU_BG_002', @Svlan = 420, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TOARA' AND Kit = 'ARU_BG_002' AND Svlan = 419) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TOARA', @Kit = 'ARU_BG_002', @Svlan = 419, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TNAYA' AND Kit = 'ARU_BG_002' AND Svlan = 3203) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TNAYA', @Kit = 'ARU_BG_002', @Svlan = 3203, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TEAO1' AND Kit = 'ARU_BG_002' AND Svlan = 358) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TEAO1', @Kit = 'ARU_BG_002', @Svlan = 358, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TEAL1' AND Kit = 'ARU_BG_002' AND Svlan = 3202) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TEAL1', @Kit = 'ARU_BG_002', @Svlan = 3202, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SRBIA' AND Kit = 'ARU_BG_002' AND Svlan = 636) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SRBIA', @Kit = 'ARU_BG_002', @Svlan = 636, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SOBX1' AND Kit = 'ARU_BG_002' AND Svlan = 3201) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SOBX1', @Kit = 'ARU_BG_002', @Svlan = 3201, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SOAU1' AND Kit = 'ARU_BG_002' AND Svlan = 305) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SOAU1', @Kit = 'ARU_BG_002', @Svlan = 305, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SADS1' AND Kit = 'ARU_BG_002' AND Svlan = 634) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SADS1', @Kit = 'ARU_BG_002', @Svlan = 634, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SADEA' AND Kit = 'ARU_BG_002' AND Svlan = 374) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SADEA', @Kit = 'ARU_BG_002', @Svlan = 374, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SABDA' AND Kit = 'ARU_BG_002' AND Svlan = 660) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SABDA', @Kit = 'ARU_BG_002', @Svlan = 660, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SAAEA' AND Kit = 'ARU_BG_002' AND Svlan = 664) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SAAEA', @Kit = 'ARU_BG_002', @Svlan = 664, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ROAZ1' AND Kit = 'ARU_BG_002' AND Svlan = 3200) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ROAZ1', @Kit = 'ARU_BG_002', @Svlan = 3200, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RNAPA' AND Kit = 'ARU_BG_002' AND Svlan = 661) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RNAPA', @Kit = 'ARU_BG_002', @Svlan = 661, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RNABA' AND Kit = 'ARU_BG_002' AND Svlan = 391) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RNABA', @Kit = 'ARU_BG_002', @Svlan = 391, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RMCT1' AND Kit = 'ARU_BG_002' AND Svlan = 625) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RMCT1', @Kit = 'ARU_BG_002', @Svlan = 625, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RMAV1' AND Kit = 'ARU_BG_002' AND Svlan = 654) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RMAV1', @Kit = 'ARU_BG_002', @Svlan = 654, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RMAA1' AND Kit = 'ARU_BG_002' AND Svlan = 1180) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RMAA1', @Kit = 'ARU_BG_002', @Svlan = 1180, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RIBMA' AND Kit = 'ARU_BG_002' AND Svlan = 626) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RIBMA', @Kit = 'ARU_BG_002', @Svlan = 626, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RIBJ1' AND Kit = 'ARU_BG_002' AND Svlan = 629) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RIBJ1', @Kit = 'ARU_BG_002', @Svlan = 629, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RIADA' AND Kit = 'ARU_BG_002' AND Svlan = 360) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RIADA', @Kit = 'ARU_BG_002', @Svlan = 360, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RGAF1' AND Kit = 'ARU_BG_002' AND Svlan = 1279) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RGAF1', @Kit = 'ARU_BG_002', @Svlan = 1279, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RGAE1' AND Kit = 'ARU_BG_002' AND Svlan = 633) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RGAE1', @Kit = 'ARU_BG_002', @Svlan = 633, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RAAR1' AND Kit = 'ARU_BG_002' AND Svlan = 3198) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RAAR1', @Kit = 'ARU_BG_002', @Svlan = 3198, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RAAQ1' AND Kit = 'ARU_BG_002' AND Svlan = 392) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RAAQ1', @Kit = 'ARU_BG_002', @Svlan = 392, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PZDM1' AND Kit = 'ARU_BG_002' AND Svlan = 655) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PZDM1', @Kit = 'ARU_BG_002', @Svlan = 655, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PZDG1' AND Kit = 'ARU_BG_002' AND Svlan = 624) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PZDG1', @Kit = 'ARU_BG_002', @Svlan = 624, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PZDE1' AND Kit = 'ARU_BG_002' AND Svlan = 652) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PZDE1', @Kit = 'ARU_BG_002', @Svlan = 652, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PZCS1' AND Kit = 'ARU_BG_002' AND Svlan = 649) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PZCS1', @Kit = 'ARU_BG_002', @Svlan = 649, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PZBT1' AND Kit = 'ARU_BG_002' AND Svlan = 653) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PZBT1', @Kit = 'ARU_BG_002', @Svlan = 653, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PZBOA' AND Kit = 'ARU_BG_002' AND Svlan = 373) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PZBOA', @Kit = 'ARU_BG_002', @Svlan = 373, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PZBG1' AND Kit = 'ARU_BG_002' AND Svlan = 647) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PZBG1', @Kit = 'ARU_BG_002', @Svlan = 647, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PZBA1' AND Kit = 'ARU_BG_002' AND Svlan = 645) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PZBA1', @Kit = 'ARU_BG_002', @Svlan = 645, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PZAY1' AND Kit = 'ARU_BG_002' AND Svlan = 662) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PZAY1', @Kit = 'ARU_BG_002', @Svlan = 662, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PUBQA' AND Kit = 'ARU_BG_002' AND Svlan = 622) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PUBQA', @Kit = 'ARU_BG_002', @Svlan = 622, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PUBKA' AND Kit = 'ARU_BG_002' AND Svlan = 612) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PUBKA', @Kit = 'ARU_BG_002', @Svlan = 612, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PRBN1' AND Kit = 'ARU_BG_002' AND Svlan = 3197) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PRBN1', @Kit = 'ARU_BG_002', @Svlan = 3197, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PNBTA' AND Kit = 'ARU_BG_002' AND Svlan = 346) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PNBTA', @Kit = 'ARU_BG_002', @Svlan = 346, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PGBVA' AND Kit = 'ARU_BG_002' AND Svlan = 619) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PGBVA', @Kit = 'ARU_BG_002', @Svlan = 619, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PGAGA' AND Kit = 'ARU_BG_002' AND Svlan = 620) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PGAGA', @Kit = 'ARU_BG_002', @Svlan = 620, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PEET1' AND Kit = 'ARU_BG_002' AND Svlan = 357) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PEET1', @Kit = 'ARU_BG_002', @Svlan = 357, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PDDP1' AND Kit = 'ARU_BG_002' AND Svlan = 363) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PDDP1', @Kit = 'ARU_BG_002', @Svlan = 363, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PDDL1' AND Kit = 'ARU_BG_002' AND Svlan = 1173) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PDDL1', @Kit = 'ARU_BG_002', @Svlan = 1173, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PDDK1' AND Kit = 'ARU_BG_002' AND Svlan = 365) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PDDK1', @Kit = 'ARU_BG_002', @Svlan = 365, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PDAZ1' AND Kit = 'ARU_BG_002' AND Svlan = 3195) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PDAZ1', @Kit = 'ARU_BG_002', @Svlan = 3195, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PDAV1' AND Kit = 'ARU_BG_002' AND Svlan = 366) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PDAV1', @Kit = 'ARU_BG_002', @Svlan = 366, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PCBL1' AND Kit = 'ARU_BG_002' AND Svlan = 1172) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PCBL1', @Kit = 'ARU_BG_002', @Svlan = 1172, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PCAHA' AND Kit = 'ARU_BG_002' AND Svlan = 3196) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PCAHA', @Kit = 'ARU_BG_002', @Svlan = 3196, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PACX1' AND Kit = 'ARU_BG_002' AND Svlan = 1119) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PACX1', @Kit = 'ARU_BG_002', @Svlan = 1119, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PACKA' AND Kit = 'ARU_BG_002' AND Svlan = 621) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PACKA', @Kit = 'ARU_BG_002', @Svlan = 621, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PACE1' AND Kit = 'ARU_BG_002' AND Svlan = 1160) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PACE1', @Kit = 'ARU_BG_002', @Svlan = 1160, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PABXA' AND Kit = 'ARU_BG_002' AND Svlan = 323) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PABXA', @Kit = 'ARU_BG_002', @Svlan = 323, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PABT1' AND Kit = 'ARU_BG_002' AND Svlan = 347) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PABT1', @Kit = 'ARU_BG_002', @Svlan = 347, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PABK1' AND Kit = 'ARU_BG_002' AND Svlan = 317) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PABK1', @Kit = 'ARU_BG_002', @Svlan = 317, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PAAY1' AND Kit = 'ARU_BG_002' AND Svlan = 623) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PAAY1', @Kit = 'ARU_BG_002', @Svlan = 623, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PAAT1' AND Kit = 'ARU_BG_002' AND Svlan = 623) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PAAT1', @Kit = 'ARU_BG_002', @Svlan = 623, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PAAS1' AND Kit = 'ARU_BG_002' AND Svlan = 319) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PAAS1', @Kit = 'ARU_BG_002', @Svlan = 319, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PAAH1' AND Kit = 'ARU_BG_002' AND Svlan = 317) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PAAH1', @Kit = 'ARU_BG_002', @Svlan = 317, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PAACA' AND Kit = 'ARU_BG_002' AND Svlan = 318) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PAACA', @Kit = 'ARU_BG_002', @Svlan = 318, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'NACJ1' AND Kit = 'ARU_BG_002' AND Svlan = 347) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'NACJ1', @Kit = 'ARU_BG_002', @Svlan = 347, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MTAN1' AND Kit = 'ARU_BG_002' AND Svlan = 356) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MTAN1', @Kit = 'ARU_BG_002', @Svlan = 356, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MTAHA' AND Kit = 'ARU_BG_002' AND Svlan = 355) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MTAHA', @Kit = 'ARU_BG_002', @Svlan = 355, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MOBHA' AND Kit = 'ARU_BG_002' AND Svlan = 390) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MOBHA', @Kit = 'ARU_BG_002', @Svlan = 390, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MOAZA' AND Kit = 'ARU_BG_002' AND Svlan = 379) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MOAZA', @Kit = 'ARU_BG_002', @Svlan = 379, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MNBU1' AND Kit = 'ARU_BG_002' AND Svlan = 3194) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MNBU1', @Kit = 'ARU_BG_002', @Svlan = 3194, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MNBBA' AND Kit = 'ARU_BG_002' AND Svlan = 3193) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MNBBA', @Kit = 'ARU_BG_002', @Svlan = 3193, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MNAT1' AND Kit = 'ARU_BG_002' AND Svlan = 344) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MNAT1', @Kit = 'ARU_BG_002', @Svlan = 344, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MIBN1' AND Kit = 'ARU_BG_002' AND Svlan = 304) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MIBN1', @Kit = 'ARU_BG_002', @Svlan = 304, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MIAWA' AND Kit = 'ARU_BG_002' AND Svlan = 3192) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MIAWA', @Kit = 'ARU_BG_002', @Svlan = 3192, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MIABA' AND Kit = 'ARU_BG_002' AND Svlan = 3191) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MIABA', @Kit = 'ARU_BG_002', @Svlan = 3191, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MEED1' AND Kit = 'ARU_BG_002' AND Svlan = 596) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MEED1', @Kit = 'ARU_BG_002', @Svlan = 596, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MEBV1' AND Kit = 'ARU_BG_002' AND Svlan = 3190) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MEBV1', @Kit = 'ARU_BG_002', @Svlan = 3190, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MEBI1' AND Kit = 'ARU_BG_002' AND Svlan = 316) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MEBI1', @Kit = 'ARU_BG_002', @Svlan = 316, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MEBC1' AND Kit = 'ARU_BG_002' AND Svlan = 595) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MEBC1', @Kit = 'ARU_BG_002', @Svlan = 595, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MEAQ1' AND Kit = 'ARU_BG_002' AND Svlan = 3189) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MEAQ1', @Kit = 'ARU_BG_002', @Svlan = 3189, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MEAMA' AND Kit = 'ARU_BG_002' AND Svlan = 418) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MEAMA', @Kit = 'ARU_BG_002', @Svlan = 418, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MCCA1' AND Kit = 'ARU_BG_002' AND Svlan = 3188) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MCCA1', @Kit = 'ARU_BG_002', @Svlan = 3188, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MCBY1' AND Kit = 'ARU_BG_002' AND Svlan = 3187) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MCBY1', @Kit = 'ARU_BG_002', @Svlan = 3187, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MCBH1' AND Kit = 'ARU_BG_002' AND Svlan = 3186) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MCBH1', @Kit = 'ARU_BG_002', @Svlan = 3186, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MCAZ1' AND Kit = 'ARU_BG_002' AND Svlan = 3185) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MCAZ1', @Kit = 'ARU_BG_002', @Svlan = 3185, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MCALA' AND Kit = 'ARU_BG_002' AND Svlan = 3184) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MCALA', @Kit = 'ARU_BG_002', @Svlan = 3184, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MBBU1' AND Kit = 'ARU_BG_002' AND Svlan = 3183) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MBBU1', @Kit = 'ARU_BG_002', @Svlan = 3183, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MBBC1' AND Kit = 'ARU_BG_002' AND Svlan = 3182) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MBBC1', @Kit = 'ARU_BG_002', @Svlan = 3182, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LTBD1' AND Kit = 'ARU_BG_002' AND Svlan = 594) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LTBD1', @Kit = 'ARU_BG_002', @Svlan = 594, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LTBA1' AND Kit = 'ARU_BG_002' AND Svlan = 592) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LTBA1', @Kit = 'ARU_BG_002', @Svlan = 592, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LTAY1' AND Kit = 'ARU_BG_002' AND Svlan = 591) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LTAY1', @Kit = 'ARU_BG_002', @Svlan = 591, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LTAX1' AND Kit = 'ARU_BG_002' AND Svlan = 589) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LTAX1', @Kit = 'ARU_BG_002', @Svlan = 589, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CN_01' AND Kit = 'ARU_BG_002' AND Svlan = 416) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CN_01', @Kit = 'ARU_BG_002', @Svlan = 416, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LOAO1' AND Kit = 'ARU_BG_002' AND Svlan = 3180) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LOAO1', @Kit = 'ARU_BG_002', @Svlan = 3180, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LOAE1' AND Kit = 'ARU_BG_002' AND Svlan = 3179) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LOAE1', @Kit = 'ARU_BG_002', @Svlan = 3179, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LCCU1' AND Kit = 'ARU_BG_002' AND Svlan = 3178) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LCCU1', @Kit = 'ARU_BG_002', @Svlan = 3178, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LCAY1' AND Kit = 'ARU_BG_002' AND Svlan = 3177) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LCAY1', @Kit = 'ARU_BG_002', @Svlan = 3177, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LCAGA' AND Kit = 'ARU_BG_002' AND Svlan = 3176) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LCAGA', @Kit = 'ARU_BG_002', @Svlan = 3176, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LCAFA' AND Kit = 'ARU_BG_002' AND Svlan = 3175) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LCAFA', @Kit = 'ARU_BG_002', @Svlan = 3175, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ISBY1' AND Kit = 'ARU_BG_002' AND Svlan = 585) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ISBY1', @Kit = 'ARU_BG_002', @Svlan = 585, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ISBT1' AND Kit = 'ARU_BG_002' AND Svlan = 354) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ISBT1', @Kit = 'ARU_BG_002', @Svlan = 354, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ISBR1' AND Kit = 'ARU_BG_002' AND Svlan = 351) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ISBR1', @Kit = 'ARU_BG_002', @Svlan = 351, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ISBP1' AND Kit = 'ARU_BG_002' AND Svlan = 350) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ISBP1', @Kit = 'ARU_BG_002', @Svlan = 350, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ISBL1' AND Kit = 'ARU_BG_002' AND Svlan = 349) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ISBL1', @Kit = 'ARU_BG_002', @Svlan = 349, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ISBH1' AND Kit = 'ARU_BG_002' AND Svlan = 348) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ISBH1', @Kit = 'ARU_BG_002', @Svlan = 348, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ISBG1' AND Kit = 'ARU_BG_002' AND Svlan = 345) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ISBG1', @Kit = 'ARU_BG_002', @Svlan = 345, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ISAN1' AND Kit = 'ARU_BG_002' AND Svlan = 343) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ISAN1', @Kit = 'ARU_BG_002', @Svlan = 343, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'IMABA' AND Kit = 'ARU_BG_002' AND Svlan = 302) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'IMABA', @Kit = 'ARU_BG_002', @Svlan = 302, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'GOAVA' AND Kit = 'ARU_BG_002' AND Svlan = 342) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'GOAVA', @Kit = 'ARU_BG_002', @Svlan = 342, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FRCR1' AND Kit = 'ARU_BG_002' AND Svlan = 584) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FRCR1', @Kit = 'ARU_BG_002', @Svlan = 584, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FRAS1' AND Kit = 'ARU_BG_002' AND Svlan = 583) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FRAS1', @Kit = 'ARU_BG_002', @Svlan = 583, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FMAP1' AND Kit = 'ARU_BG_002' AND Svlan = 3174) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FMAP1', @Kit = 'ARU_BG_002', @Svlan = 3174, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FMALA' AND Kit = 'ARU_BG_002' AND Svlan = 580) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FMALA', @Kit = 'ARU_BG_002', @Svlan = 580, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FMAF1' AND Kit = 'ARU_BG_002' AND Svlan = 579) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FMAF1', @Kit = 'ARU_BG_002', @Svlan = 579, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FMADA' AND Kit = 'ARU_BG_002' AND Svlan = 572) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FMADA', @Kit = 'ARU_BG_002', @Svlan = 572, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ENAG1' AND Kit = 'ARU_BG_002' AND Svlan = 364) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ENAG1', @Kit = 'ARU_BG_002', @Svlan = 364, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ENADA' AND Kit = 'ARU_BG_002' AND Svlan = 570) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ENADA', @Kit = 'ARU_BG_002', @Svlan = 570, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CTBJA' AND Kit = 'ARU_BG_002' AND Svlan = 353) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CTBJA', @Kit = 'ARU_BG_002', @Svlan = 353, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CTBFA' AND Kit = 'ARU_BG_002' AND Svlan = 315) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CTBFA', @Kit = 'ARU_BG_002', @Svlan = 315, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CTAG1' AND Kit = 'ARU_BG_002' AND Svlan = 310) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CTAG1', @Kit = 'ARU_BG_002', @Svlan = 310, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CRAXA' AND Kit = 'ARU_BG_002' AND Svlan = 3173) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CRAXA', @Kit = 'ARU_BG_002', @Svlan = 3173, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CODU1' AND Kit = 'ARU_BG_002' AND Svlan = 3172) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CODU1', @Kit = 'ARU_BG_002', @Svlan = 3172, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CHBE1' AND Kit = 'ARU_BG_002' AND Svlan = 341) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CHBE1', @Kit = 'ARU_BG_002', @Svlan = 341, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CHAT1' AND Kit = 'ARU_BG_002' AND Svlan = 340) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CHAT1', @Kit = 'ARU_BG_002', @Svlan = 340, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CHARA' AND Kit = 'ARU_BG_002' AND Svlan = 3171) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CHARA', @Kit = 'ARU_BG_002', @Svlan = 3171, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CEDSA' AND Kit = 'ARU_BG_002' AND Svlan = 569) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CEDSA', @Kit = 'ARU_BG_002', @Svlan = 569, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CEDG1' AND Kit = 'ARU_BG_002' AND Svlan = 548) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CEDG1', @Kit = 'ARU_BG_002', @Svlan = 548, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CEBN1' AND Kit = 'ARU_BG_002' AND Svlan = 547) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CEBN1', @Kit = 'ARU_BG_002', @Svlan = 547, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CEAL1' AND Kit = 'ARU_BG_002' AND Svlan = 1223) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CEAL1', @Kit = 'ARU_BG_002', @Svlan = 1223, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CBBLA' AND Kit = 'ARU_BG_002' AND Svlan = 339) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CBBLA', @Kit = 'ARU_BG_002', @Svlan = 339, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CBAW1' AND Kit = 'ARU_BG_002' AND Svlan = 338) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CBAW1', @Kit = 'ARU_BG_002', @Svlan = 338, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CBAEA' AND Kit = 'ARU_BG_002' AND Svlan = 303) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CBAEA', @Kit = 'ARU_BG_002', @Svlan = 303, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CBAAA' AND Kit = 'ARU_BG_002' AND Svlan = 337) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CBAAA', @Kit = 'ARU_BG_002', @Svlan = 337, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BSHK1' AND Kit = 'ARU_BG_002' AND Svlan = 3170) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BSHK1', @Kit = 'ARU_BG_002', @Svlan = 3170, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BSGT1' AND Kit = 'ARU_BG_002' AND Svlan = 3169) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BSGT1', @Kit = 'ARU_BG_002', @Svlan = 3169, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BSFS1' AND Kit = 'ARU_BG_002' AND Svlan = 3168) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BSFS1', @Kit = 'ARU_BG_002', @Svlan = 3168, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BSDN1' AND Kit = 'ARU_BG_002' AND Svlan = 3167) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BSDN1', @Kit = 'ARU_BG_002', @Svlan = 3167, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BSCZ1' AND Kit = 'ARU_BG_002' AND Svlan = 3166) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BSCZ1', @Kit = 'ARU_BG_002', @Svlan = 3166, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BSCB1' AND Kit = 'ARU_BG_002' AND Svlan = 3165) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BSCB1', @Kit = 'ARU_BG_002', @Svlan = 3165, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BSBE1' AND Kit = 'ARU_BG_002' AND Svlan = 3164) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BSBE1', @Kit = 'ARU_BG_002', @Svlan = 3164, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BLCC1' AND Kit = 'ARU_BG_002' AND Svlan = 336) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BLCC1', @Kit = 'ARU_BG_002', @Svlan = 336, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BLBU1' AND Kit = 'ARU_BG_002' AND Svlan = 335) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BLBU1', @Kit = 'ARU_BG_002', @Svlan = 335, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BLBE1' AND Kit = 'ARU_BG_002' AND Svlan = 331) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BLBE1', @Kit = 'ARU_BG_002', @Svlan = 331, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BLAO1' AND Kit = 'ARU_BG_002' AND Svlan = 3163) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BLAO1', @Kit = 'ARU_BG_002', @Svlan = 3163, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BLAIA' AND Kit = 'ARU_BG_002' AND Svlan = 534) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BLAIA', @Kit = 'ARU_BG_002', @Svlan = 534, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BIBZ1' AND Kit = 'ARU_BG_002' AND Svlan = 3162) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BIBZ1', @Kit = 'ARU_BG_002', @Svlan = 3162, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BIBL1' AND Kit = 'ARU_BG_002' AND Svlan = 3161) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BIBL1', @Kit = 'ARU_BG_002', @Svlan = 3161, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BIBB1' AND Kit = 'ARU_BG_002' AND Svlan = 3160) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BIBB1', @Kit = 'ARU_BG_002', @Svlan = 3160, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BIAL1' AND Kit = 'ARU_BG_002' AND Svlan = 3159) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BIAL1', @Kit = 'ARU_BG_002', @Svlan = 3159, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BGHZ1' AND Kit = 'ARU_BG_002' AND Svlan = 3158) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BGHZ1', @Kit = 'ARU_BG_002', @Svlan = 3158, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BGFNA' AND Kit = 'ARU_BG_002' AND Svlan = 3157) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BGFNA', @Kit = 'ARU_BG_002', @Svlan = 3157, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AVBW1' AND Kit = 'ARU_BG_002' AND Svlan = 334) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AVBW1', @Kit = 'ARU_BG_002', @Svlan = 334, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AVBK1' AND Kit = 'ARU_BG_002' AND Svlan = 533) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AVBK1', @Kit = 'ARU_BG_002', @Svlan = 533, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AVBAA' AND Kit = 'ARU_BG_002' AND Svlan = 301) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AVBAA', @Kit = 'ARU_BG_002', @Svlan = 301, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AVAM1' AND Kit = 'ARU_BG_002' AND Svlan = 529) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AVAM1', @Kit = 'ARU_BG_002', @Svlan = 529, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AVALA' AND Kit = 'ARU_BG_002' AND Svlan = 1220) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AVALA', @Kit = 'ARU_BG_002', @Svlan = 1220, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AVAGA' AND Kit = 'ARU_BG_002' AND Svlan = 1213) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AVAGA', @Kit = 'ARU_BG_002', @Svlan = 1213, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AQCR1' AND Kit = 'ARU_BG_002' AND Svlan = 520) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AQCR1', @Kit = 'ARU_BG_002', @Svlan = 520, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AQCN1' AND Kit = 'ARU_BG_002' AND Svlan = 3156) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AQCN1', @Kit = 'ARU_BG_002', @Svlan = 3156, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AQBM1' AND Kit = 'ARU_BG_002' AND Svlan = 333) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AQBM1', @Kit = 'ARU_BG_002', @Svlan = 333, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AQBE1' AND Kit = 'ARU_BG_002' AND Svlan = 325) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AQBE1', @Kit = 'ARU_BG_002', @Svlan = 325, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'APBF1' AND Kit = 'ARU_BG_002' AND Svlan = 519) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'APBF1', @Kit = 'ARU_BG_002', @Svlan = 519, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'APAVA' AND Kit = 'ARU_BG_002' AND Svlan = 330) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'APAVA', @Kit = 'ARU_BG_002', @Svlan = 330, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'APARA' AND Kit = 'ARU_BG_002' AND Svlan = 329) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'APARA', @Kit = 'ARU_BG_002', @Svlan = 329, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'APAF1' AND Kit = 'ARU_BG_002' AND Svlan = 515) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'APAF1', @Kit = 'ARU_BG_002', @Svlan = 515, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ANBBA' AND Kit = 'ARU_BG_002' AND Svlan = 514) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ANBBA', @Kit = 'ARU_BG_002', @Svlan = 514, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ANATA' AND Kit = 'ARU_BG_002' AND Svlan = 512) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ANATA', @Kit = 'ARU_BG_002', @Svlan = 512, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ALEM1' AND Kit = 'ARU_BG_002' AND Svlan = 3155) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ALEM1', @Kit = 'ARU_BG_002', @Svlan = 3155, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ALCR1' AND Kit = 'ARU_BG_002' AND Svlan = 3154) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ALCR1', @Kit = 'ARU_BG_002', @Svlan = 3154, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ALBC1' AND Kit = 'ARU_BG_002' AND Svlan = 3153) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ALBC1', @Kit = 'ARU_BG_002', @Svlan = 3153, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AGBLA' AND Kit = 'ARU_BG_002' AND Svlan = 511) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AGBLA', @Kit = 'ARU_BG_002', @Svlan = 511, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AGBD1' AND Kit = 'ARU_BG_002' AND Svlan = 1179) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AGBD1', @Kit = 'ARU_BG_002', @Svlan = 1179, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AGAGA' AND Kit = 'ARU_BG_002' AND Svlan = 324) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AGAGA', @Kit = 'ARU_BG_002', @Svlan = 324, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AGAEA' AND Kit = 'ARU_BG_002' AND Svlan = 507) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AGAEA', @Kit = 'ARU_BG_002', @Svlan = 507, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SU_01' AND Kit = 'ARU_BG_002' AND Svlan = 327) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SU_01', @Kit = 'ARU_BG_002', @Svlan = 327, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'NU_01' AND Kit = 'ARU_BG_002' AND Svlan = 326) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'NU_01', @Kit = 'ARU_BG_002', @Svlan = 326, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CE_01' AND Kit = 'ARU_BG_002' AND Svlan = 332) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CE_01', @Kit = 'ARU_BG_002', @Svlan = 332, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CB_02' AND Kit = 'ARU_BG_002' AND Svlan = 322) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CB_02', @Kit = 'ARU_BG_002', @Svlan = 322, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CH_04' AND Kit = 'ARU_BG_002' AND Svlan = 321) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CH_04', @Kit = 'ARU_BG_002', @Svlan = 321, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RM_38' AND Kit = 'ARU_BG_002' AND Svlan = 505) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RM_38', @Kit = 'ARU_BG_002', @Svlan = 505, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RM_32' AND Kit = 'ARU_BG_002' AND Svlan = 502) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RM_32', @Kit = 'ARU_BG_002', @Svlan = 502, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RM_28' AND Kit = 'ARU_BG_002' AND Svlan = 501) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RM_28', @Kit = 'ARU_BG_002', @Svlan = 501, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RM_22' AND Kit = 'ARU_BG_002' AND Svlan = 496) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RM_22', @Kit = 'ARU_BG_002', @Svlan = 496, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RM_08' AND Kit = 'ARU_BG_002' AND Svlan = 488) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RM_08', @Kit = 'ARU_BG_002', @Svlan = 488, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FC_02' AND Kit = 'ARU_BG_002' AND Svlan = 378) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FC_02', @Kit = 'ARU_BG_002', @Svlan = 378, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SV_01' AND Kit = 'ARU_BG_002' AND Svlan = 300) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SV_01', @Kit = 'ARU_BG_002', @Svlan = 300, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VI_02' AND Kit = 'ARU_BG_002' AND Svlan = 328) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VI_02', @Kit = 'ARU_BG_002', @Svlan = 328, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MB_02' AND Kit = 'ARU_BG_002' AND Svlan = 3152) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MB_02', @Kit = 'ARU_BG_002', @Svlan = 3152, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TO_09' AND Kit = 'ARU_BG_002' AND Svlan = 417) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TO_09', @Kit = 'ARU_BG_002', @Svlan = 417, @Priority = 10 END