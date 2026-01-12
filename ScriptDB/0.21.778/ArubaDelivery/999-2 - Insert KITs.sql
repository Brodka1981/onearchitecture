USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SIBJ1' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SIBJ1', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TRBCA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TRBCA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PTAI1' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PTAI1', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PTAB1' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PTAB1', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LIAO1' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LIAO1', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'GRAN1' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'GRAN1', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'GRAKA' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'GRAKA', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'GRAG1' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'GRAG1', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ARAY1' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ARAY1', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ARAWA' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ARAWA', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FI_06' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FI_06', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VTCAA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VTCAA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VRCT1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VRCT1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VRAN1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VRAN1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VIDE1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VIDE1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VICVA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VICVA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VICJ1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VICJ1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VIBG1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VIBG1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VIAGA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VIAGA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VCBVA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VCBVA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VAAJ1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VAAJ1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'UDCMA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'UDCMA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'UDAIA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'UDAIA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'UDAGA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'UDAGA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LOARA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LOARA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TPAT1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TPAT1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TPAS1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TPAS1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TOKH1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TOKH1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TOKA1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TOKA1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TOGX1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TOGX1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TOFQ1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TOFQ1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TOFFA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TOFFA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TOCT1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TOCT1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TOARA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TOARA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TNAYA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TNAYA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TEAO1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TEAO1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TEAL1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TEAL1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SRBIA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SRBIA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SOBX1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SOBX1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SOAU1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SOAU1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SADS1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SADS1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SADEA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SADEA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SABDA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SABDA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SAAEA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SAAEA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ROAZ1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ROAZ1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RNAPA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RNAPA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RNABA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RNABA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RMCT1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RMCT1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RMAV1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RMAV1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RMAA1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RMAA1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RIBMA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RIBMA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RIBJ1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RIBJ1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RIADA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RIADA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RGAF1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RGAF1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RGAE1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RGAE1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RAAR1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RAAR1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RAAQ1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RAAQ1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PZDM1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PZDM1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PZDG1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PZDG1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PZDE1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PZDE1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PZCS1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PZCS1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PZBT1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PZBT1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PZBOA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PZBOA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PZBG1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PZBG1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PZBA1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PZBA1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PZAY1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PZAY1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PUBQA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PUBQA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PUBKA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PUBKA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PRBN1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PRBN1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PNBTA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PNBTA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PGBVA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PGBVA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PGAGA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PGAGA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PEET1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PEET1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PDDP1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PDDP1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PDDL1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PDDL1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PDDK1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PDDK1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PDAZ1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PDAZ1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PDAV1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PDAV1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PCBL1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PCBL1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PCAHA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PCAHA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PACX1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PACX1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PACKA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PACKA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PACE1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PACE1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PABXA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PABXA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PABT1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PABT1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PABK1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PABK1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PAAY1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PAAY1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PAAT1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PAAT1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PAAS1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PAAS1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PAAH1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PAAH1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PAACA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PAACA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'NACJ1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'NACJ1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MTAN1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MTAN1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MTAHA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MTAHA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MOBHA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MOBHA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MOAZA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MOAZA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MNBU1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MNBU1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MNBBA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MNBBA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MNAT1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MNAT1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MIBN1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MIBN1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MIAWA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MIAWA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MIABA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MIABA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MEED1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MEED1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MEBV1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MEBV1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MEBI1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MEBI1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MEBC1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MEBC1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MEAQ1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MEAQ1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MEAMA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MEAMA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MCCA1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MCCA1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MCBY1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MCBY1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MCBH1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MCBH1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MCAZ1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MCAZ1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MCALA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MCALA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MBBU1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MBBU1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MBBC1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MBBC1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LTBD1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LTBD1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LTBA1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LTBA1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LTAY1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LTAY1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LTAX1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LTAX1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CN_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CN_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LOAO1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LOAO1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LOAE1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LOAE1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LCCU1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LCCU1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LCAY1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LCAY1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LCAGA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LCAGA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LCAFA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LCAFA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ISBY1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ISBY1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ISBT1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ISBT1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ISBR1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ISBR1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ISBP1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ISBP1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ISBL1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ISBL1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ISBH1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ISBH1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ISBG1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ISBG1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ISAN1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ISAN1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'IMABA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'IMABA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'GOAVA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'GOAVA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FRCR1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FRCR1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FRAS1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FRAS1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FMAP1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FMAP1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FMALA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FMALA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FMAF1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FMAF1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FMADA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FMADA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ENAG1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ENAG1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ENADA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ENADA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CTBJA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CTBJA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CTBFA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CTBFA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CTAG1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CTAG1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CRAXA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CRAXA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CODU1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CODU1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CHBE1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CHBE1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CHAT1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CHAT1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CHARA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CHARA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CEDSA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CEDSA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CEDG1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CEDG1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CEBN1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CEBN1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CEAL1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CEAL1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CBBLA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CBBLA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CBAW1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CBAW1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CBAEA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CBAEA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CBAAA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CBAAA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BSHK1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BSHK1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BSGT1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BSGT1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BSFS1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BSFS1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BSDN1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BSDN1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BSCZ1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BSCZ1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BSCB1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BSCB1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BSBE1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BSBE1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BLCC1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BLCC1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BLBU1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BLBU1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BLBE1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BLBE1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BLAO1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BLAO1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BLAIA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BLAIA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BIBZ1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BIBZ1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BIBL1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BIBL1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BIBB1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BIBB1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BIAL1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BIAL1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BGHZ1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BGHZ1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BGFNA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BGFNA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AVBW1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AVBW1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AVBK1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AVBK1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AVBAA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AVBAA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AVAM1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AVAM1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AVALA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AVALA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AVAGA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AVAGA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AQCR1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AQCR1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AQCN1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AQCN1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AQBM1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AQBM1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AQBE1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AQBE1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'APBF1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'APBF1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'APAVA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'APAVA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'APARA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'APARA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'APAF1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'APAF1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ANBBA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ANBBA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ANATA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ANATA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ALEM1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ALEM1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ALCR1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ALCR1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ALBC1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ALBC1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AGBLA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AGBLA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AGBD1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AGBD1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AGAGA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AGAGA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AGAEA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AGAEA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SU_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SU_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'NU_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'NU_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CE_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CE_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CB_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CB_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CH_04' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CH_04', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RM_38' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RM_38', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RM_32' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RM_32', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RM_28' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RM_28', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RM_22' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RM_22', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RM_08' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RM_08', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FC_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FC_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SV_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SV_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VI_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VI_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MB_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MB_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TO_09' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TO_09', @Kit = 'ARU_BG_002' END