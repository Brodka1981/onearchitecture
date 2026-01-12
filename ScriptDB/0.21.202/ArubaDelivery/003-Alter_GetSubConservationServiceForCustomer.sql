USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[GetSubConservationServiceForCustomer]
(
	@CustomerID INT
)
AS
BEGIN
	SELECT TOP 1 s.[ServiceID], s.[CustomerID],s.[ActivatedOnUtc] ,s.[ExpiresOnUtc], s.[ServiceStatusID], t.[Name], s.[Login], s.[LoginID], sc.[UserName]
	FROM [Services] s
	INNER JOIN ServiceStatuses t ON s.[ServiceStatusID] = t.[ServiceStatusID]	
	LEFT JOIN SubConservationServices sc ON s.[ServiceId] = sc.[ServiceId]
	WHERE s.[ClassOfServiceID] = 24
	AND s.[ServiceStatusID] IN (1,2,4,7,8,9)
	AND s.[CustomerID] = @CustomerID
	ORDER BY s.[ServiceID] DESC
END

GO


