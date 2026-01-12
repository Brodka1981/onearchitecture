USE [ArubaDelivery]
GO

SET XACT_ABORT ON
GO
SET NOCOUNT ON
GO

DECLARE @VoucherCodePrefix NVARCHAR(10) = (SELECT VoucherCodePrefix FROM FiberServiceDiscountVoucherCampaigns WHERE CampaignCode = 'Referral_PortaUnAmico')

BEGIN TRANSACTION

    -- align in case when doing some tests
    UPDATE FS
	SET FS.ReferralCode = @VoucherCodePrefix + RC.ReferralCode
    FROM FiberServices FS
	JOIN FiberServiceReferralCodes RC ON RC.FiberServiceId = FS.ServiceId
    WHERE FS.ReferralCode IS NULL

    UPDATE RC_Upd
    SET RC_Upd.FiberServiceId = FS.ServiceId
    FROM (
        SELECT
            ReferralCode,
            ROW_NUMBER() OVER(ORDER BY [Order] ASC) AS RowNumber
        FROM FiberServiceReferralCodes
        WHERE FiberServiceId IS NULL 
    ) RC
    JOIN (
        SELECT
            FS.ServiceId,
            ROW_NUMBER() OVER(ORDER BY FS.ServiceId ASC) AS RowNumber
        FROM FiberServices FS
        JOIN [Services] S ON S.ServiceID = FS.ServiceId
        WHERE S.ActivatedOnUtc IS NOT NULL AND FS.DeactivationRequestedOnUtc IS NULL AND FS.ReferralCode IS NULL
    ) FS ON FS.RowNumber = RC.RowNumber
	JOIN FiberServiceReferralCodes RC_Upd ON RC_Upd.ReferralCode = RC.ReferralCode

    UPDATE FS
	SET FS.ReferralCode = @VoucherCodePrefix + RC.ReferralCode
    FROM FiberServices FS
	JOIN FiberServiceReferralCodes RC ON RC.FiberServiceId = FS.ServiceId
    WHERE FS.ReferralCode IS NULL

COMMIT
