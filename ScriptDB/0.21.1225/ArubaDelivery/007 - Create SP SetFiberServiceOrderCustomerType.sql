USE [ArubaDelivery]
GO

IF EXISTS (
        SELECT type_desc, type
        FROM sys.procedures WITH(NOLOCK)
        WHERE NAME = 'SetFiberServiceOrderCustomerType'
            AND type = 'P'
      )
     DROP PROCEDURE dbo.SetFiberServiceOrderCustomerType
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SetFiberServiceOrderCustomerType]
(	
	@ServiceId INT,
	@FiberServiceOrderCustomerTypeId INT
)
AS
BEGIN
        UPDATE FiberServices
        SET FiberServiceOrderCustomerTypeId = @FiberServiceOrderCustomerTypeId
        WHERE ServiceId = @ServiceId
END
GO