USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[USP_GetOffice365ActiveStats]    Script Date: 07/12/2016 10:49:23 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE USP_GetOffice365ActiveStats
	-- Add the parameters for the stored procedure here
	@ActiveDate datetime2
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	SELECT SUM(Quantity) as TotalCount, c.Description as ClassOfService
	FROM Services s
	INNER JOIN Office365Services o on o.ServiceID = s.ServiceID
	INNER JOIN ClassesOfService c ON c.ClassOfServiceID = s.ClassOfServiceID
	WHERE ActivatedOnUtc IS NOT NULL --is activated
	AND ActivatedOnUtc < @ActiveDate --is active
	AND
	(
		SuspendedOnUtc IS NULL --active at this moment
		OR
		SuspendedOnUtc > @ActiveDate --was active in the past
	)
	GROUP BY c.Description

END
