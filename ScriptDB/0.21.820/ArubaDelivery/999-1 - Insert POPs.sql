USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AGBKA') BEGIN EXEC [AddFiberServicePop] @Pop = 'AGBKA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CHAKA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CHAKA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CRDEA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CRDEA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FRAV1') BEGIN EXEC [AddFiberServicePop] @Pop = 'FRAV1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'ISAHA') BEGIN EXEC [AddFiberServicePop] @Pop = 'ISAHA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'MEBA1') BEGIN EXEC [AddFiberServicePop] @Pop = 'MEBA1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PCAGA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PCAGA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PGCC1') BEGIN EXEC [AddFiberServicePop] @Pop = 'PGCC1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PZAR1') BEGIN EXEC [AddFiberServicePop] @Pop = 'PZAR1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RMACA') BEGIN EXEC [AddFiberServicePop] @Pop = 'RMACA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'RMCF1') BEGIN EXEC [AddFiberServicePop] @Pop = 'RMCF1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'SVBCA') BEGIN EXEC [AddFiberServicePop] @Pop = 'SVBCA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TVATA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TVATA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'UDDIA') BEGIN EXEC [AddFiberServicePop] @Pop = 'UDDIA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VAAV1') BEGIN EXEC [AddFiberServicePop] @Pop = 'VAAV1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VCBL1') BEGIN EXEC [AddFiberServicePop] @Pop = 'VCBL1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VIEBA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VIEBA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VTAFA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VTAFA' END