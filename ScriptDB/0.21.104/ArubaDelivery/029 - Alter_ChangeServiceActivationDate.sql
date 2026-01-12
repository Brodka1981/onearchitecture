USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[ChangeServiceActivationDate]    Script Date: 09/02/2017 16:47:26 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[ChangeServiceActivationDate]
    @IdService INT,
    @ActivatedOnUtc DATETIME,
    @ExpiresOnUtc DATETIME
AS
BEGIN

	-- HISTORIZE SERVICE
	DECLARE @HistoryBy VARCHAR(50) = 'ChangeServiceActivationDate' 
	EXEC USP_InsertServicesHistory @IdService, @HistoryBy


	UPDATE Services 
	SET [ActivatedOnUtc] = @ActivatedOnUtc, [ExpiresOnUtc] = @ExpiresOnUtc
	WHERE ServiceID = @IdService

END
