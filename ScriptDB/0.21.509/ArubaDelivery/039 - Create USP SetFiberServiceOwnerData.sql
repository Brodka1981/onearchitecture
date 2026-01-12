USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceOwnerData')
    DROP PROCEDURE [dbo].[SetFiberServiceOwnerData]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceOwnerData]
(
	@ServiceId INT,
	@FirstName NVARCHAR(150),
	@LastName NVARCHAR(150),
	@BusinessName NVARCHAR(150),
	@PhoneNumber VARCHAR(50)
)
AS
BEGIN

	UPDATE FiberServices
	SET FirstName = @FirstName,
		LastName = @LastName,
		BusinessName = @BusinessName,
		PhoneNumber = @PhoneNumber
	WHERE ServiceId = @ServiceId

END