-- USE ArubaDelivery

-- SELECT 
--     FS.ServiceId, 
--     FST.Code AS FiberType,
--     CT.[Name] AS CustomerType,
-- 	ABT.Code AS ActivationCostType,
--     CSS.[Name] AS LineStatus, 
--     SS.[Name] AS InternalStatus, 
--     S.ActivatedOnUtc, 
--     S.ExpiresOnUtc, 
--     S.DeactivatedOnUtc,
--     FS.PendingRenewOrderId, 
--     AD.AppliedDuration AS PromoDuration, 
--     FS.Duration AS BillingCycleDuration, 
--     DATEDIFF(MONTH, S.ActivatedOnUtc, S.ExpiresOnUtc) AS PaidDuration,
--     (CASE WHEN FS.PendingRenewOrderId IS NOT NULL THEN DATEDIFF(MONTH, S.ActivatedOnUtc, DATEADD(MONTH, FS.Duration, S.ExpiresOnUtc)) ELSE DATEDIFF(MONTH, S.ActivatedOnUtc, S.ExpiresOnUtc) END) AS BilledDuration,
--     (CASE WHEN DATEPART(DAY, S.ActivatedOnUtc) <> DATEPART(DAY, S.ExpiresOnUtc) THEN 1 ELSE 0 END) AS PossbileDurationError,
-- 	ECT.ProductCode AS ActivationProductCode,
-- 	AEC.AppliedDuration,
-- 	(CASE WHEN S.ActivatedOnUtc IS NOT NULL THEN 
-- 		'IF (SELECT SUM(I.Durata) FROM Items I WITH(NOLOCK) JOIN Articoli A WITH(NOLOCK) ON A.IDArticolo = I.IDArticolo WHERE I.IDCollegamento = ' + CAST(FS.ServiceId AS VARCHAR) 
-- 		+ ' AND I.NomeTabCollegamento = ''ArubaDelivery.FiberServices'' AND A.Codice LIKE ''FIBER%'') <> ' + CAST(AEC.AppliedDuration AS VARCHAR) 
-- 		+ ' PRINT ''' + CAST(FS.ServiceId AS VARCHAR) + ','''
-- 		ELSE '' END) AS Check1,
-- 	(CASE WHEN S.ActivatedOnUtc IS NOT NULL AND FS.DeactivationRequestedOnUtc IS NULL AND S.DeactivatedOnUtc IS NULL THEN 
-- 		'IF (SELECT (SELECT MAX(Val) FROM (VALUES (SUM(CASE WHEN O.Annullato = 1 THEN 0 ELSE I.Durata END)), (SUM(CASE WHEN I.FlagEvaso = 1 THEN I.Durata ELSE 0 END))) AS Vals(Val)) FROM Items I WITH(NOLOCK) JOIN Ordini O WITH(NOLOCK) ON O.IDOrdine = I.IDOrdine JOIN Articoli A WITH(NOLOCK) ON A.IDArticolo = I.IDArticolo WHERE I.IDCollegamento = ' + CAST(FS.ServiceId AS VARCHAR) 
-- 		+ ' AND I.NomeTabCollegamento = ''ArubaDelivery.FiberServices'' AND A.Codice LIKE ''FIBER%'') <> ' + CAST(AEC.AppliedDuration AS VARCHAR) 
-- 		+ ' PRINT ''' + CAST(FS.ServiceId AS VARCHAR) + ','''
-- 		ELSE '' END) AS Check2
-- FROM FiberServices FS WITH(NOLOCK)
-- JOIN [Services] S WITH(NOLOCK) ON S.ServiceID = FS.ServiceId
-- JOIN FiberServiceTypes FST WITH(NOLOCK) ON FST.Id = FS.FiberServiceType
-- JOIN ConnectivityServiceStatuses CSS WITH(NOLOCK) ON CSS.ConnectivityServiceStatusId = FS.ConnectivityServiceStatusId
-- JOIN ServiceStatuses SS WITH(NOLOCK) ON SS.ServiceStatusID = S.ServiceStatusID
-- JOIN FiberServiceActivationBillingTypes ABT WITH(NOLOCK) ON ABT.FiberServiceActivationBillingTypeId = FS.ActivationBillingTypeId
-- JOIN FiberServiceOrderCustomerTypes CT WITH(NOLOCK) ON CT.FiberServiceOrderCustomerTypeId = FS.FiberServiceOrderCustomerTypeId
-- LEFT JOIN FiberServiceAppliedDiscounts AD WITH(NOLOCK) ON AD.FiberServiceId = FS.ServiceId AND AD.DiscountCode IN ('FIBER_ACTIVATION_WHITEAREA_PROMONATALE2021', 'FIBER_ACTIVATION_WHITEAREA_EXT_PROMONATALE2021')
-- LEFT JOIN FiberServiceAppliedExtraCosts AEC WITH(NOLOCK) ON AEC.FiberServiceId = FS.ServiceId AND AEC.FiberServiceExtraCostTypeId IN (SELECT FiberServiceExtraCostTypeId FROM FiberServiceExtraCostTypes WHERE ProductCode IN ('FIBER_ACTIVATION_WHITEAREA', 'FIBER_ACTIVATION_WHITEAREA_EXT'))
-- LEFT JOIN FiberServiceExtraCostTypes ECT WITH(NOLOCK) ON ECT.FiberServiceExtraCostTypeId = AEC.FiberServiceExtraCostTypeId
-- WHERE ABT.Code IN ('STD_WA_24M', 'EXT_WA_24M')






