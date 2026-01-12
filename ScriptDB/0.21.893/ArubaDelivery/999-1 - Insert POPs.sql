USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'AQALA') BEGIN EXEC [AddFiberServicePop] @Pop = 'AQALA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'ARAKA') BEGIN EXEC [AddFiberServicePop] @Pop = 'ARAKA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'CRCHA') BEGIN EXEC [AddFiberServicePop] @Pop = 'CRCHA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'FMAR1') BEGIN EXEC [AddFiberServicePop] @Pop = 'FMAR1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PAAFA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PAAFA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'PACHA') BEGIN EXEC [AddFiberServicePop] @Pop = 'PACHA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'TNAJA') BEGIN EXEC [AddFiberServicePop] @Pop = 'TNAJA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'UDEY1') BEGIN EXEC [AddFiberServicePop] @Pop = 'UDEY1' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'UDFDA') BEGIN EXEC [AddFiberServicePop] @Pop = 'UDFDA' END

IF NOT EXISTS (SELECT 1 FROM FiberServicePops WHERE Pop = 'VRCBA') BEGIN EXEC [AddFiberServicePop] @Pop = 'VRCBA' END