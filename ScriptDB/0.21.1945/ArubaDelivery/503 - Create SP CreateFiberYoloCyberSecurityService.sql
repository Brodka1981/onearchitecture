USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateFiberYoloCyberSecurityService')
    DROP PROCEDURE [dbo].[CreateFiberYoloCyberSecurityService]
GO

CREATE PROCEDURE [dbo].[CreateFiberYoloCyberSecurityService]
(
    @AdditionalServiceId INT,
    @SerialNumber1 NVARCHAR(50),
    @SerialNumber2 NVARCHAR(50)
)
AS
BEGIN

    INSERT INTO FiberYoloCyberSecurityServices (
        AdditionalServiceId,
        SerialNumber1,
        SerialNumber2
    )
    VALUES (
        @AdditionalServiceId,
        @SerialNumber1,
        @SerialNumber2
    )

END