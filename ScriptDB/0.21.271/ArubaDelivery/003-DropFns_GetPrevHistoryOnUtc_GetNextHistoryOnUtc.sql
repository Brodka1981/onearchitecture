USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


IF object_id(N'fn_GetPrevHistoryOnUtc', N'FN') IS NOT NULL
    DROP FUNCTION [dbo].[fn_GetPrevHistoryOnUtc]
GO

IF object_id(N'fn_GetNextHistoryOnUtc', N'FN') IS NOT NULL
    DROP FUNCTION [dbo].[fn_GetNextHistoryOnUtc]
GO
