USE [ArubaDelivery]
GO


-- FiberServiceParentalControlFilters

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlFilters WHERE ParentalControlFilterId = 1)
BEGIN
    INSERT INTO FiberServiceParentalControlFilters(ParentalControlFilterId, [Description])
    VALUES (1, 'Contenuti per adulti e Gioco d’azzardo/Scommesse')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlFilters WHERE ParentalControlFilterId = 2)
BEGIN
    INSERT INTO FiberServiceParentalControlFilters(ParentalControlFilterId, [Description])
    VALUES (2, 'Armi')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlFilters WHERE ParentalControlFilterId = 3)
BEGIN
    INSERT INTO FiberServiceParentalControlFilters(ParentalControlFilterId, [Description])
    VALUES (3, 'Violenza, odio e discriminazione, promozione di pratiche che possono danneggiare la salute alla luce di consolidate conoscenze mediche')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceParentalControlFilters WHERE ParentalControlFilterId = 4)
BEGIN
    INSERT INTO FiberServiceParentalControlFilters(ParentalControlFilterId, [Description])
    VALUES (4, 'Sette e anonymizer')
END
