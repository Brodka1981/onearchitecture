USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'MobilePhoneNumber')
BEGIN

	EXEC sp_executesql N'
	ALTER PROCEDURE [dbo].[SetFiberServiceOwnerData]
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
			MobilePhoneNumber = @PhoneNumber
		WHERE ServiceId = @ServiceId

	END'

END