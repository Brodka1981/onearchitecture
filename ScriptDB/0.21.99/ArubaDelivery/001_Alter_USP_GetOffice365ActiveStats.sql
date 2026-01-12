USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[USP_GetOffice365ActiveStats]    Script Date: 15/12/2016 14:53:26 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[USP_GetOffice365ActiveStats]
	-- @ActiveDate is supposed to be MIDNIGHT in local time converted to UTC
	@ActiveDate datetime2
AS
BEGIN
	SET NOCOUNT ON;

	SELECT SUM(Quantity) as TotalCount, c.Description as ClassOfService
	FROM Services s
	INNER JOIN Office365Services o on o.ServiceID = s.ServiceID
	INNER JOIN ClassesOfService c ON c.ClassOfServiceID = s.ClassOfServiceID
	WHERE ActivatedOnUtc IS NOT NULL --is activated
	AND ActivatedOnUtc < DATEADD(DD, 1, @ActiveDate) --is active (or activated on the same day)
	AND
	(
		SuspendedOnUtc IS NULL --active at this moment
		OR
		SuspendedOnUtc > @ActiveDate --was active in the past
	)
	GROUP BY c.Description

END



