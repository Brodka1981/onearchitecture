USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[GetFiberServicesToAnonymize] 
AS BEGIN 

SELECT FS.ServiceId, S.OrderID, FS.ConnectivityServiceStatusId, FS.ContactFirstName, FS.ContactLastName, ContactPhoneNumber
 FROM [FiberServices] FS
 JOIN [Services] S ON S.ServiceId = FS.ServiceId
 WHERE FS.[ConnectivityServiceStatusId] IN(3, 4, 7) AND (FS.ContactFirstName <> '' OR FS.ContactLastName <> '' OR ContactPhoneNumber <> '')

END
GO


