SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ChangeServiceStatus')
 DROP PROCEDURE dbo.ChangeServiceStatus
GO

CREATE PROCEDURE [dbo].ChangeServiceStatus
 @ServiceID INT,
 @ServiceStatusID INT,
 @ExpiresOnUtc datetime,
 @ServiceDeliveryMessage varchar(max) = null,
 @OnUtc datetime,
 @By varchar(128)
AS
BEGIN

 UPDATE [dbo].[Services] 
 set  ExpiresOnUtc =(case @ServiceStatusID when  2 then @ExpiresOnUtc else ExpiresOnUtc end),
 ActivatedOnUtc = (case @ServiceStatusID when  2 then @OnUtc else ActivatedOnUtc end),
 DeactivatedOnUtc = (case @ServiceStatusID when  6 then @OnUtc else DeactivatedOnUtc end),
 ServiceStatusID = @ServiceStatusID
 where ServiceID = @ServiceID
 
END
GO

COMMIT
GO