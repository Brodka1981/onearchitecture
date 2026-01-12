USE [ArubaDelivery]
GO

/****** Object:  UserDefinedFunction [dbo].[fn_GetPrevHistoryOnUtc]    Script Date: 30.12.2016 16:50:35 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[fn_GetPrevHistoryOnUtc]') AND type IN ( N'FN', N'IF', N'TF', N'FS', N'FT'))
BEGIN
	DROP FUNCTION [dbo].[fn_GetPrevHistoryOnUtc]
END
GO


-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date, ,>
-- Description:	<Description, ,>
-- =============================================
CREATE FUNCTION [dbo].[fn_GetPrevHistoryOnUtc]
(
	-- Add the parameters for the function here
	@ServiceId int,
	@NextHistoryOnUtc datetime
)
RETURNS datetime
AS
BEGIN
	-- Declare the return variable here
	DECLARE @PrevHistoryOnUtc datetime

	-- Add the T-SQL statements to compute the return value here
	SELECT @PrevHistoryOnUtc = ISNULL(MAX(HistoryOnUtc), 0) FROM SslCertificateInstallServicesHistory
	WHERE ServiceID = @ServiceId AND HistoryOnUtc < @NextHistoryOnUtc

	-- Return the result of the function
	RETURN @PrevHistoryOnUtc

END




GO


