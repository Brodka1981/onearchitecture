USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AG_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'AG_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AGAD1') BEGIN EXEC [AddFiberServicePop] @Pop = 'AGAD1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AGAJA') BEGIN EXEC [AddFiberServicePop] @Pop = 'AGAJA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AGAZA') BEGIN EXEC [AddFiberServicePop] @Pop = 'AGAZA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AL_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'AL_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'ALAEA') BEGIN EXEC [AddFiberServicePop] @Pop = 'ALAEA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AN_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'AN_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AN_03') BEGIN EXEC [AddFiberServicePop] @Pop = 'AN_03' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AO_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'AO_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AOAGA') BEGIN EXEC [AddFiberServicePop] @Pop = 'AOAGA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AOALA') BEGIN EXEC [AddFiberServicePop] @Pop = 'AOALA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AOCCA') BEGIN EXEC [AddFiberServicePop] @Pop = 'AOCCA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AOCUA') BEGIN EXEC [AddFiberServicePop] @Pop = 'AOCUA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AP_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'AP_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'APAKA') BEGIN EXEC [AddFiberServicePop] @Pop = 'APAKA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'APBCA') BEGIN EXEC [AddFiberServicePop] @Pop = 'APBCA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AQ_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'AQ_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AQABA') BEGIN EXEC [AddFiberServicePop] @Pop = 'AQABA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AQAIA') BEGIN EXEC [AddFiberServicePop] @Pop = 'AQAIA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AQAZA') BEGIN EXEC [AddFiberServicePop] @Pop = 'AQAZA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AQBVA') BEGIN EXEC [AddFiberServicePop] @Pop = 'AQBVA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AR_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'AR_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'ARABA') BEGIN EXEC [AddFiberServicePop] @Pop = 'ARABA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'ARADA') BEGIN EXEC [AddFiberServicePop] @Pop = 'ARADA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'ARAMA') BEGIN EXEC [AddFiberServicePop] @Pop = 'ARAMA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AT_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'AT_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AVAEA') BEGIN EXEC [AddFiberServicePop] @Pop = 'AVAEA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AVDAA') BEGIN EXEC [AddFiberServicePop] @Pop = 'AVDAA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AVDHA') BEGIN EXEC [AddFiberServicePop] @Pop = 'AVDHA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BA_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'BA_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BA_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'BA_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BA_03') BEGIN EXEC [AddFiberServicePop] @Pop = 'BA_03' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BA_04') BEGIN EXEC [AddFiberServicePop] @Pop = 'BA_04' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BA_05') BEGIN EXEC [AddFiberServicePop] @Pop = 'BA_05' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BA_06') BEGIN EXEC [AddFiberServicePop] @Pop = 'BA_06' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BGAGA') BEGIN EXEC [AddFiberServicePop] @Pop = 'BGAGA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BGDH1') BEGIN EXEC [AddFiberServicePop] @Pop = 'BGDH1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BGGKA') BEGIN EXEC [AddFiberServicePop] @Pop = 'BGGKA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BGIHA') BEGIN EXEC [AddFiberServicePop] @Pop = 'BGIHA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BLAJA') BEGIN EXEC [AddFiberServicePop] @Pop = 'BLAJA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BN_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'BN_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BNADA') BEGIN EXEC [AddFiberServicePop] @Pop = 'BNADA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BNBY1') BEGIN EXEC [AddFiberServicePop] @Pop = 'BNBY1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BNCCA') BEGIN EXEC [AddFiberServicePop] @Pop = 'BNCCA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BO/FCO/1') BEGIN EXEC [AddFiberServicePop] @Pop = 'BO/FCO/1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BO/FCO/2') BEGIN EXEC [AddFiberServicePop] @Pop = 'BO/FCO/2' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BOACA') BEGIN EXEC [AddFiberServicePop] @Pop = 'BOACA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BOBDA') BEGIN EXEC [AddFiberServicePop] @Pop = 'BOBDA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BOH_1') BEGIN EXEC [AddFiberServicePop] @Pop = 'BOH_1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BOH_2') BEGIN EXEC [AddFiberServicePop] @Pop = 'BOH_2' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BOH_3') BEGIN EXEC [AddFiberServicePop] @Pop = 'BOH_3' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BR_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'BR_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BS_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'BS_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BS_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'BS_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BSAVA') BEGIN EXEC [AddFiberServicePop] @Pop = 'BSAVA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BSHP1') BEGIN EXEC [AddFiberServicePop] @Pop = 'BSHP1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BT_03') BEGIN EXEC [AddFiberServicePop] @Pop = 'BT_03' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'BT_04') BEGIN EXEC [AddFiberServicePop] @Pop = 'BT_04' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CA_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'CA_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CA_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'CA_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CA_03') BEGIN EXEC [AddFiberServicePop] @Pop = 'CA_03' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CB_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'CB_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CBAGA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CBAGA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CBAMA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CBAMA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CEBZA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CEBZA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CEDQA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CEDQA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CH_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'CH_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CH_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'CH_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CH_03') BEGIN EXEC [AddFiberServicePop] @Pop = 'CH_03' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CHAAA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CHAAA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CHAEA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CHAEA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CHAQA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CHAQA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CHAQA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CHAQA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CHBUA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CHBUA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CHCIA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CHCIA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CHCJ1') BEGIN EXEC [AddFiberServicePop] @Pop = 'CHCJ1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CL_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'CL_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CL_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'CL_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CLACA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CLACA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CLAGA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CLAGA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CLAIA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CLAIA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CNADA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CNADA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CNAPA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CNAPA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'COABA') BEGIN EXEC [AddFiberServicePop] @Pop = 'COABA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'COAGA') BEGIN EXEC [AddFiberServicePop] @Pop = 'COAGA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'COAMA') BEGIN EXEC [AddFiberServicePop] @Pop = 'COAMA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'COBBA') BEGIN EXEC [AddFiberServicePop] @Pop = 'COBBA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'COBGA') BEGIN EXEC [AddFiberServicePop] @Pop = 'COBGA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'COCTA') BEGIN EXEC [AddFiberServicePop] @Pop = 'COCTA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'COFMA') BEGIN EXEC [AddFiberServicePop] @Pop = 'COFMA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CR_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'CR_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CRAJA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CRAJA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CREEA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CREEA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CREIA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CREIA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CS_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'CS_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CT_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'CT_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CT_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'CT_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CT_03') BEGIN EXEC [AddFiberServicePop] @Pop = 'CT_03' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CTBCA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CTBCA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CTBIA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CTBIA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CTBOA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CTBOA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CTBQA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CTBQA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CTCAA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CTCAA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CZ_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'CZ_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FC_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'FC_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FE_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'FE_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FEAFA') BEGIN EXEC [AddFiberServicePop] @Pop = 'FEAFA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FEANA') BEGIN EXEC [AddFiberServicePop] @Pop = 'FEANA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FEAPA') BEGIN EXEC [AddFiberServicePop] @Pop = 'FEAPA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FEATA') BEGIN EXEC [AddFiberServicePop] @Pop = 'FEATA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FEATA') BEGIN EXEC [AddFiberServicePop] @Pop = 'FEATA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FEAV1') BEGIN EXEC [AddFiberServicePop] @Pop = 'FEAV1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FG_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'FG_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FG_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'FG_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FI_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'FI_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FI_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'FI_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FI_03') BEGIN EXEC [AddFiberServicePop] @Pop = 'FI_03' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FI_04') BEGIN EXEC [AddFiberServicePop] @Pop = 'FI_04' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FI_05') BEGIN EXEC [AddFiberServicePop] @Pop = 'FI_05' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FI_07') BEGIN EXEC [AddFiberServicePop] @Pop = 'FI_07' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FIAGA') BEGIN EXEC [AddFiberServicePop] @Pop = 'FIAGA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FIAUA') BEGIN EXEC [AddFiberServicePop] @Pop = 'FIAUA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FRANA') BEGIN EXEC [AddFiberServicePop] @Pop = 'FRANA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FRBEA') BEGIN EXEC [AddFiberServicePop] @Pop = 'FRBEA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'GE_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'GE_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'GE_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'GE_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'GE_03') BEGIN EXEC [AddFiberServicePop] @Pop = 'GE_03' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'GE_04') BEGIN EXEC [AddFiberServicePop] @Pop = 'GE_04' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'GR_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'GR_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'GRABA') BEGIN EXEC [AddFiberServicePop] @Pop = 'GRABA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'GRADA') BEGIN EXEC [AddFiberServicePop] @Pop = 'GRADA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'GRAJA') BEGIN EXEC [AddFiberServicePop] @Pop = 'GRAJA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'GRAQA') BEGIN EXEC [AddFiberServicePop] @Pop = 'GRAQA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'LCAP1') BEGIN EXEC [AddFiberServicePop] @Pop = 'LCAP1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'LCAUA') BEGIN EXEC [AddFiberServicePop] @Pop = 'LCAUA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'LE_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'LE_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'LI_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'LI_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'LIADA') BEGIN EXEC [AddFiberServicePop] @Pop = 'LIADA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'LT_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'LT_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'LT_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'LT_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'LTAOA') BEGIN EXEC [AddFiberServicePop] @Pop = 'LTAOA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'LU_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'LU_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'LU_03') BEGIN EXEC [AddFiberServicePop] @Pop = 'LU_03' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MB_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'MB_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MBAAA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MBAAA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MBAUA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MBAUA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MBCAA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MBCAA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MC_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'MC_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'ME_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'ME_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'ME_03') BEGIN EXEC [AddFiberServicePop] @Pop = 'ME_03' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MEAGA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MEAGA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MEAJA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MEAJA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MEALA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MEALA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MEARA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MEARA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MEAWA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MEAWA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MEBFA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MEBFA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MEBKA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MEBKA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MEBWA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MEBWA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MEDLA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MEDLA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MEDO1') BEGIN EXEC [AddFiberServicePop] @Pop = 'MEDO1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MEDUA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MEDUA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MEDXA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MEDXA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MI_34') BEGIN EXEC [AddFiberServicePop] @Pop = 'MI_34' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MI/FCO/1') BEGIN EXEC [AddFiberServicePop] @Pop = 'MI/FCO/1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MI/FCO/10') BEGIN EXEC [AddFiberServicePop] @Pop = 'MI/FCO/10' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MI/FCO/2') BEGIN EXEC [AddFiberServicePop] @Pop = 'MI/FCO/2' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MI/FCO/3') BEGIN EXEC [AddFiberServicePop] @Pop = 'MI/FCO/3' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MI/FCO/4') BEGIN EXEC [AddFiberServicePop] @Pop = 'MI/FCO/4' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MI/FCO/5') BEGIN EXEC [AddFiberServicePop] @Pop = 'MI/FCO/5' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MI/FCO/6') BEGIN EXEC [AddFiberServicePop] @Pop = 'MI/FCO/6' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MI/FCO/7') BEGIN EXEC [AddFiberServicePop] @Pop = 'MI/FCO/7' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MI/FCO/8') BEGIN EXEC [AddFiberServicePop] @Pop = 'MI/FCO/8' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MI/FCO/9') BEGIN EXEC [AddFiberServicePop] @Pop = 'MI/FCO/9' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MIAEA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MIAEA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MICBA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MICBA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MICKA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MICKA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MIEB1') BEGIN EXEC [AddFiberServicePop] @Pop = 'MIEB1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MIEXA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MIEXA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MIH_1') BEGIN EXEC [AddFiberServicePop] @Pop = 'MIH_1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MIH_2') BEGIN EXEC [AddFiberServicePop] @Pop = 'MIH_2' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MIH_3') BEGIN EXEC [AddFiberServicePop] @Pop = 'MIH_3' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MIH_4') BEGIN EXEC [AddFiberServicePop] @Pop = 'MIH_4' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MIH_5') BEGIN EXEC [AddFiberServicePop] @Pop = 'MIH_5' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MNACA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MNACA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MO_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'MO_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MOAEA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MOAEA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MT_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'MT_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MTAAA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MTAAA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MTABA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MTABA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MTACA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MTACA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MTAOA') BEGIN EXEC [AddFiberServicePop] @Pop = 'MTAOA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'NA_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'NA_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'NA_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'NA_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'NA_03') BEGIN EXEC [AddFiberServicePop] @Pop = 'NA_03' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'NA_04') BEGIN EXEC [AddFiberServicePop] @Pop = 'NA_04' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'NA_05') BEGIN EXEC [AddFiberServicePop] @Pop = 'NA_05' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'NA_06') BEGIN EXEC [AddFiberServicePop] @Pop = 'NA_06' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'NA_08') BEGIN EXEC [AddFiberServicePop] @Pop = 'NA_08' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'NA_09') BEGIN EXEC [AddFiberServicePop] @Pop = 'NA_09' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'NA_10') BEGIN EXEC [AddFiberServicePop] @Pop = 'NA_10' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'NAAAA') BEGIN EXEC [AddFiberServicePop] @Pop = 'NAAAA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'NAAY1') BEGIN EXEC [AddFiberServicePop] @Pop = 'NAAY1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'NO_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'NO_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'NODCA') BEGIN EXEC [AddFiberServicePop] @Pop = 'NODCA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'OR_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'OR_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PA_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'PA_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PA_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'PA_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PA_03') BEGIN EXEC [AddFiberServicePop] @Pop = 'PA_03' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PA_04') BEGIN EXEC [AddFiberServicePop] @Pop = 'PA_04' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PAABA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PAABA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PACZA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PACZA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PADAA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PADAA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PC_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'PC_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PD_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'PD_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PD_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'PD_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PDANA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PDANA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PDCZ1') BEGIN EXEC [AddFiberServicePop] @Pop = 'PDCZ1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PDDQA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PDDQA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PDDZA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PDDZA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PE_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'PE_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PE_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'PE_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PEEBA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PEEBA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PEEKA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PEEKA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PG_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'PG_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PG_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'PG_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PG_04') BEGIN EXEC [AddFiberServicePop] @Pop = 'PG_04' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PGBLA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PGBLA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PI_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'PI_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PIARA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PIARA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PIAUA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PIAUA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PNACA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PNACA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PNAEA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PNAEA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PNASA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PNASA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PNAXA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PNAXA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PO_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'PO_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PO_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'PO_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'POAEA') BEGIN EXEC [AddFiberServicePop] @Pop = 'POAEA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PR_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'PR_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PV_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'PV_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PZ_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'PZ_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PZABA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PZABA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PZABA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PZABA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PZAGA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PZAGA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PZBQA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PZBQA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PZCT1') BEGIN EXEC [AddFiberServicePop] @Pop = 'PZCT1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PZDTA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PZDTA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RA_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'RA_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RC_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'RC_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RE_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'RE_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'REAMA') BEGIN EXEC [AddFiberServicePop] @Pop = 'REAMA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'REBPA') BEGIN EXEC [AddFiberServicePop] @Pop = 'REBPA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RG_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'RG_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RGACA') BEGIN EXEC [AddFiberServicePop] @Pop = 'RGACA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RI_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'RI_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RM_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'RM_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RM_09') BEGIN EXEC [AddFiberServicePop] @Pop = 'RM_09' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RM_16') BEGIN EXEC [AddFiberServicePop] @Pop = 'RM_16' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RM_18') BEGIN EXEC [AddFiberServicePop] @Pop = 'RM_18' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RM_19') BEGIN EXEC [AddFiberServicePop] @Pop = 'RM_19' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RM_33') BEGIN EXEC [AddFiberServicePop] @Pop = 'RM_33' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RM_34') BEGIN EXEC [AddFiberServicePop] @Pop = 'RM_34' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RMAPA') BEGIN EXEC [AddFiberServicePop] @Pop = 'RMAPA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RMARA') BEGIN EXEC [AddFiberServicePop] @Pop = 'RMARA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RMAUA') BEGIN EXEC [AddFiberServicePop] @Pop = 'RMAUA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RMBAA') BEGIN EXEC [AddFiberServicePop] @Pop = 'RMBAA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RMDZA') BEGIN EXEC [AddFiberServicePop] @Pop = 'RMDZA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'ROABA') BEGIN EXEC [AddFiberServicePop] @Pop = 'ROABA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'ROACA') BEGIN EXEC [AddFiberServicePop] @Pop = 'ROACA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'ROAVA') BEGIN EXEC [AddFiberServicePop] @Pop = 'ROAVA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'ROAVA') BEGIN EXEC [AddFiberServicePop] @Pop = 'ROAVA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'ROBKA') BEGIN EXEC [AddFiberServicePop] @Pop = 'ROBKA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'SA_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'SA_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'SAAFA') BEGIN EXEC [AddFiberServicePop] @Pop = 'SAAFA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'SABTA') BEGIN EXEC [AddFiberServicePop] @Pop = 'SABTA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'SADBA') BEGIN EXEC [AddFiberServicePop] @Pop = 'SADBA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'SAEPA') BEGIN EXEC [AddFiberServicePop] @Pop = 'SAEPA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'SAEQA') BEGIN EXEC [AddFiberServicePop] @Pop = 'SAEQA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'SAFVA') BEGIN EXEC [AddFiberServicePop] @Pop = 'SAFVA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'SIAEA') BEGIN EXEC [AddFiberServicePop] @Pop = 'SIAEA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'SIANA') BEGIN EXEC [AddFiberServicePop] @Pop = 'SIANA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'SIBBA') BEGIN EXEC [AddFiberServicePop] @Pop = 'SIBBA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'SIBI1') BEGIN EXEC [AddFiberServicePop] @Pop = 'SIBI1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'SO_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'SO_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'SP_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'SP_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'SR_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'SR_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'SS_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'SS_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'SS_03') BEGIN EXEC [AddFiberServicePop] @Pop = 'SS_03' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'SVBBA') BEGIN EXEC [AddFiberServicePop] @Pop = 'SVBBA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TA_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'TA_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TA_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'TA_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TE_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'TE_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TEAG1') BEGIN EXEC [AddFiberServicePop] @Pop = 'TEAG1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TNABA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TNABA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TNALA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TNALA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TNCLA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TNCLA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TNDPA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TNDPA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TNEHA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TNEHA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TNFPA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TNFPA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TNICA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TNICA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TO/FCO/1') BEGIN EXEC [AddFiberServicePop] @Pop = 'TO/FCO/1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TO/FCO/2') BEGIN EXEC [AddFiberServicePop] @Pop = 'TO/FCO/2' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TO/FCO/3') BEGIN EXEC [AddFiberServicePop] @Pop = 'TO/FCO/3' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TOH_1') BEGIN EXEC [AddFiberServicePop] @Pop = 'TOH_1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TOH_2') BEGIN EXEC [AddFiberServicePop] @Pop = 'TOH_2' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TOH_3') BEGIN EXEC [AddFiberServicePop] @Pop = 'TOH_3' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TPABA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TPABA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TPAGA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TPAGA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TPAMA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TPAMA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TR_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'TR_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TRACA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TRACA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TRAFA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TRAFA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TRANA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TRANA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TRAOA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TRAOA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TRAOA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TRAOA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TRAPA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TRAPA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TRBAA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TRBAA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TRBAA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TRBAA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TRBGA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TRBGA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TV_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'TV_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TVARA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TVARA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'UD_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'UD_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'UD_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'UD_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'UDACA') BEGIN EXEC [AddFiberServicePop] @Pop = 'UDACA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'UDAKA') BEGIN EXEC [AddFiberServicePop] @Pop = 'UDAKA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'UDCDA') BEGIN EXEC [AddFiberServicePop] @Pop = 'UDCDA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VA_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'VA_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VA_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'VA_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VAAFA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VAAFA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VADDA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VADDA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VBACA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VBACA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VBARA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VBARA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VBCKA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VBCKA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VC_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'VC_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VCBAA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VCBAA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VCBSA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VCBSA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VCBUA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VCBUA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VCCWA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VCCWA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VCDGA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VCDGA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VE_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'VE_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VE_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'VE_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VE_03') BEGIN EXEC [AddFiberServicePop] @Pop = 'VE_03' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VEAUA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VEAUA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VIAIA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VIAIA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VIAIA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VIAIA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VIAKA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VIAKA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VIBJA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VIBJA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VIDWA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VIDWA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VIENA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VIENA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VR_01') BEGIN EXEC [AddFiberServicePop] @Pop = 'VR_01' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VR_02') BEGIN EXEC [AddFiberServicePop] @Pop = 'VR_02' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VRBJA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VRBJA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VRBTA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VRBTA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VTARA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VTARA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VTAWA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VTAWA' END