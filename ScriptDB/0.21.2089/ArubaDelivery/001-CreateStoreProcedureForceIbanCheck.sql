USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[ForceIbanCheck](
	@Login VARCHAR(50)
)
AS
BEGIN

 SELECT CAST(CASE WHEN MAX(S.ServiceID) IS NULL THEN 0 ELSE 1 END AS BIT) ForceIbanCheck
	FROM dbo.FiberServices FS
	JOIN dbo.Services S ON FS.ServiceId = S.ServiceID
	WHERE S.Login = @Login
    AND FS.ConnectivityServiceStatusId NOT IN (3,7)

END
GO


