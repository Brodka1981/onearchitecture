USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetReverseDnsHostFormats')
    DROP PROCEDURE [dbo].[GetReverseDnsHostFormats]
GO

CREATE PROCEDURE [dbo].[GetReverseDnsHostFormats]
(
    @Domain NVARCHAR(255) = NULL
)
AS
BEGIN

    IF 1 = 2
    BEGIN
        SELECT
            CAST(NULL AS INT) AS HostFormatId,
            CAST(NULL AS VARCHAR(255)) AS HostFormat
    END


    DECLARE @ReverseHostFormats TABLE (HostFormatId INT, HostFormat NVARCHAR(255))

    INSERT INTO @ReverseHostFormats
        SELECT hf.HostFormatId, hf.HostFormat 
        FROM ReverseDnsHostFormats hf
        JOIN [ReverseDnsHostFormatMappings] hfm on hf.HostFormatId = hfm.HostFormatId 
        WHERE Domain = @domain

    IF(NOT EXISTS(SELECT 1 FROM @ReverseHostFormats))
    BEGIN
        INSERT INTO @ReverseHostFormats
            SELECT HostFormatId, HostFormat
            FROM ReverseDnsHostFormats
            WHERE IsDefault = 1
    END;

    SELECT 
        HostFormatId,
        HostFormat
    FROM @ReverseHostFormats

END