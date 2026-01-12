USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AG_01' AND Kit = 'ARU_BG_002' AND Svlan = 1873) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AG_01', @Kit = 'ARU_BG_002', @Svlan = 1873, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AGAD1' AND Kit = 'ARU_BG_002' AND Svlan = 1565) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AGAD1', @Kit = 'ARU_BG_002', @Svlan = 1565, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AGAJA' AND Kit = 'ARU_BG_002' AND Svlan = 1566) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AGAJA', @Kit = 'ARU_BG_002', @Svlan = 1566, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AGAZA' AND Kit = 'ARU_BG_002' AND Svlan = 1567) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AGAZA', @Kit = 'ARU_BG_002', @Svlan = 1567, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AL_01' AND Kit = 'ARU_BG_002' AND Svlan = 1807) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AL_01', @Kit = 'ARU_BG_002', @Svlan = 1807, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ALAEA' AND Kit = 'ARU_BG_002' AND Svlan = 1595) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ALAEA', @Kit = 'ARU_BG_002', @Svlan = 1595, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AN_02' AND Kit = 'ARU_BG_002' AND Svlan = 1891) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AN_02', @Kit = 'ARU_BG_002', @Svlan = 1891, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AN_03' AND Kit = 'ARU_BG_002' AND Svlan = 1892) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AN_03', @Kit = 'ARU_BG_002', @Svlan = 1892, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AO_01' AND Kit = 'ARU_BG_002' AND Svlan = 1846) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AO_01', @Kit = 'ARU_BG_002', @Svlan = 1846, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AOAGA' AND Kit = 'ARU_BG_002' AND Svlan = 1607) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AOAGA', @Kit = 'ARU_BG_002', @Svlan = 1607, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AOALA' AND Kit = 'ARU_BG_002' AND Svlan = 1608) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AOALA', @Kit = 'ARU_BG_002', @Svlan = 1608, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AOCCA' AND Kit = 'ARU_BG_002' AND Svlan = 1609) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AOCCA', @Kit = 'ARU_BG_002', @Svlan = 1609, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AOCUA' AND Kit = 'ARU_BG_002' AND Svlan = 1610) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AOCUA', @Kit = 'ARU_BG_002', @Svlan = 1610, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AP_01' AND Kit = 'ARU_BG_002' AND Svlan = 1894) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AP_01', @Kit = 'ARU_BG_002', @Svlan = 1894, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'APAKA' AND Kit = 'ARU_BG_002' AND Svlan = 1531) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'APAKA', @Kit = 'ARU_BG_002', @Svlan = 1531, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'APBCA' AND Kit = 'ARU_BG_002' AND Svlan = 1531) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'APBCA', @Kit = 'ARU_BG_002', @Svlan = 1531, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AQ_01' AND Kit = 'ARU_BG_002' AND Svlan = 1925) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AQ_01', @Kit = 'ARU_BG_002', @Svlan = 1925, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AQABA' AND Kit = 'ARU_BG_002' AND Svlan = 1505) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AQABA', @Kit = 'ARU_BG_002', @Svlan = 1505, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AQAIA' AND Kit = 'ARU_BG_002' AND Svlan = 1506) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AQAIA', @Kit = 'ARU_BG_002', @Svlan = 1506, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AQAZA' AND Kit = 'ARU_BG_002' AND Svlan = 1508) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AQAZA', @Kit = 'ARU_BG_002', @Svlan = 1508, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AQBVA' AND Kit = 'ARU_BG_002' AND Svlan = 1509) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AQBVA', @Kit = 'ARU_BG_002', @Svlan = 1509, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AR_01' AND Kit = 'ARU_AR_001' AND Svlan = 1200) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AR_01', @Kit = 'ARU_AR_001', @Svlan = 1200, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ARABA' AND Kit = 'ARU_AR_001' AND Svlan = 1532) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ARABA', @Kit = 'ARU_AR_001', @Svlan = 1532, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ARADA' AND Kit = 'ARU_AR_001' AND Svlan = 1871) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ARADA', @Kit = 'ARU_AR_001', @Svlan = 1871, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ARAMA' AND Kit = 'ARU_AR_001' AND Svlan = 1500) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ARAMA', @Kit = 'ARU_AR_001', @Svlan = 1500, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AT_01' AND Kit = 'ARU_BG_002' AND Svlan = 1834) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AT_01', @Kit = 'ARU_BG_002', @Svlan = 1834, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AVAEA' AND Kit = 'ARU_BG_002' AND Svlan = 1527) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AVAEA', @Kit = 'ARU_BG_002', @Svlan = 1527, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AVDAA' AND Kit = 'ARU_BG_002' AND Svlan = 1536) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AVDAA', @Kit = 'ARU_BG_002', @Svlan = 1536, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'AVDHA' AND Kit = 'ARU_BG_002' AND Svlan = 1537) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'AVDHA', @Kit = 'ARU_BG_002', @Svlan = 1537, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BA_01' AND Kit = 'ARU_BG_002' AND Svlan = 1822) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BA_01', @Kit = 'ARU_BG_002', @Svlan = 1822, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BA_02' AND Kit = 'ARU_BG_002' AND Svlan = 1823) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BA_02', @Kit = 'ARU_BG_002', @Svlan = 1823, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BA_03' AND Kit = 'ARU_BG_002' AND Svlan = 1824) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BA_03', @Kit = 'ARU_BG_002', @Svlan = 1824, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BA_04' AND Kit = 'ARU_BG_002' AND Svlan = 1825) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BA_04', @Kit = 'ARU_BG_002', @Svlan = 1825, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BA_05' AND Kit = 'ARU_BG_002' AND Svlan = 1850) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BA_05', @Kit = 'ARU_BG_002', @Svlan = 1850, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BA_06' AND Kit = 'ARU_BG_002' AND Svlan = 1851) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BA_06', @Kit = 'ARU_BG_002', @Svlan = 1851, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BGAGA' AND Kit = 'ARU_BG_002' AND Svlan = 1611) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BGAGA', @Kit = 'ARU_BG_002', @Svlan = 1611, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BGDH1' AND Kit = 'ARU_BG_002' AND Svlan = 1612) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BGDH1', @Kit = 'ARU_BG_002', @Svlan = 1612, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BGGKA' AND Kit = 'ARU_BG_002' AND Svlan = 1613) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BGGKA', @Kit = 'ARU_BG_002', @Svlan = 1613, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BGIHA' AND Kit = 'ARU_BG_002' AND Svlan = 1614) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BGIHA', @Kit = 'ARU_BG_002', @Svlan = 1614, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BLAJA' AND Kit = 'ARU_BG_002' AND Svlan = 1648) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BLAJA', @Kit = 'ARU_BG_002', @Svlan = 1648, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BN_01' AND Kit = 'ARU_BG_002' AND Svlan = 1826) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BN_01', @Kit = 'ARU_BG_002', @Svlan = 1826, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BNADA' AND Kit = 'ARU_BG_002' AND Svlan = 1538) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BNADA', @Kit = 'ARU_BG_002', @Svlan = 1538, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BNBY1' AND Kit = 'ARU_BG_002' AND Svlan = 1539) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BNBY1', @Kit = 'ARU_BG_002', @Svlan = 1539, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BNCCA' AND Kit = 'ARU_BG_002' AND Svlan = 1549) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BNCCA', @Kit = 'ARU_BG_002', @Svlan = 1549, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BO/FCO/1' AND Kit = 'ARU_BG_002' AND Svlan = 1343) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BO/FCO/1', @Kit = 'ARU_BG_002', @Svlan = 1343, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BO/FCO/2' AND Kit = 'ARU_BG_002' AND Svlan = 1342) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BO/FCO/2', @Kit = 'ARU_BG_002', @Svlan = 1342, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BOACA' AND Kit = 'ARU_BG_002' AND Svlan = 1674) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BOACA', @Kit = 'ARU_BG_002', @Svlan = 1674, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BOBDA' AND Kit = 'ARU_BG_002' AND Svlan = 1675) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BOBDA', @Kit = 'ARU_BG_002', @Svlan = 1675, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BOH_1' AND Kit = 'ARU_BG_002' AND Svlan = 1874) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BOH_1', @Kit = 'ARU_BG_002', @Svlan = 1874, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BOH_2' AND Kit = 'ARU_BG_002' AND Svlan = 1876) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BOH_2', @Kit = 'ARU_BG_002', @Svlan = 1876, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BOH_3' AND Kit = 'ARU_BG_002' AND Svlan = 1878) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BOH_3', @Kit = 'ARU_BG_002', @Svlan = 1878, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BR_01' AND Kit = 'ARU_BG_002' AND Svlan = 1853) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BR_01', @Kit = 'ARU_BG_002', @Svlan = 1853, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BS_01' AND Kit = 'ARU_BG_002' AND Svlan = 1901) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BS_01', @Kit = 'ARU_BG_002', @Svlan = 1901, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BS_02' AND Kit = 'ARU_BG_002' AND Svlan = 1902) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BS_02', @Kit = 'ARU_BG_002', @Svlan = 1902, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BSAVA' AND Kit = 'ARU_BG_002' AND Svlan = 1615) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BSAVA', @Kit = 'ARU_BG_002', @Svlan = 1615, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BSHP1' AND Kit = 'ARU_BG_002' AND Svlan = 1616) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BSHP1', @Kit = 'ARU_BG_002', @Svlan = 1616, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BT_03' AND Kit = 'ARU_BG_002' AND Svlan = 1855) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BT_03', @Kit = 'ARU_BG_002', @Svlan = 1855, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'BT_04' AND Kit = 'ARU_BG_002' AND Svlan = 1856) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'BT_04', @Kit = 'ARU_BG_002', @Svlan = 1856, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CA_01' AND Kit = 'ARU_BG_002' AND Svlan = 1815) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CA_01', @Kit = 'ARU_BG_002', @Svlan = 1815, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CA_02' AND Kit = 'ARU_BG_002' AND Svlan = 1816) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CA_02', @Kit = 'ARU_BG_002', @Svlan = 1816, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CA_03' AND Kit = 'ARU_BG_002' AND Svlan = 1817) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CA_03', @Kit = 'ARU_BG_002', @Svlan = 1817, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CB_01' AND Kit = 'ARU_BG_002' AND Svlan = 1827) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CB_01', @Kit = 'ARU_BG_002', @Svlan = 1827, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CBAGA' AND Kit = 'ARU_BG_002' AND Svlan = 1524) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CBAGA', @Kit = 'ARU_BG_002', @Svlan = 1524, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CBAMA' AND Kit = 'ARU_BG_002' AND Svlan = 1525) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CBAMA', @Kit = 'ARU_BG_002', @Svlan = 1525, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CEBZA' AND Kit = 'ARU_BG_002' AND Svlan = 1550) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CEBZA', @Kit = 'ARU_BG_002', @Svlan = 1550, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CEDQA' AND Kit = 'ARU_BG_002' AND Svlan = 1551) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CEDQA', @Kit = 'ARU_BG_002', @Svlan = 1551, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CH_01' AND Kit = 'ARU_BG_002' AND Svlan = 1210) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CH_01', @Kit = 'ARU_BG_002', @Svlan = 1210, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CH_02' AND Kit = 'ARU_BG_002' AND Svlan = 1926) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CH_02', @Kit = 'ARU_BG_002', @Svlan = 1926, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CH_03' AND Kit = 'ARU_BG_002' AND Svlan = 1927) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CH_03', @Kit = 'ARU_BG_002', @Svlan = 1927, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CHAAA' AND Kit = 'ARU_BG_002' AND Svlan = 1511) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CHAAA', @Kit = 'ARU_BG_002', @Svlan = 1511, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CHAEA' AND Kit = 'ARU_BG_002' AND Svlan = 1515) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CHAEA', @Kit = 'ARU_BG_002', @Svlan = 1515, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CHAQA' AND Kit = 'ARU_BG_002' AND Svlan = 1526) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CHAQA', @Kit = 'ARU_BG_002', @Svlan = 1526, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CHAQA' AND Kit = 'ARU_BG_002' AND Svlan = 1512) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CHAQA', @Kit = 'ARU_BG_002', @Svlan = 1512, @Priority = 20 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CHBUA' AND Kit = 'ARU_BG_002' AND Svlan = 1516) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CHBUA', @Kit = 'ARU_BG_002', @Svlan = 1516, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CHCIA' AND Kit = 'ARU_BG_002' AND Svlan = 1517) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CHCIA', @Kit = 'ARU_BG_002', @Svlan = 1517, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CHCJ1' AND Kit = 'ARU_BG_002' AND Svlan = 1518) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CHCJ1', @Kit = 'ARU_BG_002', @Svlan = 1518, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CL_01' AND Kit = 'ARU_BG_002' AND Svlan = 1875) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CL_01', @Kit = 'ARU_BG_002', @Svlan = 1875, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CL_02' AND Kit = 'ARU_BG_002' AND Svlan = 1877) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CL_02', @Kit = 'ARU_BG_002', @Svlan = 1877, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CLACA' AND Kit = 'ARU_BG_002' AND Svlan = 1568) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CLACA', @Kit = 'ARU_BG_002', @Svlan = 1568, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CLAGA' AND Kit = 'ARU_BG_002' AND Svlan = 1569) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CLAGA', @Kit = 'ARU_BG_002', @Svlan = 1569, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CLAIA' AND Kit = 'ARU_BG_002' AND Svlan = 1570) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CLAIA', @Kit = 'ARU_BG_002', @Svlan = 1570, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CNADA' AND Kit = 'ARU_BG_002' AND Svlan = 1596) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CNADA', @Kit = 'ARU_BG_002', @Svlan = 1596, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CNAPA' AND Kit = 'ARU_BG_002' AND Svlan = 1597) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CNAPA', @Kit = 'ARU_BG_002', @Svlan = 1597, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'COABA' AND Kit = 'ARU_BG_002' AND Svlan = 1617) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'COABA', @Kit = 'ARU_BG_002', @Svlan = 1617, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'COAGA' AND Kit = 'ARU_BG_002' AND Svlan = 1618) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'COAGA', @Kit = 'ARU_BG_002', @Svlan = 1618, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'COAMA' AND Kit = 'ARU_BG_002' AND Svlan = 1619) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'COAMA', @Kit = 'ARU_BG_002', @Svlan = 1619, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'COBBA' AND Kit = 'ARU_BG_002' AND Svlan = 1620) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'COBBA', @Kit = 'ARU_BG_002', @Svlan = 1620, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'COBGA' AND Kit = 'ARU_BG_002' AND Svlan = 1621) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'COBGA', @Kit = 'ARU_BG_002', @Svlan = 1621, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'COCTA' AND Kit = 'ARU_BG_002' AND Svlan = 1622) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'COCTA', @Kit = 'ARU_BG_002', @Svlan = 1622, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'COFMA' AND Kit = 'ARU_BG_002' AND Svlan = 1623) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'COFMA', @Kit = 'ARU_BG_002', @Svlan = 1623, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CR_01' AND Kit = 'ARU_BG_002' AND Svlan = 1903) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CR_01', @Kit = 'ARU_BG_002', @Svlan = 1903, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CRAJA' AND Kit = 'ARU_BG_002' AND Svlan = 1624) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CRAJA', @Kit = 'ARU_BG_002', @Svlan = 1624, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CREEA' AND Kit = 'ARU_BG_002' AND Svlan = 1507) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CREEA', @Kit = 'ARU_BG_002', @Svlan = 1507, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CREIA' AND Kit = 'ARU_BG_002' AND Svlan = 1625) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CREIA', @Kit = 'ARU_BG_002', @Svlan = 1625, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CS_01' AND Kit = 'ARU_BG_002' AND Svlan = 1870) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CS_01', @Kit = 'ARU_BG_002', @Svlan = 1870, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CT_01' AND Kit = 'ARU_BG_002' AND Svlan = 1880) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CT_01', @Kit = 'ARU_BG_002', @Svlan = 1880, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CT_02' AND Kit = 'ARU_BG_002' AND Svlan = 1882) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CT_02', @Kit = 'ARU_BG_002', @Svlan = 1882, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CT_03' AND Kit = 'ARU_BG_002' AND Svlan = 1883) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CT_03', @Kit = 'ARU_BG_002', @Svlan = 1883, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CTBCA' AND Kit = 'ARU_BG_002' AND Svlan = 1571) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CTBCA', @Kit = 'ARU_BG_002', @Svlan = 1571, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CTBIA' AND Kit = 'ARU_BG_002' AND Svlan = 1572) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CTBIA', @Kit = 'ARU_BG_002', @Svlan = 1572, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CTBOA' AND Kit = 'ARU_BG_002' AND Svlan = 1573) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CTBOA', @Kit = 'ARU_BG_002', @Svlan = 1573, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CTBQA' AND Kit = 'ARU_BG_002' AND Svlan = 1574) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CTBQA', @Kit = 'ARU_BG_002', @Svlan = 1574, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CTCAA' AND Kit = 'ARU_BG_002' AND Svlan = 1575) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CTCAA', @Kit = 'ARU_BG_002', @Svlan = 1575, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'CZ_01' AND Kit = 'ARU_BG_002' AND Svlan = 1871) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'CZ_01', @Kit = 'ARU_BG_002', @Svlan = 1871, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FC_01' AND Kit = 'ARU_BG_002' AND Svlan = 1879) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FC_01', @Kit = 'ARU_BG_002', @Svlan = 1879, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FE_01' AND Kit = 'ARU_BG_002' AND Svlan = 1363) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FE_01', @Kit = 'ARU_BG_002', @Svlan = 1363, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FEAFA' AND Kit = 'ARU_BG_002' AND Svlan = 1676) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FEAFA', @Kit = 'ARU_BG_002', @Svlan = 1676, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FEANA' AND Kit = 'ARU_BG_002' AND Svlan = 1677) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FEANA', @Kit = 'ARU_BG_002', @Svlan = 1677, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FEAPA' AND Kit = 'ARU_BG_002' AND Svlan = 1678) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FEAPA', @Kit = 'ARU_BG_002', @Svlan = 1678, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FEATA' AND Kit = 'ARU_BG_002' AND Svlan = 1679) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FEATA', @Kit = 'ARU_BG_002', @Svlan = 1679, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FEATA' AND Kit = 'ARU_BG_002' AND Svlan = 1646) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FEATA', @Kit = 'ARU_BG_002', @Svlan = 1646, @Priority = 20 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FEAV1' AND Kit = 'ARU_BG_002' AND Svlan = 1680) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FEAV1', @Kit = 'ARU_BG_002', @Svlan = 1680, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FG_01' AND Kit = 'ARU_BG_002' AND Svlan = 1858) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FG_01', @Kit = 'ARU_BG_002', @Svlan = 1858, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FG_02' AND Kit = 'ARU_BG_002' AND Svlan = 1861) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FG_02', @Kit = 'ARU_BG_002', @Svlan = 1861, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FI_01' AND Kit = 'ARU_AR_001' AND Svlan = 1840) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FI_01', @Kit = 'ARU_AR_001', @Svlan = 1840, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FI_02' AND Kit = 'ARU_AR_001' AND Svlan = 1214) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FI_02', @Kit = 'ARU_AR_001', @Svlan = 1214, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FI_03' AND Kit = 'ARU_AR_001' AND Svlan = 1215) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FI_03', @Kit = 'ARU_AR_001', @Svlan = 1215, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FI_04' AND Kit = 'ARU_AR_001' AND Svlan = 1841) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FI_04', @Kit = 'ARU_AR_001', @Svlan = 1841, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FI_05' AND Kit = 'ARU_AR_001' AND Svlan = 1212) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FI_05', @Kit = 'ARU_AR_001', @Svlan = 1212, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FI_07' AND Kit = 'ARU_AR_001' AND Svlan = 1842) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FI_07', @Kit = 'ARU_AR_001', @Svlan = 1842, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FIAGA' AND Kit = 'ARU_AR_001' AND Svlan = 1510) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FIAGA', @Kit = 'ARU_AR_001', @Svlan = 1510, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FIAUA' AND Kit = 'ARU_AR_001' AND Svlan = 1512) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FIAUA', @Kit = 'ARU_AR_001', @Svlan = 1512, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FRANA' AND Kit = 'ARU_BG_002' AND Svlan = 1501) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FRANA', @Kit = 'ARU_BG_002', @Svlan = 1501, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'FRBEA' AND Kit = 'ARU_BG_002' AND Svlan = 1540) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'FRBEA', @Kit = 'ARU_BG_002', @Svlan = 1540, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'GE_01' AND Kit = 'ARU_BG_002' AND Svlan = 1808) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'GE_01', @Kit = 'ARU_BG_002', @Svlan = 1808, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'GE_02' AND Kit = 'ARU_BG_002' AND Svlan = 1810) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'GE_02', @Kit = 'ARU_BG_002', @Svlan = 1810, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'GE_03' AND Kit = 'ARU_BG_002' AND Svlan = 1811) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'GE_03', @Kit = 'ARU_BG_002', @Svlan = 1811, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'GE_04' AND Kit = 'ARU_BG_002' AND Svlan = 1812) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'GE_04', @Kit = 'ARU_BG_002', @Svlan = 1812, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'GR_01' AND Kit = 'ARU_AR_001' AND Svlan = 1843) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'GR_01', @Kit = 'ARU_AR_001', @Svlan = 1843, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'GRABA' AND Kit = 'ARU_AR_001' AND Svlan = 1513) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'GRABA', @Kit = 'ARU_AR_001', @Svlan = 1513, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'GRADA' AND Kit = 'ARU_AR_001' AND Svlan = 1514) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'GRADA', @Kit = 'ARU_AR_001', @Svlan = 1514, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'GRAJA' AND Kit = 'ARU_AR_001' AND Svlan = 1516) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'GRAJA', @Kit = 'ARU_AR_001', @Svlan = 1516, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'GRAQA' AND Kit = 'ARU_AR_001' AND Svlan = 1517) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'GRAQA', @Kit = 'ARU_AR_001', @Svlan = 1517, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LCAP1' AND Kit = 'ARU_BG_002' AND Svlan = 1626) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LCAP1', @Kit = 'ARU_BG_002', @Svlan = 1626, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LCAUA' AND Kit = 'ARU_BG_002' AND Svlan = 1628) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LCAUA', @Kit = 'ARU_BG_002', @Svlan = 1628, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LE_01' AND Kit = 'ARU_BG_002' AND Svlan = 1863) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LE_01', @Kit = 'ARU_BG_002', @Svlan = 1863, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LI_01' AND Kit = 'ARU_AR_001' AND Svlan = 1844) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LI_01', @Kit = 'ARU_AR_001', @Svlan = 1844, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LIADA' AND Kit = 'ARU_AR_001' AND Svlan = 1518) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LIADA', @Kit = 'ARU_AR_001', @Svlan = 1518, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LT_01' AND Kit = 'ARU_BG_002' AND Svlan = 1897) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LT_01', @Kit = 'ARU_BG_002', @Svlan = 1897, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LT_02' AND Kit = 'ARU_BG_002' AND Svlan = 1898) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LT_02', @Kit = 'ARU_BG_002', @Svlan = 1898, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LTAOA' AND Kit = 'ARU_BG_002' AND Svlan = 1541) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LTAOA', @Kit = 'ARU_BG_002', @Svlan = 1541, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LU_02' AND Kit = 'ARU_AR_001' AND Svlan = 1845) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LU_02', @Kit = 'ARU_AR_001', @Svlan = 1845, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'LU_03' AND Kit = 'ARU_AR_001' AND Svlan = 1846) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'LU_03', @Kit = 'ARU_AR_001', @Svlan = 1846, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MB_01' AND Kit = 'ARU_BG_002' AND Svlan = 1904) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MB_01', @Kit = 'ARU_BG_002', @Svlan = 1904, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MBAAA' AND Kit = 'ARU_BG_002' AND Svlan = 1627) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MBAAA', @Kit = 'ARU_BG_002', @Svlan = 1627, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MBAUA' AND Kit = 'ARU_BG_002' AND Svlan = 1629) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MBAUA', @Kit = 'ARU_BG_002', @Svlan = 1629, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MBCAA' AND Kit = 'ARU_BG_002' AND Svlan = 1631) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MBCAA', @Kit = 'ARU_BG_002', @Svlan = 1631, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MC_01' AND Kit = 'ARU_BG_002' AND Svlan = 1896) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MC_01', @Kit = 'ARU_BG_002', @Svlan = 1896, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ME_02' AND Kit = 'ARU_BG_002' AND Svlan = 1885) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ME_02', @Kit = 'ARU_BG_002', @Svlan = 1885, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ME_03' AND Kit = 'ARU_BG_002' AND Svlan = 1887) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ME_03', @Kit = 'ARU_BG_002', @Svlan = 1887, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MEAGA' AND Kit = 'ARU_BG_002' AND Svlan = 1576) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MEAGA', @Kit = 'ARU_BG_002', @Svlan = 1576, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MEAJA' AND Kit = 'ARU_BG_002' AND Svlan = 1577) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MEAJA', @Kit = 'ARU_BG_002', @Svlan = 1577, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MEALA' AND Kit = 'ARU_BG_002' AND Svlan = 1578) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MEALA', @Kit = 'ARU_BG_002', @Svlan = 1578, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MEARA' AND Kit = 'ARU_BG_002' AND Svlan = 1579) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MEARA', @Kit = 'ARU_BG_002', @Svlan = 1579, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MEAWA' AND Kit = 'ARU_BG_002' AND Svlan = 1580) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MEAWA', @Kit = 'ARU_BG_002', @Svlan = 1580, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MEBFA' AND Kit = 'ARU_BG_002' AND Svlan = 1581) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MEBFA', @Kit = 'ARU_BG_002', @Svlan = 1581, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MEBKA' AND Kit = 'ARU_BG_002' AND Svlan = 1582) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MEBKA', @Kit = 'ARU_BG_002', @Svlan = 1582, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MEBWA' AND Kit = 'ARU_BG_002' AND Svlan = 1583) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MEBWA', @Kit = 'ARU_BG_002', @Svlan = 1583, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MEDLA' AND Kit = 'ARU_BG_002' AND Svlan = 1584) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MEDLA', @Kit = 'ARU_BG_002', @Svlan = 1584, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MEDO1' AND Kit = 'ARU_BG_002' AND Svlan = 1585) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MEDO1', @Kit = 'ARU_BG_002', @Svlan = 1585, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MEDUA' AND Kit = 'ARU_BG_002' AND Svlan = 1586) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MEDUA', @Kit = 'ARU_BG_002', @Svlan = 1586, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MEDXA' AND Kit = 'ARU_BG_002' AND Svlan = 1587) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MEDXA', @Kit = 'ARU_BG_002', @Svlan = 1587, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MI_34' AND Kit = 'ARU_BG_002' AND Svlan = 1913) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MI_34', @Kit = 'ARU_BG_002', @Svlan = 1913, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MI/FCO/1' AND Kit = 'ARU_BG_002' AND Svlan = 1905) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MI/FCO/1', @Kit = 'ARU_BG_002', @Svlan = 1905, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MI/FCO/10' AND Kit = 'ARU_BG_002' AND Svlan = 1906) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MI/FCO/10', @Kit = 'ARU_BG_002', @Svlan = 1906, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MI/FCO/2' AND Kit = 'ARU_BG_002' AND Svlan = 1203) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MI/FCO/2', @Kit = 'ARU_BG_002', @Svlan = 1203, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MI/FCO/3' AND Kit = 'ARU_BG_002' AND Svlan = 1907) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MI/FCO/3', @Kit = 'ARU_BG_002', @Svlan = 1907, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MI/FCO/4' AND Kit = 'ARU_BG_002' AND Svlan = 1908) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MI/FCO/4', @Kit = 'ARU_BG_002', @Svlan = 1908, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MI/FCO/5' AND Kit = 'ARU_BG_002' AND Svlan = 1909) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MI/FCO/5', @Kit = 'ARU_BG_002', @Svlan = 1909, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MI/FCO/6' AND Kit = 'ARU_BG_002' AND Svlan = 1202) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MI/FCO/6', @Kit = 'ARU_BG_002', @Svlan = 1202, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MI/FCO/7' AND Kit = 'ARU_BG_002' AND Svlan = 1839) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MI/FCO/7', @Kit = 'ARU_BG_002', @Svlan = 1839, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MI/FCO/8' AND Kit = 'ARU_BG_002' AND Svlan = 1910) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MI/FCO/8', @Kit = 'ARU_BG_002', @Svlan = 1910, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MI/FCO/9' AND Kit = 'ARU_BG_002' AND Svlan = 1336) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MI/FCO/9', @Kit = 'ARU_BG_002', @Svlan = 1336, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MIAEA' AND Kit = 'ARU_BG_002' AND Svlan = 1630) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MIAEA', @Kit = 'ARU_BG_002', @Svlan = 1630, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MICBA' AND Kit = 'ARU_BG_002' AND Svlan = 1633) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MICBA', @Kit = 'ARU_BG_002', @Svlan = 1633, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MICKA' AND Kit = 'ARU_BG_002' AND Svlan = 1632) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MICKA', @Kit = 'ARU_BG_002', @Svlan = 1632, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MIEB1' AND Kit = 'ARU_BG_002' AND Svlan = 1634) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MIEB1', @Kit = 'ARU_BG_002', @Svlan = 1634, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MIEXA' AND Kit = 'ARU_BG_002' AND Svlan = 1635) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MIEXA', @Kit = 'ARU_BG_002', @Svlan = 1635, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MIH_1' AND Kit = 'ARU_BG_002' AND Svlan = 1201) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MIH_1', @Kit = 'ARU_BG_002', @Svlan = 1201, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MIH_2' AND Kit = 'ARU_BG_002' AND Svlan = 1843) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MIH_2', @Kit = 'ARU_BG_002', @Svlan = 1843, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MIH_3' AND Kit = 'ARU_BG_002' AND Svlan = 1356) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MIH_3', @Kit = 'ARU_BG_002', @Svlan = 1356, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MIH_4' AND Kit = 'ARU_BG_002' AND Svlan = 1911) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MIH_4', @Kit = 'ARU_BG_002', @Svlan = 1911, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MIH_5' AND Kit = 'ARU_BG_002' AND Svlan = 1912) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MIH_5', @Kit = 'ARU_BG_002', @Svlan = 1912, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MNACA' AND Kit = 'ARU_BG_002' AND Svlan = 1636) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MNACA', @Kit = 'ARU_BG_002', @Svlan = 1636, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MO_01' AND Kit = 'ARU_BG_002' AND Svlan = 1881) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MO_01', @Kit = 'ARU_BG_002', @Svlan = 1881, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MOAEA' AND Kit = 'ARU_BG_002' AND Svlan = 1681) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MOAEA', @Kit = 'ARU_BG_002', @Svlan = 1681, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MT_01' AND Kit = 'ARU_BG_002' AND Svlan = 1867) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MT_01', @Kit = 'ARU_BG_002', @Svlan = 1867, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MTAAA' AND Kit = 'ARU_BG_002' AND Svlan = 1503) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MTAAA', @Kit = 'ARU_BG_002', @Svlan = 1503, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MTABA' AND Kit = 'ARU_BG_002' AND Svlan = 1504) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MTABA', @Kit = 'ARU_BG_002', @Svlan = 1504, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MTACA' AND Kit = 'ARU_BG_002' AND Svlan = 1510) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MTACA', @Kit = 'ARU_BG_002', @Svlan = 1510, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'MTAOA' AND Kit = 'ARU_BG_002' AND Svlan = 1559) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'MTAOA', @Kit = 'ARU_BG_002', @Svlan = 1559, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'NA_01' AND Kit = 'ARU_BG_002' AND Svlan = 1828) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'NA_01', @Kit = 'ARU_BG_002', @Svlan = 1828, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'NA_02' AND Kit = 'ARU_BG_002' AND Svlan = 1829) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'NA_02', @Kit = 'ARU_BG_002', @Svlan = 1829, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'NA_03' AND Kit = 'ARU_BG_002' AND Svlan = 1830) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'NA_03', @Kit = 'ARU_BG_002', @Svlan = 1830, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'NA_04' AND Kit = 'ARU_BG_002' AND Svlan = 1831) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'NA_04', @Kit = 'ARU_BG_002', @Svlan = 1831, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'NA_05' AND Kit = 'ARU_BG_002' AND Svlan = 1832) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'NA_05', @Kit = 'ARU_BG_002', @Svlan = 1832, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'NA_06' AND Kit = 'ARU_BG_002' AND Svlan = 1833) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'NA_06', @Kit = 'ARU_BG_002', @Svlan = 1833, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'NA_08' AND Kit = 'ARU_BG_002' AND Svlan = 1835) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'NA_08', @Kit = 'ARU_BG_002', @Svlan = 1835, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'NA_09' AND Kit = 'ARU_BG_002' AND Svlan = 1847) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'NA_09', @Kit = 'ARU_BG_002', @Svlan = 1847, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'NA_10' AND Kit = 'ARU_BG_002' AND Svlan = 1848) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'NA_10', @Kit = 'ARU_BG_002', @Svlan = 1848, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'NAAAA' AND Kit = 'ARU_BG_002' AND Svlan = 1552) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'NAAAA', @Kit = 'ARU_BG_002', @Svlan = 1552, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'NAAY1' AND Kit = 'ARU_BG_002' AND Svlan = 1553) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'NAAY1', @Kit = 'ARU_BG_002', @Svlan = 1553, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'NO_01' AND Kit = 'ARU_BG_002' AND Svlan = 1836) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'NO_01', @Kit = 'ARU_BG_002', @Svlan = 1836, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'NODCA' AND Kit = 'ARU_BG_002' AND Svlan = 1598) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'NODCA', @Kit = 'ARU_BG_002', @Svlan = 1598, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'OR_01' AND Kit = 'ARU_BG_002' AND Svlan = 1818) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'OR_01', @Kit = 'ARU_BG_002', @Svlan = 1818, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PA_01' AND Kit = 'ARU_BG_002' AND Svlan = 1805) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PA_01', @Kit = 'ARU_BG_002', @Svlan = 1805, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PA_02' AND Kit = 'ARU_BG_002' AND Svlan = 1806) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PA_02', @Kit = 'ARU_BG_002', @Svlan = 1806, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PA_03' AND Kit = 'ARU_BG_002' AND Svlan = 1813) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PA_03', @Kit = 'ARU_BG_002', @Svlan = 1813, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PA_04' AND Kit = 'ARU_BG_002' AND Svlan = 1814) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PA_04', @Kit = 'ARU_BG_002', @Svlan = 1814, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PAABA' AND Kit = 'ARU_BG_002' AND Svlan = 1588) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PAABA', @Kit = 'ARU_BG_002', @Svlan = 1588, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PACZA' AND Kit = 'ARU_BG_002' AND Svlan = 1589) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PACZA', @Kit = 'ARU_BG_002', @Svlan = 1589, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PADAA' AND Kit = 'ARU_BG_002' AND Svlan = 1590) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PADAA', @Kit = 'ARU_BG_002', @Svlan = 1590, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PC_01' AND Kit = 'ARU_BG_002' AND Svlan = 1919) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PC_01', @Kit = 'ARU_BG_002', @Svlan = 1919, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PD_01' AND Kit = 'ARU_BG_002' AND Svlan = 1852) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PD_01', @Kit = 'ARU_BG_002', @Svlan = 1852, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PD_02' AND Kit = 'ARU_BG_002' AND Svlan = 1854) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PD_02', @Kit = 'ARU_BG_002', @Svlan = 1854, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PDANA' AND Kit = 'ARU_BG_002' AND Svlan = 1649) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PDANA', @Kit = 'ARU_BG_002', @Svlan = 1649, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PDCZ1' AND Kit = 'ARU_BG_002' AND Svlan = 1650) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PDCZ1', @Kit = 'ARU_BG_002', @Svlan = 1650, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PDDQA' AND Kit = 'ARU_BG_002' AND Svlan = 1651) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PDDQA', @Kit = 'ARU_BG_002', @Svlan = 1651, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PDDZA' AND Kit = 'ARU_BG_002' AND Svlan = 1652) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PDDZA', @Kit = 'ARU_BG_002', @Svlan = 1652, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PE_01' AND Kit = 'ARU_BG_002' AND Svlan = 1216) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PE_01', @Kit = 'ARU_BG_002', @Svlan = 1216, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PE_02' AND Kit = 'ARU_BG_002' AND Svlan = 1340) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PE_02', @Kit = 'ARU_BG_002', @Svlan = 1340, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PEEBA' AND Kit = 'ARU_BG_002' AND Svlan = 1519) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PEEBA', @Kit = 'ARU_BG_002', @Svlan = 1519, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PEEKA' AND Kit = 'ARU_BG_002' AND Svlan = 1523) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PEEKA', @Kit = 'ARU_BG_002', @Svlan = 1523, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PG_01' AND Kit = 'ARU_BG_002' AND Svlan = 1362) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PG_01', @Kit = 'ARU_BG_002', @Svlan = 1362, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PG_02' AND Kit = 'ARU_BG_002' AND Svlan = 1809) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PG_02', @Kit = 'ARU_BG_002', @Svlan = 1809, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PG_04' AND Kit = 'ARU_BG_002' AND Svlan = 1889) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PG_04', @Kit = 'ARU_BG_002', @Svlan = 1889, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PGBLA' AND Kit = 'ARU_BG_002' AND Svlan = 1513) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PGBLA', @Kit = 'ARU_BG_002', @Svlan = 1513, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PI_01' AND Kit = 'ARU_AR_001' AND Svlan = 1213) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PI_01', @Kit = 'ARU_AR_001', @Svlan = 1213, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PIARA' AND Kit = 'ARU_AR_001' AND Svlan = 1519) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PIARA', @Kit = 'ARU_AR_001', @Svlan = 1519, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PIAUA' AND Kit = 'ARU_AR_001' AND Svlan = 1520) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PIAUA', @Kit = 'ARU_AR_001', @Svlan = 1520, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PNACA' AND Kit = 'ARU_BG_002' AND Svlan = 1666) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PNACA', @Kit = 'ARU_BG_002', @Svlan = 1666, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PNAEA' AND Kit = 'ARU_BG_002' AND Svlan = 1667) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PNAEA', @Kit = 'ARU_BG_002', @Svlan = 1667, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PNASA' AND Kit = 'ARU_BG_002' AND Svlan = 1668) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PNASA', @Kit = 'ARU_BG_002', @Svlan = 1668, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PNAXA' AND Kit = 'ARU_BG_002' AND Svlan = 1669) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PNAXA', @Kit = 'ARU_BG_002', @Svlan = 1669, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PO_01' AND Kit = 'ARU_AR_001' AND Svlan = 1211) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PO_01', @Kit = 'ARU_AR_001', @Svlan = 1211, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PO_02' AND Kit = 'ARU_AR_001' AND Svlan = 1847) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PO_02', @Kit = 'ARU_AR_001', @Svlan = 1847, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'POAEA' AND Kit = 'ARU_AR_001' AND Svlan = 1521) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'POAEA', @Kit = 'ARU_AR_001', @Svlan = 1521, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PR_01' AND Kit = 'ARU_BG_002' AND Svlan = 1884) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PR_01', @Kit = 'ARU_BG_002', @Svlan = 1884, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PV_01' AND Kit = 'ARU_BG_002' AND Svlan = 1914) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PV_01', @Kit = 'ARU_BG_002', @Svlan = 1914, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PZ_01' AND Kit = 'ARU_BG_002' AND Svlan = 1869) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PZ_01', @Kit = 'ARU_BG_002', @Svlan = 1869, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PZABA' AND Kit = 'ARU_BG_002' AND Svlan = 1560) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PZABA', @Kit = 'ARU_BG_002', @Svlan = 1560, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PZABA' AND Kit = 'ARU_BG_002' AND Svlan = 1502) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PZABA', @Kit = 'ARU_BG_002', @Svlan = 1502, @Priority = 20 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PZAGA' AND Kit = 'ARU_BG_002' AND Svlan = 1561) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PZAGA', @Kit = 'ARU_BG_002', @Svlan = 1561, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PZBQA' AND Kit = 'ARU_BG_002' AND Svlan = 1562) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PZBQA', @Kit = 'ARU_BG_002', @Svlan = 1562, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PZCT1' AND Kit = 'ARU_BG_002' AND Svlan = 1563) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PZCT1', @Kit = 'ARU_BG_002', @Svlan = 1563, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'PZDTA' AND Kit = 'ARU_BG_002' AND Svlan = 1564) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'PZDTA', @Kit = 'ARU_BG_002', @Svlan = 1564, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RA_01' AND Kit = 'ARU_BG_002' AND Svlan = 1886) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RA_01', @Kit = 'ARU_BG_002', @Svlan = 1886, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RC_01' AND Kit = 'ARU_BG_002' AND Svlan = 1872) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RC_01', @Kit = 'ARU_BG_002', @Svlan = 1872, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RE_01' AND Kit = 'ARU_BG_002' AND Svlan = 1888) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RE_01', @Kit = 'ARU_BG_002', @Svlan = 1888, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'REAMA' AND Kit = 'ARU_BG_002' AND Svlan = 1682) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'REAMA', @Kit = 'ARU_BG_002', @Svlan = 1682, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'REBPA' AND Kit = 'ARU_BG_002' AND Svlan = 1683) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'REBPA', @Kit = 'ARU_BG_002', @Svlan = 1683, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RG_01' AND Kit = 'ARU_BG_002' AND Svlan = 1893) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RG_01', @Kit = 'ARU_BG_002', @Svlan = 1893, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RGACA' AND Kit = 'ARU_BG_002' AND Svlan = 1591) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RGACA', @Kit = 'ARU_BG_002', @Svlan = 1591, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RI_01' AND Kit = 'ARU_BG_002' AND Svlan = 1899) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RI_01', @Kit = 'ARU_BG_002', @Svlan = 1899, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RM_01' AND Kit = 'ARU_BG_002' AND Svlan = 1900) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RM_01', @Kit = 'ARU_BG_002', @Svlan = 1900, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RM_09' AND Kit = 'ARU_BG_002' AND Svlan = 1920) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RM_09', @Kit = 'ARU_BG_002', @Svlan = 1920, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RM_16' AND Kit = 'ARU_BG_002' AND Svlan = 1921) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RM_16', @Kit = 'ARU_BG_002', @Svlan = 1921, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RM_18' AND Kit = 'ARU_BG_002' AND Svlan = 1837) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RM_18', @Kit = 'ARU_BG_002', @Svlan = 1837, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RM_19' AND Kit = 'ARU_BG_002' AND Svlan = 1922) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RM_19', @Kit = 'ARU_BG_002', @Svlan = 1922, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RM_33' AND Kit = 'ARU_BG_002' AND Svlan = 1923) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RM_33', @Kit = 'ARU_BG_002', @Svlan = 1923, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RM_34' AND Kit = 'ARU_BG_002' AND Svlan = 1924) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RM_34', @Kit = 'ARU_BG_002', @Svlan = 1924, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RMAPA' AND Kit = 'ARU_BG_002' AND Svlan = 1542) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RMAPA', @Kit = 'ARU_BG_002', @Svlan = 1542, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RMARA' AND Kit = 'ARU_BG_002' AND Svlan = 1543) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RMARA', @Kit = 'ARU_BG_002', @Svlan = 1543, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RMAUA' AND Kit = 'ARU_BG_002' AND Svlan = 1544) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RMAUA', @Kit = 'ARU_BG_002', @Svlan = 1544, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RMBAA' AND Kit = 'ARU_BG_002' AND Svlan = 1545) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RMBAA', @Kit = 'ARU_BG_002', @Svlan = 1545, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'RMDZA' AND Kit = 'ARU_BG_002' AND Svlan = 1546) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'RMDZA', @Kit = 'ARU_BG_002', @Svlan = 1546, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ROABA' AND Kit = 'ARU_BG_002' AND Svlan = 1653) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ROABA', @Kit = 'ARU_BG_002', @Svlan = 1653, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ROACA' AND Kit = 'ARU_BG_002' AND Svlan = 1654) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ROACA', @Kit = 'ARU_BG_002', @Svlan = 1654, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ROAVA' AND Kit = 'ARU_BG_002' AND Svlan = 1684) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ROAVA', @Kit = 'ARU_BG_002', @Svlan = 1684, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ROAVA' AND Kit = 'ARU_BG_002' AND Svlan = 1655) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ROAVA', @Kit = 'ARU_BG_002', @Svlan = 1655, @Priority = 20 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'ROBKA' AND Kit = 'ARU_BG_002' AND Svlan = 1656) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'ROBKA', @Kit = 'ARU_BG_002', @Svlan = 1656, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SA_01' AND Kit = 'ARU_BG_002' AND Svlan = 1849) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SA_01', @Kit = 'ARU_BG_002', @Svlan = 1849, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SAAFA' AND Kit = 'ARU_BG_002' AND Svlan = 1554) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SAAFA', @Kit = 'ARU_BG_002', @Svlan = 1554, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SABTA' AND Kit = 'ARU_BG_002' AND Svlan = 1555) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SABTA', @Kit = 'ARU_BG_002', @Svlan = 1555, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SADBA' AND Kit = 'ARU_BG_002' AND Svlan = 1556) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SADBA', @Kit = 'ARU_BG_002', @Svlan = 1556, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SAEPA' AND Kit = 'ARU_BG_002' AND Svlan = 1557) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SAEPA', @Kit = 'ARU_BG_002', @Svlan = 1557, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SAEQA' AND Kit = 'ARU_BG_002' AND Svlan = 1500) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SAEQA', @Kit = 'ARU_BG_002', @Svlan = 1500, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SAFVA' AND Kit = 'ARU_BG_002' AND Svlan = 1558) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SAFVA', @Kit = 'ARU_BG_002', @Svlan = 1558, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SIAEA' AND Kit = 'ARU_AR_001' AND Svlan = 1522) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SIAEA', @Kit = 'ARU_AR_001', @Svlan = 1522, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SIANA' AND Kit = 'ARU_AR_001' AND Svlan = 1523) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SIANA', @Kit = 'ARU_AR_001', @Svlan = 1523, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SIBBA' AND Kit = 'ARU_AR_001' AND Svlan = 1524) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SIBBA', @Kit = 'ARU_AR_001', @Svlan = 1524, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SIBI1' AND Kit = 'ARU_AR_001' AND Svlan = 1525) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SIBI1', @Kit = 'ARU_AR_001', @Svlan = 1525, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SO_01' AND Kit = 'ARU_BG_002' AND Svlan = 1800) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SO_01', @Kit = 'ARU_BG_002', @Svlan = 1800, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SP_01' AND Kit = 'ARU_BG_002' AND Svlan = 1361) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SP_01', @Kit = 'ARU_BG_002', @Svlan = 1361, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SR_01' AND Kit = 'ARU_BG_002' AND Svlan = 1895) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SR_01', @Kit = 'ARU_BG_002', @Svlan = 1895, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SS_01' AND Kit = 'ARU_BG_002' AND Svlan = 1819) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SS_01', @Kit = 'ARU_BG_002', @Svlan = 1819, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SS_03' AND Kit = 'ARU_BG_002' AND Svlan = 1820) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SS_03', @Kit = 'ARU_BG_002', @Svlan = 1820, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'SVBBA' AND Kit = 'ARU_BG_002' AND Svlan = 1673) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'SVBBA', @Kit = 'ARU_BG_002', @Svlan = 1673, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TA_01' AND Kit = 'ARU_BG_002' AND Svlan = 1864) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TA_01', @Kit = 'ARU_BG_002', @Svlan = 1864, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TA_02' AND Kit = 'ARU_BG_002' AND Svlan = 1865) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TA_02', @Kit = 'ARU_BG_002', @Svlan = 1865, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TE_01' AND Kit = 'ARU_BG_002' AND Svlan = 1928) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TE_01', @Kit = 'ARU_BG_002', @Svlan = 1928, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TEAG1' AND Kit = 'ARU_BG_002' AND Svlan = 1535) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TEAG1', @Kit = 'ARU_BG_002', @Svlan = 1535, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TNABA' AND Kit = 'ARU_BG_002' AND Svlan = 1639) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TNABA', @Kit = 'ARU_BG_002', @Svlan = 1639, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TNALA' AND Kit = 'ARU_BG_002' AND Svlan = 1640) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TNALA', @Kit = 'ARU_BG_002', @Svlan = 1640, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TNCLA' AND Kit = 'ARU_BG_002' AND Svlan = 1641) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TNCLA', @Kit = 'ARU_BG_002', @Svlan = 1641, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TNDPA' AND Kit = 'ARU_BG_002' AND Svlan = 1642) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TNDPA', @Kit = 'ARU_BG_002', @Svlan = 1642, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TNEHA' AND Kit = 'ARU_BG_002' AND Svlan = 1643) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TNEHA', @Kit = 'ARU_BG_002', @Svlan = 1643, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TNFPA' AND Kit = 'ARU_BG_002' AND Svlan = 1644) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TNFPA', @Kit = 'ARU_BG_002', @Svlan = 1644, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TNICA' AND Kit = 'ARU_BG_002' AND Svlan = 1647) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TNICA', @Kit = 'ARU_BG_002', @Svlan = 1647, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TO/FCO/1' AND Kit = 'ARU_BG_002' AND Svlan = 1341) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TO/FCO/1', @Kit = 'ARU_BG_002', @Svlan = 1341, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TO/FCO/2' AND Kit = 'ARU_BG_002' AND Svlan = 1838) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TO/FCO/2', @Kit = 'ARU_BG_002', @Svlan = 1838, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TO/FCO/3' AND Kit = 'ARU_BG_002' AND Svlan = 1840) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TO/FCO/3', @Kit = 'ARU_BG_002', @Svlan = 1840, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TOH_1' AND Kit = 'ARU_BG_002' AND Svlan = 1841) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TOH_1', @Kit = 'ARU_BG_002', @Svlan = 1841, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TOH_2' AND Kit = 'ARU_BG_002' AND Svlan = 1842) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TOH_2', @Kit = 'ARU_BG_002', @Svlan = 1842, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TOH_3' AND Kit = 'ARU_BG_002' AND Svlan = 1844) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TOH_3', @Kit = 'ARU_BG_002', @Svlan = 1844, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TPABA' AND Kit = 'ARU_BG_002' AND Svlan = 1592) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TPABA', @Kit = 'ARU_BG_002', @Svlan = 1592, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TPAGA' AND Kit = 'ARU_BG_002' AND Svlan = 1593) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TPAGA', @Kit = 'ARU_BG_002', @Svlan = 1593, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TPAMA' AND Kit = 'ARU_BG_002' AND Svlan = 1594) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TPAMA', @Kit = 'ARU_BG_002', @Svlan = 1594, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TR_01' AND Kit = 'ARU_BG_002' AND Svlan = 1890) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TR_01', @Kit = 'ARU_BG_002', @Svlan = 1890, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TRACA' AND Kit = 'ARU_BG_002' AND Svlan = 1514) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TRACA', @Kit = 'ARU_BG_002', @Svlan = 1514, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TRAFA' AND Kit = 'ARU_BG_002' AND Svlan = 1520) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TRAFA', @Kit = 'ARU_BG_002', @Svlan = 1520, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TRANA' AND Kit = 'ARU_BG_002' AND Svlan = 1521) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TRANA', @Kit = 'ARU_BG_002', @Svlan = 1521, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TRAOA' AND Kit = 'ARU_BG_002' AND Svlan = 1533) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TRAOA', @Kit = 'ARU_BG_002', @Svlan = 1533, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TRAOA' AND Kit = 'ARU_BG_002' AND Svlan = 1522) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TRAOA', @Kit = 'ARU_BG_002', @Svlan = 1522, @Priority = 20 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TRAPA' AND Kit = 'ARU_BG_002' AND Svlan = 1528) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TRAPA', @Kit = 'ARU_BG_002', @Svlan = 1528, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TRBAA' AND Kit = 'ARU_BG_002' AND Svlan = 1534) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TRBAA', @Kit = 'ARU_BG_002', @Svlan = 1534, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TRBAA' AND Kit = 'ARU_BG_002' AND Svlan = 1529) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TRBAA', @Kit = 'ARU_BG_002', @Svlan = 1529, @Priority = 20 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TRBGA' AND Kit = 'ARU_BG_002' AND Svlan = 1530) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TRBGA', @Kit = 'ARU_BG_002', @Svlan = 1530, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TV_01' AND Kit = 'ARU_BG_002' AND Svlan = 1857) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TV_01', @Kit = 'ARU_BG_002', @Svlan = 1857, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'TVARA' AND Kit = 'ARU_BG_002' AND Svlan = 1657) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'TVARA', @Kit = 'ARU_BG_002', @Svlan = 1657, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'UD_01' AND Kit = 'ARU_BG_002' AND Svlan = 1866) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'UD_01', @Kit = 'ARU_BG_002', @Svlan = 1866, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'UD_02' AND Kit = 'ARU_BG_002' AND Svlan = 1868) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'UD_02', @Kit = 'ARU_BG_002', @Svlan = 1868, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'UDACA' AND Kit = 'ARU_BG_002' AND Svlan = 1670) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'UDACA', @Kit = 'ARU_BG_002', @Svlan = 1670, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'UDAKA' AND Kit = 'ARU_BG_002' AND Svlan = 1671) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'UDAKA', @Kit = 'ARU_BG_002', @Svlan = 1671, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'UDCDA' AND Kit = 'ARU_BG_002' AND Svlan = 1672) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'UDCDA', @Kit = 'ARU_BG_002', @Svlan = 1672, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VA_01' AND Kit = 'ARU_BG_002' AND Svlan = 1915) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VA_01', @Kit = 'ARU_BG_002', @Svlan = 1915, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VA_02' AND Kit = 'ARU_BG_002' AND Svlan = 1916) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VA_02', @Kit = 'ARU_BG_002', @Svlan = 1916, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VAAFA' AND Kit = 'ARU_BG_002' AND Svlan = 1637) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VAAFA', @Kit = 'ARU_BG_002', @Svlan = 1637, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VADDA' AND Kit = 'ARU_BG_002' AND Svlan = 1638) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VADDA', @Kit = 'ARU_BG_002', @Svlan = 1638, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VBACA' AND Kit = 'ARU_BG_002' AND Svlan = 1599) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VBACA', @Kit = 'ARU_BG_002', @Svlan = 1599, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VBARA' AND Kit = 'ARU_BG_002' AND Svlan = 1600) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VBARA', @Kit = 'ARU_BG_002', @Svlan = 1600, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VBCKA' AND Kit = 'ARU_BG_002' AND Svlan = 1601) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VBCKA', @Kit = 'ARU_BG_002', @Svlan = 1601, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VC_01' AND Kit = 'ARU_BG_002' AND Svlan = 1845) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VC_01', @Kit = 'ARU_BG_002', @Svlan = 1845, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VCBAA' AND Kit = 'ARU_BG_002' AND Svlan = 1602) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VCBAA', @Kit = 'ARU_BG_002', @Svlan = 1602, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VCBSA' AND Kit = 'ARU_BG_002' AND Svlan = 1603) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VCBSA', @Kit = 'ARU_BG_002', @Svlan = 1603, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VCBUA' AND Kit = 'ARU_BG_002' AND Svlan = 1604) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VCBUA', @Kit = 'ARU_BG_002', @Svlan = 1604, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VCCWA' AND Kit = 'ARU_BG_002' AND Svlan = 1605) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VCCWA', @Kit = 'ARU_BG_002', @Svlan = 1605, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VCDGA' AND Kit = 'ARU_BG_002' AND Svlan = 1606) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VCDGA', @Kit = 'ARU_BG_002', @Svlan = 1606, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VE_01' AND Kit = 'ARU_BG_002' AND Svlan = 1859) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VE_01', @Kit = 'ARU_BG_002', @Svlan = 1859, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VE_02' AND Kit = 'ARU_BG_002' AND Svlan = 1860) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VE_02', @Kit = 'ARU_BG_002', @Svlan = 1860, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VE_03' AND Kit = 'ARU_BG_002' AND Svlan = 1862) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VE_03', @Kit = 'ARU_BG_002', @Svlan = 1862, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VEAUA' AND Kit = 'ARU_BG_002' AND Svlan = 1658) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VEAUA', @Kit = 'ARU_BG_002', @Svlan = 1658, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VIAIA' AND Kit = 'ARU_BG_002' AND Svlan = 1659) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VIAIA', @Kit = 'ARU_BG_002', @Svlan = 1659, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VIAIA' AND Kit = 'ARU_BG_002' AND Svlan = 1645) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VIAIA', @Kit = 'ARU_BG_002', @Svlan = 1645, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VIAKA' AND Kit = 'ARU_BG_002' AND Svlan = 1660) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VIAKA', @Kit = 'ARU_BG_002', @Svlan = 1660, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VIBJA' AND Kit = 'ARU_BG_002' AND Svlan = 1661) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VIBJA', @Kit = 'ARU_BG_002', @Svlan = 1661, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VIDWA' AND Kit = 'ARU_BG_002' AND Svlan = 1662) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VIDWA', @Kit = 'ARU_BG_002', @Svlan = 1662, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VIENA' AND Kit = 'ARU_BG_002' AND Svlan = 1663) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VIENA', @Kit = 'ARU_BG_002', @Svlan = 1663, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VR_01' AND Kit = 'ARU_BG_002' AND Svlan = 1917) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VR_01', @Kit = 'ARU_BG_002', @Svlan = 1917, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VR_02' AND Kit = 'ARU_BG_002' AND Svlan = 1918) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VR_02', @Kit = 'ARU_BG_002', @Svlan = 1918, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VRBJA' AND Kit = 'ARU_BG_002' AND Svlan = 1664) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VRBJA', @Kit = 'ARU_BG_002', @Svlan = 1664, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VRBTA' AND Kit = 'ARU_BG_002' AND Svlan = 1665) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VRBTA', @Kit = 'ARU_BG_002', @Svlan = 1665, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VTARA' AND Kit = 'ARU_BG_002' AND Svlan = 1547) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VTARA', @Kit = 'ARU_BG_002', @Svlan = 1547, @Priority = 10 END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSvlans WHERE Pop = 'VTAWA' AND Kit = 'ARU_BG_002' AND Svlan = 1548) BEGIN EXEC [AddFiberServiceSvlan] @Pop = 'VTAWA', @Kit = 'ARU_BG_002', @Svlan = 1548, @Priority = 10 END