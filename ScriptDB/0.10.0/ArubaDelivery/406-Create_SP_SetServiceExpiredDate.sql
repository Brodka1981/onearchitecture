USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[SetServiceExpiredDate]    Script Date: 04/08/2015 10:00:03 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SetServiceExpiredDate')
	DROP PROCEDURE dbo.[SetServiceExpiredDate]
GO

create procedure dbo.SetServiceExpiredDate
@ServiceID int,
@ExpiresOnUtc DateTime
AS
BEGIN
	Update Services 
	set [ExpiresOnUtc] = @ExpiresOnUtc
	Where ServiceID = @ServiceID
END


