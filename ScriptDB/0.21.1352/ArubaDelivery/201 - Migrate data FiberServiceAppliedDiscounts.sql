USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

BEGIN TRANSACTION

-- calculate FiberServiceAppliedDiscounts.StartDate

	UPDATE FSAD
	SET FSAD.StartDate = CAST(S.ActivatedOnUtc AS DATE) 
	FROM FiberServiceAppliedDiscounts FSAD
	JOIN [Services] S ON S.ServiceID = FSAD.FiberServiceId
	WHERE FSAD.StartDate IS NULL AND S.ActivatedOnUtc IS NOT NULL AND FSAD.IsCurrent = 1


-- calculate FiberServiceAppliedDiscounts.EndDate

    DECLARE @serviceId INT
    DECLARE @duration INT
    DECLARE @applyDuration INT
    DECLARE @discountCode VARCHAR(50)
    DECLARE @startDate DATETIME

    DECLARE @PromoEndDates TABLE (ServiceId INT, DiscountCode VARCHAR(50), EndDate DATETIME)

	DECLARE serviceCursor CURSOR FOR
		SELECT FS.ServiceId, FS.Duration, FSDT.ApplyDuration, FSAD.DiscountCode, FSAD.StartDate
		FROM FiberServices FS
		JOIN FiberServiceAppliedDiscounts FSAD ON FSAD.FiberServiceId = FS.ServiceId
		JOIN FiberServiceDiscountTypes FSDT ON FSDT.DiscountCode = FSAD.DiscountCode
		WHERE FSAD.IsCurrent = 1 AND FSDT.ApplyDuration IS NOT NULL AND FSAD.StartDate IS NOT NULL AND FSAD.EndDate IS NULL

	OPEN serviceCursor
	FETCH NEXT FROM serviceCursor INTO @serviceId, @duration, @applyDuration, @discountCode, @startDate

	WHILE @@FETCH_STATUS = 0
	BEGIN

		DECLARE @promoEndDate DATETIME = @startDate
		DECLARE @billingCycleDuration INT = @duration
		DECLARE @remainingApplyDuration INT = @applyDuration

		WHILE @remainingApplyDuration > 0
		BEGIN
			SET @promoEndDate = DATEADD(MONTH, (SELECT MIN(duration) FROM (VALUES (@remainingApplyDuration), (@billingCycleDuration)) AS VALUE(duration)), @promoEndDate)
			SET @remainingApplyDuration = @remainingApplyDuration - @billingCycleDuration
		END

		INSERT INTO @PromoEndDates(ServiceId, DiscountCode, EndDate) VALUES (@serviceId, @discountCode, @promoEndDate)

		FETCH NEXT FROM serviceCursor INTO @serviceId, @duration, @applyDuration, @discountCode, @startDate

	END

	CLOSE serviceCursor
	DEALLOCATE serviceCursor

    -- query to check
	--SELECT FSAD.FiberServiceId, FSAD.DiscountCode, FS.Duration, FSDT.ApplyDuration, FSAD.StartDate, PED.EndDate
	--FROM FiberServices FS
	--JOIN FiberServiceAppliedDiscounts FSAD ON FSAD.FiberServiceId = FS.ServiceId
	--JOIN [Services] S ON S.ServiceID = FS.ServiceId
	--LEFT JOIN @PromoEndDates PED ON PED.ServiceId = FSAD.FiberServiceId AND PED.DiscountCode = FSAD.DiscountCode
	--JOIN FiberServiceDiscountTypes FSDT ON FSDT.DiscountCode = FSAD.DiscountCode
	--WHERE FSAD.IsCurrent = 1 AND FSAD.EndDate IS NULL

	UPDATE FSAD
	SET FSAD.EndDate = CAST(PED.EndDate AS DATE) 
	FROM FiberServiceAppliedDiscounts FSAD
	JOIN @PromoEndDates PED ON PED.ServiceId = FSAD.FiberServiceId AND PED.DiscountCode = FSAD.DiscountCode
	WHERE FSAD.IsCurrent = 1 AND FSAD.EndDate IS NULL

COMMIT
