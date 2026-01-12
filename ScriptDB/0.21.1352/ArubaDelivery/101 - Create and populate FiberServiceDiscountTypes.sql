USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceDiscountTypes')
BEGIN

    CREATE TABLE FiberServiceDiscountTypes (
        FiberServiceDiscountTypeId INT NOT NULL,
        [Description] NVARCHAR(255) NOT NULL,
        DiscountCode VARCHAR(50) NOT NULL,
        ApplyDuration INT NULL,
        IsPromo BIT NOT NULL DEFAULT 0,
        PromoName NVARCHAR(255) NULL
    CONSTRAINT [PK_FiberServiceDiscountTypes] PRIMARY KEY CLUSTERED (FiberServiceDiscountTypeId))

END


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceDiscountTypes') AND [name] = 'IX_FiberServiceDiscountTypes_DiscountCode')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceDiscountTypes_DiscountCode ON FiberServiceDiscountTypes(DiscountCode)
END



IF ((SELECT COUNT(1) FROM FiberServiceDiscountTypes) = 0)
BEGIN

    BEGIN TRANSACTION

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (1, 'Christmas 2021 promo for Fibra Aruba', 'FIBER_BASE_PROMONATALE2021', 12, 1, 'Natale 2021')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (2, 'Christmas 2021 promo for Fibra Aruba Extra', 'FIBER_EXT_PROMONATALE2021', 12, 1, 'Natale 2021')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (3, 'Christmas 2021 promo for Attivazione aree bianche', 'FIBER_ACTIVATION_WHITEAREA_PROMONATALE2021', NULL, 1, 'Attivazione Natale 2021')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (4, 'Christmas 2021 promo for Attivazione aree bianche (ext)', 'FIBER_ACTIVATION_WHITEAREA_EXT_PROMONATALE2021', NULL, 1, 'Attivazione Natale 2021')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (5, 'Launch promo for Fibra Aruba 2022', 'FIBER_2022_LAUNCH', 12, 1, 'Febbraio 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (6, 'Launch promo for Fibra Aruba 2022 Aree Bianche', 'FIBER_2022_WA_LAUNCH', 12, 1, 'Febbraio 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (7, 'Launch promo for Fibra All In', 'FIBER_2022_ALL_LAUNCH', 12, 1, 'Febbraio 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (8, 'Launch promo for Fibra All In Aree Bianche', 'FIBER_2022_ALL_WA_LAUNCH', 12, 1, 'Febbraio 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (9, 'Government monthly contribution for Fibra Aruba PRO MISE (OpenFiber)', 'FIBER_MISE_ALL_GOV_OF', 18, 0, NULL)

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (10, 'Government monthly contribution for Fibra Aruba PRO MISE (Fastweb)', 'FIBER_MISE_ALL_GOV_FW', 18, 0, NULL)

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (11, 'Aruba monthly contribution for Fibra Aruba PRO MISE (Fastweb)', 'FIBER_MISE_ALL_ARU_FW', 18, 0, NULL)

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (12, 'April 2022 promo for Fibra Aruba 2022', 'FIBER_2022_PROMOAPRIL2022', 12, 1, 'Aprile 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (13, 'April 2022 promo for Fibra Aruba 2022 Aree Bianche', 'FIBER_2022_WA_PROMOAPRIL2022', 12, 1, 'Aprile 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (14, 'May 2022 promo for Fibra All In', 'FIBER_2022_ALL_PROMOMAY2022', 12, 1, 'Maggio 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (15, 'May 2022 promo for Fibra All In Aree Bianche', 'FIBER_2022_ALL_WA_PROMOMAY2022', 12, 1, 'Maggio 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (16, 'April 2022 promo for FTTC Aruba', 'FIBER_FTTC_PROMOAPRIL2022', 12, 1, 'Aprile 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (17, 'May 2022 promo for FTTC All In', 'FIBER_FTTC_ALL_PROMOMAY2022', 12, 1, 'Maggio 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (18, 'August 2022 promo for Fibra Aruba 2022', 'FIBER_2022_PROMOAUGUST2022', 6, 1, 'Agosto 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (19, 'August 2022 promo for Fibra Aruba 2022 Aree Bianche', 'FIBER_2022_WA_PROMOAUGUST2022', 6, 1, 'Agosto 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (20, 'August 2022 promo for Fibra All In', 'FIBER_2022_ALL_PROMOAUGUST2022', 6, 1, 'Agosto 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (21, 'August 2022 promo for Fibra All In Aree Bianche', 'FIBER_2022_ALL_WA_PROMOAUGUST2022', 6, 1, 'Agosto 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (22, 'August 2022 promo for FTTC Aruba', 'FIBER_FTTC_PROMOAUGUST2022', 6, 1, 'Agosto 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (23, 'August 2022 promo for FTTC All In', 'FIBER_FTTC_ALL_PROMOAUGUST2022', 6, 1, 'Agosto 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (24, 'Government monthly contribution for Fibra Aruba PRO XL MISE (OpenFiber)', 'FIBER_MISE_XL_GOV_OF', 36, 0, NULL)

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (25, 'December 2022 promo for Fibra Aruba 2022', 'FIBER_2022_PROMODECEMBER2022', 6, 1, 'Dicembre 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (26, 'December 2022 promo for Fibra Aruba 2022 Aree Bianche', 'FIBER_2022_WA_PROMODECEMBER2022', 6, 1, 'Dicembre 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (27, 'December 2022 promo for Fibra All In', 'FIBER_2022_ALL_PROMODECEMBER2022', 6, 1, 'Dicembre 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (28, 'December 2022 promo for Fibra All In Aree Bianche', 'FIBER_2022_ALL_WA_PROMODECEMBER2022', 6, 1, 'Dicembre 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (29, 'December 2022 promo for FTTC Aruba', 'FIBER_FTTC_PROMODECEMBER2022', 6, 1, 'Dicembre 2022')

    INSERT INTO FiberServiceDiscountTypes(FiberServiceDiscountTypeId, [Description], DiscountCode, ApplyDuration, IsPromo, PromoName)
    VALUES (30, 'December 2022 promo for FTTC All In', 'FIBER_FTTC_ALL_PROMODECEMBER2022', 6, 1, 'Dicembre 2022')

    COMMIT

END
