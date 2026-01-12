USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF (
EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetAllUsedServiceStatues')
OR
EXISTS (SELECT 1 FROM sys.procedures WHERE [name] = 'GetAllUsedServiceStatues')
)
    DROP PROCEDURE [dbo].[GetAllUsedServiceStatues]
GO

CREATE PROCEDURE [dbo].[GetAllUsedServiceStatues] 
( @ClassOfServiceID INT = NULL )
AS BEGIN 

-- check input
IF (
(@ClassOfServiceID IS NULL OR @ClassOfServiceID <= 0)
OR 
NOT EXISTS ( SELECT 1 FROM ClassesOfService WHERE ClassOfServiceID = @ClassOfServiceID )
)
BEGIN
    PRINT '@ClassOfServiceID = ' + cast(@ClassOfServiceID as VARCHAR(4)) + ' not valid'
	RETURN
END

-- get
SELECT DISTINCT S.ServiceStatusID, SS.Name
FROM [dbo].[Services] AS S
INNER JOIN [dbo].[ServiceStatuses] SS
ON S.ServiceStatusID = SS.ServiceStatusID
WHERE S.ServiceStatusID = SS.ServiceStatusID
AND S.ClassOfServiceID = @ClassOfServiceID
ORDER BY SS.Name

END