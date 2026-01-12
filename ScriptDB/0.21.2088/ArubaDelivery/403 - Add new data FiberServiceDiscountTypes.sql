USE ArubaDelivery
GO


-- FIBER_2024_PRO

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2024_PRO_VC_FIBRA1EURO')
BEGIN

    INSERT INTO FiberServiceDiscountTypes (
        FiberServiceDiscountTypeId,
        [Description],
        DiscountCode,
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    )
    SELECT
        110,
        [Description],
        'FIBER_2024_PRO_VC_FIBRA1EURO',
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    FROM FiberServiceDiscountTypes
    WHERE DiscountCode = 'FIBER_PRO_VC_FIBRA1EURO'

END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2024_PRO_VC_MASTERCARD15X12')
BEGIN

    INSERT INTO FiberServiceDiscountTypes (
        FiberServiceDiscountTypeId,
        [Description],
        DiscountCode,
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    )
    SELECT
        111,
        [Description],
        'FIBER_2024_PRO_VC_MASTERCARD15X12',
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    FROM FiberServiceDiscountTypes
    WHERE DiscountCode = 'FIBER_PRO_VC_MASTERCARD15X12'

END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2024_PRO_VC_LOTTOMATICA20X6')
BEGIN

    INSERT INTO FiberServiceDiscountTypes (
        FiberServiceDiscountTypeId,
        [Description],
        DiscountCode,
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    )
    SELECT
        112,
        [Description],
        'FIBER_2024_PRO_VC_LOTTOMATICA20X6',
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    FROM FiberServiceDiscountTypes
    WHERE DiscountCode = 'FIBER_PRO_VC_LOTTOMATICA20X6'

END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2024_PRO_VC_TRANSCOM20X6')
BEGIN

    INSERT INTO FiberServiceDiscountTypes (
        FiberServiceDiscountTypeId,
        [Description],
        DiscountCode,
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    )
    SELECT
        113,
        [Description],
        'FIBER_2024_PRO_VC_TRANSCOM20X6',
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    FROM FiberServiceDiscountTypes
    WHERE DiscountCode = 'FIBER_PRO_VC_TRANSCOM20X6'

END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2024_PRO_REFERRAL_P1A')
BEGIN

    INSERT INTO FiberServiceDiscountTypes (
        FiberServiceDiscountTypeId,
        [Description],
        DiscountCode,
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    )
    SELECT
        114,
        [Description],
        'FIBER_2024_PRO_REFERRAL_P1A',
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    FROM FiberServiceDiscountTypes
    WHERE DiscountCode = 'FIBER_PRO_REFERRAL_P1A'

END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_2024_PRO_REFERRAL_P1A_REWARD')
BEGIN

    INSERT INTO FiberServiceDiscountTypes (
        FiberServiceDiscountTypeId,
        [Description],
        DiscountCode,
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    )
    SELECT
        115,
        [Description],
        'FIBER_2024_PRO_REFERRAL_P1A_REWARD',
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    FROM FiberServiceDiscountTypes
    WHERE DiscountCode = 'FIBER_PRO_REFERRAL_P1A_REWARD'

END


-- FIBER_FTTC_2024_PRO

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_2024_PRO_VC_FIBRA1EURO')
BEGIN

    INSERT INTO FiberServiceDiscountTypes (
        FiberServiceDiscountTypeId,
        [Description],
        DiscountCode,
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    )
    SELECT
        116,
        [Description],
        'FIBER_FTTC_2024_PRO_VC_FIBRA1EURO',
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    FROM FiberServiceDiscountTypes
    WHERE DiscountCode = 'FIBER_FTTC_PRO_VC_FIBRA1EURO'

END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_2024_PRO_VC_MASTERCARD15X12')
BEGIN

    INSERT INTO FiberServiceDiscountTypes (
        FiberServiceDiscountTypeId,
        [Description],
        DiscountCode,
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    )
    SELECT
        117,
        [Description],
        'FIBER_FTTC_2024_PRO_VC_MASTERCARD15X12',
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    FROM FiberServiceDiscountTypes
    WHERE DiscountCode = 'FIBER_FTTC_PRO_VC_MASTERCARD15X12'

END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_2024_PRO_VC_LOTTOMATICA20X6')
BEGIN

    INSERT INTO FiberServiceDiscountTypes (
        FiberServiceDiscountTypeId,
        [Description],
        DiscountCode,
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    )
    SELECT
        118,
        [Description],
        'FIBER_FTTC_2024_PRO_VC_LOTTOMATICA20X6',
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    FROM FiberServiceDiscountTypes
    WHERE DiscountCode = 'FIBER_FTTC_PRO_VC_LOTTOMATICA20X6'

END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_2024_PRO_VC_TRANSCOM20X6')
BEGIN

    INSERT INTO FiberServiceDiscountTypes (
        FiberServiceDiscountTypeId,
        [Description],
        DiscountCode,
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    )
    SELECT
        119,
        [Description],
        'FIBER_FTTC_2024_PRO_VC_TRANSCOM20X6',
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    FROM FiberServiceDiscountTypes
    WHERE DiscountCode = 'FIBER_FTTC_PRO_VC_TRANSCOM20X6'

END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_2024_PRO_REFERRAL_P1A')
BEGIN

    INSERT INTO FiberServiceDiscountTypes (
        FiberServiceDiscountTypeId,
        [Description],
        DiscountCode,
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    )
    SELECT
        120,
        [Description],
        'FIBER_FTTC_2024_PRO_REFERRAL_P1A',
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    FROM FiberServiceDiscountTypes
    WHERE DiscountCode = 'FIBER_FTTC_PRO_REFERRAL_P1A'

END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountTypes WHERE DiscountCode = 'FIBER_FTTC_2024_PRO_REFERRAL_P1A_REWARD')
BEGIN

    INSERT INTO FiberServiceDiscountTypes (
        FiberServiceDiscountTypeId,
        [Description],
        DiscountCode,
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    )
    SELECT
        121,
        [Description],
        'FIBER_FTTC_2024_PRO_REFERRAL_P1A_REWARD',
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher,
        DiscountVoucherCampaignId,
        MaxOneTimeAmount,
        IsCustomApply,
        IsApplyHidden
    FROM FiberServiceDiscountTypes
    WHERE DiscountCode = 'FIBER_FTTC_PRO_REFERRAL_P1A_REWARD'

END