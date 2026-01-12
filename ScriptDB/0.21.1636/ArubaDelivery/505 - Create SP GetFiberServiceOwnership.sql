USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceOwnership')
    DROP PROCEDURE [dbo].[GetFiberServiceOwnership]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceOwnership]
(
    @ServiceId INT
)
AS
BEGIN

    SELECT
        S.CustomerID,
        S.LoginID,
        S.[Login]
    FROM [Services] S
    JOIN ClassesOfService [COS] ON [COS].ClassOfServiceID = S.ClassOfServiceID
    WHERE S.ServiceID = @ServiceId AND [COS].[Description] = 'Fiber'

END