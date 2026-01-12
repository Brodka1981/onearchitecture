USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AG_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AG_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AGAD1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AGAD1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AGAJA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AGAJA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AGAZA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AGAZA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AL_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AL_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ALAEA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ALAEA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AN_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AN_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AN_03' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AN_03', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AO_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AO_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AOAGA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AOAGA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AOALA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AOALA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AOCCA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AOCCA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AOCUA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AOCUA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AP_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AP_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'APAKA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'APAKA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'APBCA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'APBCA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AQ_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AQ_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AQABA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AQABA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AQAIA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AQAIA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AQAZA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AQAZA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AQBVA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AQBVA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AR_01' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AR_01', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ARABA' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ARABA', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ARADA' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ARADA', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ARAMA' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ARAMA', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AT_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AT_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AVAEA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AVAEA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AVDAA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AVDAA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'AVDHA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'AVDHA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BA_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BA_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BA_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BA_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BA_03' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BA_03', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BA_04' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BA_04', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BA_05' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BA_05', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BA_06' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BA_06', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BGAGA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BGAGA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BGDH1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BGDH1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BGGKA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BGGKA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BGIHA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BGIHA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BLAJA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BLAJA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BN_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BN_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BNADA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BNADA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BNBY1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BNBY1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BNCCA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BNCCA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BO/FCO/1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BO/FCO/1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BO/FCO/2' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BO/FCO/2', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BOACA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BOACA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BOBDA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BOBDA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BOH_1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BOH_1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BOH_2' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BOH_2', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BOH_3' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BOH_3', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BR_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BR_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BS_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BS_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BS_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BS_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BSAVA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BSAVA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BSHP1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BSHP1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BT_03' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BT_03', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'BT_04' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'BT_04', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CA_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CA_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CA_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CA_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CA_03' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CA_03', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CB_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CB_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CBAGA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CBAGA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CBAMA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CBAMA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CEBZA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CEBZA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CEDQA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CEDQA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CH_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CH_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CH_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CH_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CH_03' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CH_03', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CHAAA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CHAAA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CHAEA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CHAEA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CHAQA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CHAQA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CHAQA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CHAQA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CHBUA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CHBUA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CHCIA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CHCIA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CHCJ1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CHCJ1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CL_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CL_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CL_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CL_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CLACA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CLACA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CLAGA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CLAGA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CLAIA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CLAIA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CNADA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CNADA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CNAPA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CNAPA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'COABA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'COABA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'COAGA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'COAGA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'COAMA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'COAMA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'COBBA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'COBBA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'COBGA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'COBGA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'COCTA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'COCTA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'COFMA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'COFMA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CR_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CR_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CRAJA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CRAJA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CREEA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CREEA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CREIA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CREIA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CS_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CS_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CT_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CT_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CT_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CT_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CT_03' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CT_03', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CTBCA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CTBCA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CTBIA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CTBIA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CTBOA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CTBOA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CTBQA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CTBQA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CTCAA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CTCAA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'CZ_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'CZ_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FC_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FC_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FE_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FE_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FEAFA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FEAFA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FEANA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FEANA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FEAPA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FEAPA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FEATA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FEATA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FEATA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FEATA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FEAV1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FEAV1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FG_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FG_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FG_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FG_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FI_01' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FI_01', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FI_02' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FI_02', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FI_03' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FI_03', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FI_04' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FI_04', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FI_05' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FI_05', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FI_07' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FI_07', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FIAGA' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FIAGA', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FIAUA' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FIAUA', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FRANA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FRANA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'FRBEA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'FRBEA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'GE_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'GE_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'GE_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'GE_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'GE_03' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'GE_03', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'GE_04' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'GE_04', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'GR_01' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'GR_01', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'GRABA' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'GRABA', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'GRADA' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'GRADA', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'GRAJA' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'GRAJA', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'GRAQA' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'GRAQA', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LCAP1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LCAP1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LCAUA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LCAUA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LE_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LE_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LI_01' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LI_01', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LIADA' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LIADA', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LT_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LT_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LT_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LT_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LTAOA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LTAOA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LU_02' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LU_02', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'LU_03' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'LU_03', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MB_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MB_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MBAAA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MBAAA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MBAUA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MBAUA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MBCAA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MBCAA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MC_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MC_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ME_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ME_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ME_03' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ME_03', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MEAGA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MEAGA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MEAJA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MEAJA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MEALA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MEALA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MEARA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MEARA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MEAWA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MEAWA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MEBFA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MEBFA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MEBKA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MEBKA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MEBWA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MEBWA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MEDLA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MEDLA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MEDO1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MEDO1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MEDUA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MEDUA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MEDXA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MEDXA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MI_34' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MI_34', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MI/FCO/1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MI/FCO/1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MI/FCO/10' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MI/FCO/10', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MI/FCO/2' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MI/FCO/2', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MI/FCO/3' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MI/FCO/3', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MI/FCO/4' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MI/FCO/4', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MI/FCO/5' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MI/FCO/5', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MI/FCO/6' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MI/FCO/6', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MI/FCO/7' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MI/FCO/7', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MI/FCO/8' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MI/FCO/8', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MI/FCO/9' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MI/FCO/9', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MIAEA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MIAEA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MICBA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MICBA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MICKA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MICKA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MIEB1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MIEB1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MIEXA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MIEXA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MIH_1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MIH_1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MIH_2' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MIH_2', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MIH_3' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MIH_3', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MIH_4' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MIH_4', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MIH_5' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MIH_5', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MNACA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MNACA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MO_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MO_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MOAEA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MOAEA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MT_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MT_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MTAAA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MTAAA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MTABA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MTABA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MTACA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MTACA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'MTAOA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'MTAOA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'NA_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'NA_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'NA_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'NA_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'NA_03' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'NA_03', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'NA_04' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'NA_04', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'NA_05' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'NA_05', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'NA_06' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'NA_06', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'NA_08' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'NA_08', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'NA_09' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'NA_09', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'NA_10' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'NA_10', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'NAAAA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'NAAAA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'NAAY1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'NAAY1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'NO_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'NO_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'NODCA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'NODCA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'OR_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'OR_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PA_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PA_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PA_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PA_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PA_03' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PA_03', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PA_04' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PA_04', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PAABA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PAABA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PACZA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PACZA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PADAA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PADAA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PC_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PC_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PD_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PD_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PD_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PD_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PDANA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PDANA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PDCZ1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PDCZ1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PDDQA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PDDQA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PDDZA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PDDZA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PE_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PE_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PE_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PE_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PEEBA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PEEBA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PEEKA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PEEKA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PG_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PG_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PG_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PG_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PG_04' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PG_04', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PGBLA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PGBLA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PI_01' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PI_01', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PIARA' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PIARA', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PIAUA' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PIAUA', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PNACA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PNACA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PNAEA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PNAEA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PNASA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PNASA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PNAXA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PNAXA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PO_01' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PO_01', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PO_02' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PO_02', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'POAEA' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'POAEA', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PR_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PR_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PV_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PV_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PZ_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PZ_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PZABA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PZABA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PZABA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PZABA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PZAGA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PZAGA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PZBQA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PZBQA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PZCT1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PZCT1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'PZDTA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'PZDTA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RA_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RA_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RC_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RC_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RE_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RE_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'REAMA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'REAMA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'REBPA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'REBPA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RG_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RG_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RGACA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RGACA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RI_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RI_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RM_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RM_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RM_09' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RM_09', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RM_16' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RM_16', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RM_18' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RM_18', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RM_19' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RM_19', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RM_33' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RM_33', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RM_34' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RM_34', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RMAPA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RMAPA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RMARA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RMARA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RMAUA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RMAUA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RMBAA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RMBAA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'RMDZA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'RMDZA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ROABA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ROABA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ROACA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ROACA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ROAVA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ROAVA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ROAVA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ROAVA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'ROBKA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'ROBKA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SA_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SA_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SAAFA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SAAFA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SABTA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SABTA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SADBA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SADBA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SAEPA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SAEPA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SAEQA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SAEQA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SAFVA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SAFVA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SIAEA' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SIAEA', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SIANA' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SIANA', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SIBBA' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SIBBA', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SIBI1' AND Kit = 'ARU_AR_001') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SIBI1', @Kit = 'ARU_AR_001' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SO_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SO_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SP_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SP_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SR_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SR_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SS_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SS_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SS_03' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SS_03', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'SVBBA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'SVBBA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TA_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TA_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TA_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TA_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TE_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TE_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TEAG1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TEAG1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TNABA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TNABA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TNALA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TNALA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TNCLA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TNCLA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TNDPA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TNDPA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TNEHA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TNEHA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TNFPA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TNFPA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TNICA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TNICA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TO/FCO/1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TO/FCO/1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TO/FCO/2' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TO/FCO/2', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TO/FCO/3' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TO/FCO/3', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TOH_1' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TOH_1', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TOH_2' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TOH_2', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TOH_3' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TOH_3', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TPABA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TPABA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TPAGA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TPAGA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TPAMA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TPAMA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TR_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TR_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TRACA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TRACA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TRAFA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TRAFA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TRANA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TRANA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TRAOA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TRAOA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TRAOA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TRAOA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TRAPA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TRAPA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TRBAA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TRBAA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TRBAA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TRBAA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TRBGA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TRBGA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TV_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TV_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'TVARA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'TVARA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'UD_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'UD_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'UD_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'UD_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'UDACA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'UDACA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'UDAKA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'UDAKA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'UDCDA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'UDCDA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VA_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VA_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VA_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VA_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VAAFA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VAAFA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VADDA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VADDA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VBACA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VBACA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VBARA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VBARA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VBCKA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VBCKA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VC_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VC_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VCBAA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VCBAA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VCBSA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VCBSA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VCBUA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VCBUA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VCCWA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VCCWA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VCDGA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VCDGA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VE_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VE_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VE_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VE_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VE_03' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VE_03', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VEAUA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VEAUA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VIAIA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VIAIA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VIAIA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VIAIA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VIAKA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VIAKA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VIBJA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VIBJA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VIDWA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VIDWA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VIENA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VIENA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VR_01' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VR_01', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VR_02' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VR_02', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VRBJA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VRBJA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VRBTA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VRBTA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VTARA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VTARA', @Kit = 'ARU_BG_002' END

IF NOT EXISTS (SELECT 1 FROM FiberServiceKits WHERE Pop = 'VTAWA' AND Kit = 'ARU_BG_002') BEGIN EXEC [AddFiberServiceKit] @Pop = 'VTAWA', @Kit = 'ARU_BG_002' END