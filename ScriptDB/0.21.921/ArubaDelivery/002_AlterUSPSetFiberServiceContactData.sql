USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[SetFiberServiceContactData]    Script Date: 12/07/2021 10:36:17 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


ALTER PROCEDURE [dbo].[SetFiberServiceContactData] (@ServiceId INT,
@FirstName NVARCHAR(150),
@LastName NVARCHAR(150),
@PhoneNumber VARCHAR(50),
@PhoneCountryCode VARCHAR(4),
@Login VARCHAR(50) = NULL,
@ip VARCHAR(50) = NULL)
AS
BEGIN


		IF NOT EXISTS (SELECT
					1
				FROM ServiceUserReferentHistory
				WHERE FiberServiceID = @ServiceId)
		-- IF THE FIRST TIME LOG THE INITIAL STATUS
		BEGIN
			INSERT INTO ServiceUserReferentHistory (FiberServiceID, FirstName, LastName, PhoneNumber, PhoneNumberCountryCode, [Login], IPAddress, UpdateDate)
				SELECT
					FS.ServiceId
				   ,FS.ContactFirstName
				   ,FS.ContactLastName
				   ,FS.ContactPhoneNumber
				   ,FS.ContactPhoneCountryCode
				   ,NULL
				   ,NULL
				   ,(Select CreatedOnUtc FROM [dbo].[Services]  WHERE	 ServiceID =@ServiceId)
				FROM FiberServices FS
				WHERE FS.ServiceId = @ServiceId
		END
		--UPDATE DATA
		UPDATE FiberServices
		SET ContactFirstName = ISNULL(@FirstName, ContactFirstName)
		   ,ContactLastName = ISNULL(@LastName, ContactLastName)
		   ,ContactPhoneNumber = ISNULL(@PhoneNumber, ContactPhoneNumber)
		   ,ContactPhoneCountryCode = ISNULL(@PhoneCountryCode, ContactPhoneCountryCode)
		WHERE ServiceId = @ServiceId
		--LOG NEW DATA 
		INSERT INTO ServiceUserReferentHistory (FiberServiceID, FirstName, LastName, PhoneNumber, PhoneNumberCountryCode, [Login], IPAddress, UpdateDate)
			SELECT
				@ServiceId
			   ,@FirstName
			   ,@LastName
			   ,@PhoneNumber
			   ,@PhoneCountryCode
			   ,@Login
			   ,@ip
			   ,GETDATE()
			FROM FiberServices FS
			WHERE FS.ServiceId = @ServiceId
	


END
GO


