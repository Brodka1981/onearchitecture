SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetServiceTypeUser')
	DROP PROCEDURE [dbo].[USP_Notifications_GetServiceTypeUser]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetServiceTypeUser]
	@ServiceTypeUserID INT
AS
BEGIN

		SELECT stu.[ServiceTypeUserID]
			  ,stu.[ServiceTypeID]
			  , st.[ServiceTypeCode]
			  ,stu.[Username]
			  ,stu.[CreatedOnUtc]
			  ,stu.[CreatedBy]
		  FROM     [ServiceTypeUsers] stu
	INNER JOIN     [ServiceTypes] st
			ON  st.[ServiceTypeID] = stu.[ServiceTypeID]
		 WHERE stu.[ServiceTypeUserID] = @ServiceTypeUserID

END
GO

COMMIT TRAN
GO
