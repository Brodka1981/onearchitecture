USE [ArubaDelivery]
GO

/****** Object:  UserDefinedFunction [dbo].[fn_GetNextHistoryOnUtc]    Script Date: 30.12.2016 16:50:27 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[fn_GetNextHistoryOnUtc]') AND type IN ( N'FN', N'IF', N'TF', N'FS', N'FT'))
BEGIN
	DROP FUNCTION [dbo].[fn_GetNextHistoryOnUtc]
END
GO


-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date, ,>
-- Description:	<Description, ,>
-- =============================================
CREATE FUNCTION [dbo].[fn_GetNextHistoryOnUtc]
(
	-- Add the parameters for the function here
	@ServiceId int,
	@PrevHistoryOnUtc datetime
)
RETURNS datetime
AS
BEGIN
	-- Declare the return variable here
	DECLARE @NextHistoryOnUtc datetime

	-- Add the T-SQL statements to compute the return value here
	SELECT @NextHistoryOnUtc = ISNULL(MIN(HistoryOnUtc), GETDATE()) FROM SslCertificateInstallServicesHistory
	WHERE ServiceID = @ServiceId AND HistoryOnUtc > @PrevHistoryOnUtc

	-- Return the result of the function
	RETURN @NextHistoryOnUtc

END


GO


