USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetFiberDocumentExpired]    Script Date: 05/07/2021 11:07:53 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS ( SELECT * 
            FROM   sysobjects 
            WHERE  id = object_id(N'[dbo].[GetFiberDocumentExpired]') 
                   and OBJECTPROPERTY(id, N'IsProcedure') = 1 )
DROP PROCEDURE [GetFiberDocumentExpired]   
GO

CREATE PROCEDURE [dbo].[GetFiberDocumentExpired]
(@ReminderCodeNotIn NVARCHAR(100))

AS   

SELECT srv.ServiceID,
	   srv.OrderID,
	   srv.CreatedOnUtc AS OrderDate
    FROM [FiberServices] fSrv
	JOIN [Services] srv ON srv.ServiceId = fSrv.ServiceID 
	WHERE fSrv.ConnectivityServiceStatusId = 9
	AND DATEDIFF(MONTH, srv.CreatedOnUtc, GETUTCDATE()) > 2
	AND srv.ServiceID NOT IN(
			SELECT srv.ServiceID
			FROM [FiberServices] fSrv
			JOIN [FiberServiceReminders] fSrvRemainders ON srv.ServiceId = fSrvRemainders.FiberServiceId
			WHERE fSrv.ConnectivityServiceStatusId = 9
			AND ReminderCode = @ReminderCodeNotIn
	)
GO


