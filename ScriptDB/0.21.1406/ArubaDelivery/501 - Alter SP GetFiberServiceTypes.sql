USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceTypes')
    DROP PROCEDURE [dbo].[GetFiberServiceTypes]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceTypes]
AS
BEGIN

    SELECT
        Id,
        Code,
        [Description],
        DefaultContractDurationMonths,
        IsMise,
        VoiceIncluded,
        IsStaticIpv4Included,
        InitialVoiceProfileId
    FROM FiberServiceTypes

END