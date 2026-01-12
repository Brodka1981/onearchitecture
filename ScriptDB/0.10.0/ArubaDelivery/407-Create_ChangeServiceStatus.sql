USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[ChangeServiceActivationDate]    ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ChangeServiceActivationDate')
	DROP PROCEDURE dbo.[ChangeServiceActivationDate]
GO

create procedure dbo.ChangeServiceActivationDate
@IdService int,
@ActivatedOnUtc datetime,
@ExpiresOnUtc datetime
as
begin
	update services 
	set [ActivatedOnUtc] = @ActivatedOnUtc, [ExpiresOnUtc] = @ExpiresOnUtc
	where ServiceID = @IdService
end