-- USE Technorail

-- SELECT 
--     I.IDCollegamento, 
--     (SELECT COUNT(DISTINCT I2.IDArticolo) FROM Items I2 WITH(NOLOCK) JOIN Articoli A2 WITH(NOLOCK) ON A2.IDArticolo = I2.IDArticolo WHERE I2.IDCollegamento = I.IDCollegamento AND I2.NomeTabCollegamento = 'ArubaDelivery.FiberServices' AND A2.Codice LIKE 'FIBER%') AS FiberTypes,
--     COUNT(1) AS Orders, 
--     (SELECT COUNT(1) FROM Items I2 WITH(NOLOCK) JOIN Articoli A2 WITH(NOLOCK) ON A2.IDArticolo = I2.IDArticolo WHERE I2.IDCollegamento = I.IDCollegamento AND I2.NomeTabCollegamento = 'ArubaDelivery.FiberServices' AND A2.Codice LIKE 'FIBER%') AS OrdersControl,
--     SUM(CASE WHEN I.Rinnovo = 1 THEN 1 ELSE 0 END) AS Renews,
--     SUM(CASE WHEN O.Annullato = 1 THEN 1 ELSE 0 END) AS Canceled,
--     SUM(CASE WHEN I.FlagEvaso = 1 THEN 1 ELSE 0 END) AS Evaso,
--     SUM(I.Durata) AS Duration,
--     SUM(CASE WHEN I.Durata = 0 THEN 1 ELSE 0 END) AS Duration0,
--     SUM(CASE WHEN I.Durata IS NULL THEN 1 ELSE 0 END) AS DurationNull,
--     SUM(CASE WHEN O.Annullato = 1 THEN 0 ELSE I.Durata END) AS DurationNotCanceled,
--     SUM(CASE WHEN I.FlagEvaso = 1 THEN I.Durata ELSE 0 END) AS DurationEvaso,
-- 	(SELECT MAX(Val) FROM (VALUES (SUM(CASE WHEN O.Annullato = 1 THEN 0 ELSE I.Durata END)), (SUM(CASE WHEN I.FlagEvaso = 1 THEN I.Durata ELSE 0 END))) AS Vals(Val)) AS Duration2,
--     MIN(I.Durata) AS MinDuration,
--     MAX(I.Durata) AS MaxDuration
-- FROM Items I WITH(NOLOCK)
-- JOIN Ordini O WITH(NOLOCK) ON O.IDOrdine = I.IDOrdine
-- JOIN Articoli A WITH(NOLOCK) ON A.IDArticolo = I.IDArticolo
-- WHERE A.Codice IN ('FIB_ACT_W', 'FIB_ACT_W1') AND I.IDCollegamento IS NOT NULL
-- GROUP BY I.IDCollegamento
-- ORDER BY I.IDCollegamento 




