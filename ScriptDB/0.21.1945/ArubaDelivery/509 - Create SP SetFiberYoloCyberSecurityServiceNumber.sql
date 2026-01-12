USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberYoloCyberSecurityServiceNumber')
    DROP PROCEDURE [dbo].[SetFiberYoloCyberSecurityServiceNumber]
GO

CREATE PROCEDURE [dbo].[SetFiberYoloCyberSecurityServiceNumber]
(
    @AdditionalServiceId INT,
    @ServiceNumber VARCHAR(50),
    @ServiceNumber2 VARCHAR(50)
)
AS
BEGIN

    UPDATE FiberYoloCyberSecurityServices
    SET ServiceNumber = @ServiceNumber, ServiceNumber2 = @ServiceNumber2
    WHERE AdditionalServiceId = @AdditionalServiceId

END